using InmarDashboard.Domain.Entities;
using InmarDashboard.Infrastructure.Persistence;
using k8s;
using k8s.Models;
using Microsoft.Extensions.Logging;

namespace InmarDashboard.Infrastructure;

public class DataSeeder
{
    private readonly DashboardDbContext _context;
    private readonly ILogger<DataSeeder> _logger;
    private readonly string _kubeConfigPath;
    private readonly string[] _clusterContexts;

    public DataSeeder(DashboardDbContext context, ILogger<DataSeeder> logger, string[] clusterContexts)
    {
        _context = context;
        _logger = logger;
        _clusterContexts = clusterContexts;
        _kubeConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".kube", "config");
    }

    public async Task SeedAsync()
    {
        if (_context.Clusters.Any()) return;

        foreach (var contextName in _clusterContexts)
        {
            try
            {
                await SeedClusterAsync(contextName);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to seed data from cluster {Context}", contextName);
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task SeedClusterAsync(string contextName)
    {
        var config = KubernetesClientConfiguration.BuildConfigFromConfigFile(
            kubeconfigPath: _kubeConfigPath,
            currentContext: contextName);
        config.HttpClientTimeout = TimeSpan.FromSeconds(30);
        using var client = new k8s.Kubernetes(config);

        // Get cluster info
        var versionInfo = await client.Version.GetCodeAsync();
        var nodes = await client.CoreV1.ListNodeAsync();

        var clusterId = Guid.NewGuid();
        var cluster = new KubernetesCluster
        {
            Id = clusterId,
            Name = contextName,
            ResourceGroup = $"rg-{contextName}",
            SubscriptionId = "",
            Region = GetNodeRegion(nodes),
            KubernetesVersion = versionInfo.GitVersion ?? "unknown",
            Status = "Running",
            NodeCount = nodes.Items.Count,
            LastSyncedAt = DateTime.UtcNow,
            Namespaces = new List<Namespace>()
        };

        // Get all namespaces (skip system namespaces)
        var namespaces = await client.CoreV1.ListNamespaceAsync();
        var appNamespaces = namespaces.Items
            .Where(ns => !IsSystemNamespace(ns.Metadata.Name))
            .ToList();

        foreach (var k8sNs in appNamespaces)
        {
            var nsId = Guid.NewGuid();
            var ns = new Namespace
            {
                Id = nsId,
                Name = k8sNs.Metadata.Name,
                ClusterId = clusterId,
                Status = k8sNs.Status?.Phase ?? "Active",
                Deployments = new List<Deployment>(),
                CronJobs = new List<CronJobInfo>()
            };

            // Fetch deployments for this namespace
            try
            {
                var deployments = await client.AppsV1.ListNamespacedDeploymentAsync(k8sNs.Metadata.Name);
                foreach (var k8sDep in deployments.Items)
                {
                    var depId = Guid.NewGuid();
                    var containers = k8sDep.Spec?.Template?.Spec?.Containers ?? new List<V1Container>();
                    var mainContainer = containers.FirstOrDefault();

                    var dep = new Deployment
                    {
                        Id = depId,
                        Name = k8sDep.Metadata.Name,
                        NamespaceId = nsId,
                        Image = mainContainer?.Image ?? "unknown",
                        Replicas = k8sDep.Spec?.Replicas ?? 0,
                        ReadyReplicas = k8sDep.Status?.ReadyReplicas ?? 0,
                        Status = GetDeploymentStatus(k8sDep),
                        CreatedAt = k8sDep.Metadata.CreationTimestamp?.ToUniversalTime() ?? DateTime.UtcNow,
                        LastUpdatedAt = DateTime.UtcNow,
                        CpuRequest = GetResourceValue(mainContainer, "cpu", isRequest: true),
                        MemoryRequest = GetResourceValue(mainContainer, "memory", isRequest: true),
                        CpuLimit = GetResourceValue(mainContainer, "cpu", isRequest: false),
                        MemoryLimit = GetResourceValue(mainContainer, "memory", isRequest: false),
                        Pods = new List<Pod>()
                    };

                    // Fetch pods for this deployment using label selector
                    try
                    {
                        var labelSelector = k8sDep.Spec?.Selector?.MatchLabels?
                            .Select(kv => $"{kv.Key}={kv.Value}")
                            .Aggregate((a, b) => $"{a},{b}");

                        if (!string.IsNullOrEmpty(labelSelector))
                        {
                            var pods = await client.CoreV1.ListNamespacedPodAsync(
                                k8sNs.Metadata.Name, labelSelector: labelSelector);

                            foreach (var k8sPod in pods.Items)
                            {
                                dep.Pods.Add(new Pod
                                {
                                    Id = Guid.NewGuid(),
                                    Name = k8sPod.Metadata.Name,
                                    DeploymentId = depId,
                                    Status = k8sPod.Status?.Phase ?? "Unknown",
                                    NodeName = k8sPod.Spec?.NodeName ?? "unknown",
                                    PodIP = k8sPod.Status?.PodIP ?? "",
                                    RestartCount = k8sPod.Status?.ContainerStatuses?
                                        .Sum(cs => cs.RestartCount) ?? 0,
                                    StartTime = k8sPod.Status?.StartTime?.ToUniversalTime() ?? DateTime.UtcNow,
                                    Phase = k8sPod.Status?.Phase ?? "Unknown"
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogDebug(ex, "Failed to fetch pods for deployment {Dep}", k8sDep.Metadata.Name);
                    }

                    ns.Deployments.Add(dep);
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to fetch deployments for namespace {Ns}", k8sNs.Metadata.Name);
            }

            // Fetch cronjobs for this namespace
            try
            {
                var cronJobs = await client.BatchV1.ListNamespacedCronJobAsync(k8sNs.Metadata.Name);
                foreach (var k8sCj in cronJobs.Items)
                {
                    var cjContainers = k8sCj.Spec?.JobTemplate?.Spec?.Template?.Spec?.Containers
                                       ?? new List<V1Container>();
                    var cjImage = cjContainers.FirstOrDefault()?.Image ?? "unknown";

                    ns.CronJobs.Add(new CronJobInfo
                    {
                        Id = Guid.NewGuid(),
                        Name = k8sCj.Metadata.Name,
                        NamespaceId = nsId,
                        Schedule = k8sCj.Spec?.Schedule ?? "",
                        Image = cjImage,
                        IsSuspended = k8sCj.Spec?.Suspend ?? false,
                        LastScheduleTime = k8sCj.Status?.LastScheduleTime?.ToUniversalTime(),
                        Status = (k8sCj.Spec?.Suspend ?? false) ? "Suspended" : "Active",
                        CreatedAt = k8sCj.Metadata.CreationTimestamp?.ToUniversalTime() ?? DateTime.UtcNow
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to fetch cronjobs for namespace {Ns}", k8sNs.Metadata.Name);
            }

            cluster.Namespaces.Add(ns);
        }

        await _context.Clusters.AddAsync(cluster);

        // Fetch Ingress resources to map service URLs
        var ingressMap = await BuildIngressMapAsync(client, appNamespaces);

        // Create ServiceInfo entries from real K8s Services and CronJobs
        await SeedServicesFromClusterAsync(client, contextName, appNamespaces, ingressMap);
        await SeedCronJobsAsServicesAsync(client, contextName, appNamespaces);
    }

    private async Task SeedServicesFromClusterAsync(IKubernetes client, string clusterName,
        List<V1Namespace> namespaces, Dictionary<string, string> ingressMap)
    {
        foreach (var k8sNs in namespaces)
        {
            try
            {
                var services = await client.CoreV1.ListNamespacedServiceAsync(k8sNs.Metadata.Name);
                foreach (var svc in services.Items)
                {
                    var name = svc.Metadata.Name;
                    var svcType = DetectServiceType(name);
                    var env = DetectEnvironment(k8sNs.Metadata.Name);

                    var ingressKey = $"{k8sNs.Metadata.Name}/{name}";
                    var baseUrl = ingressMap.TryGetValue(ingressKey, out var url) ? url : "";

                    var swaggerUrl = "";
                    var healthCheckUrl = "";
                    if (!string.IsNullOrEmpty(baseUrl) && svcType == "API")
                    {
                        swaggerUrl = $"{baseUrl}/swagger";
                        healthCheckUrl = $"{baseUrl}/health";
                    }

                    // Override with exact wiki URLs where available
                    var wikiUrls = LookupWikiUrls(name, env);
                    if (wikiUrls != null)
                    {
                        var (wUrl, wSwagger, wHealth) = wikiUrls.Value;
                        if (wUrl.Length > 0) baseUrl = wUrl;
                        if (wSwagger.Length > 0) swaggerUrl = wSwagger;
                        if (wHealth.Length > 0) healthCheckUrl = wHealth;
                    }

                    _context.Services.Add(new ServiceInfo
                    {
                        Id = Guid.NewGuid(),
                        Name = name,
                        Type = svcType,
                        Description = $"{svcType} in {k8sNs.Metadata.Name} namespace on {clusterName}",
                        Environment = env,
                        Category = "Finance",
                        ClusterName = clusterName,
                        Namespace = k8sNs.Metadata.Name,
                        Url = baseUrl,
                        SwaggerUrl = swaggerUrl,
                        HealthCheckUrl = healthCheckUrl,
                        Repository = "",
                        AzureDevOpsLink = "",
                        PipelineStatus = "",
                        Team = "",
                        ContactEmail = "",
                        IsActive = true,
                        CreatedAt = svc.Metadata.CreationTimestamp?.ToUniversalTime() ?? DateTime.UtcNow,
                        LastUpdatedAt = DateTime.UtcNow,
                        Notes = $"Cluster: {clusterName} | Type: {svc.Spec?.Type} | ClusterIP: {svc.Spec?.ClusterIP}"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to fetch services for namespace {Ns}", k8sNs.Metadata.Name);
            }
        }
    }

    private async Task<Dictionary<string, string>> BuildIngressMapAsync(IKubernetes client, List<V1Namespace> namespaces)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var k8sNs in namespaces)
        {
            try
            {
                var ingresses = await client.NetworkingV1.ListNamespacedIngressAsync(k8sNs.Metadata.Name);
                foreach (var ing in ingresses.Items)
                {
                    foreach (var rule in ing.Spec?.Rules ?? Enumerable.Empty<V1IngressRule>())
                    {
                        var host = rule.Host;
                        if (string.IsNullOrEmpty(host)) continue;

                        var useTls = ing.Spec?.Tls?.Any(t => t.Hosts?.Contains(host) == true) == true;
                        var scheme = useTls ? "https" : "http";

                        foreach (var path in rule.Http?.Paths ?? Enumerable.Empty<V1HTTPIngressPath>())
                        {
                            var svcName = path.Backend?.Service?.Name;
                            if (string.IsNullOrEmpty(svcName)) continue;

                            var pathPrefix = path.Path?.TrimEnd('/');
                            var baseUrl = string.IsNullOrEmpty(pathPrefix) || pathPrefix == "/"
                                ? $"{scheme}://{host}"
                                : $"{scheme}://{host}{pathPrefix}";

                            var key = $"{k8sNs.Metadata.Name}/{svcName}";
                            map.TryAdd(key, baseUrl);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to fetch ingresses for namespace {Ns}", k8sNs.Metadata.Name);
            }
        }
        return map;
    }

    /// <summary>
    /// Returns exact (URL, SwaggerUrl, HealthCheckUrl) from the Finance wiki for known services.
    /// Source: https://dev.azure.com/inmar/Finance/_wiki/wikis/Finance.wiki/3125/Websites-and-APIs
    /// </summary>
    private static (string Url, string Swagger, string Health)? LookupWikiUrls(string serviceName, string environment)
    {
        var name = serviceName.ToLowerInvariant();
        var env = environment;

        static string Host(string slug, string env) => env switch
        {
            "Development" => $"https://dev-{slug}.finance.inmar.com",
            "QA" => $"https://qa-{slug}.finance.inmar.com",
            "UAT" => $"https://uat-{slug}.finance.inmar.com",
            "Production" => $"https://{slug}.finance.inmar.com",
            _ => ""
        };

        // ===== APIs (specific patterns first to avoid false matches) =====

        // Salesforce EventListener API
        if (name.Contains("sf-eventlistener") || name.Contains("eventlistener-api"))
        {
            var h = Host("sf-eventlistener-api", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/api/v1/health") : null;
        }

        // AuthAdmin API
        if (name.Contains("auth-admin"))
        {
            var h = Host("auth-admin-api", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/api/v1/HealthCheck") : null;
        }

        // My Payments API
        if (name.Contains("mypayments"))
        {
            var h = Host("mypayments-api", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/api/v1.0/Health") : null;
        }

        // Liquidations API
        if (name.Contains("liquidations-api"))
        {
            var h = Host("liquidations-api", env);
            return h.Length > 0 ? (h, "", $"{h}/HealthCheck") : null;
        }

        // Hospital Billing (EXP Billing) API
        if (name.Contains("expbilling-api"))
        {
            var h = Host("expbilling-api", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/HealthCheck") : null;
        }

        // PFM Billing API
        if (name.Contains("pfm-api"))
        {
            var h = Host("pfm-api", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/Version") : null;
        }

        // Finance Insights API
        if (name.Contains("insights-api"))
        {
            var h = Host("insights-api", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/version") : null;
        }

        // RxBilling PPM API (prod uses different slug for swagger/health)
        if (name.Contains("rxbillingppm"))
        {
            if (env == "Production")
                return ("https://prod-rxbillingppmapi.finance.inmar.com",
                        "https://rxbillingppmapi.finance.inmar.com/swagger",
                        "https://rxbillingppmapi.finance.inmar.com/api/v1/healthcheck");
            var h = Host("rxbillingppmapi", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/api/v1/healthcheck") : null;
        }

        // ERP API
        if (name.Contains("erpapi") || name.Contains("erp-api"))
        {
            var h = Host("erpapi", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/api/v1/Health") : null;
        }

        // CRM API
        if (name.Contains("crmapi") || name.Contains("crm-api"))
        {
            var h = Host("crmapi", env);
            return h.Length > 0 ? (h, $"{h}/swagger/index.html", $"{h}/api/v1/Health") : null;
        }

        // Ticketing API (only Dev + Prod in wiki)
        if (name.Contains("ticketingapi") || name.Contains("ticketing-api"))
        {
            if (env == "Development")
            {
                var h = Host("ticketingapi", env);
                return (h, $"{h}/swagger/index.html", $"{h}/api/v1/Health");
            }
            if (env == "Production")
                return ("https://ticketingapi.finance.inmar.com", "", "https://ticketingapi.finance.inmar.com/api/v1/Health");
            return null;
        }

        // Janus API
        if (name.Contains("janus"))
        {
            var h = Host("janus-api", env);
            return h.Length > 0 ? (h, $"{h}/swagger/index.html", $"{h}/api/v1/Health") : null;
        }

        // Core API (QA only in wiki)
        if (name.Contains("core-api") || name.Contains("coreapi"))
        {
            if (env == "QA")
            {
                var h = Host("core-api", env);
                return (h, $"{h}/swagger/index.html", $"{h}/api/v1/Health");
            }
            return null;
        }

        // Finance APIX (must come before generic "api" match)
        if (name.Contains("apix"))
        {
            var h = Host("apix", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/health") : null;
        }

        // Finance API (generic — must be last among API matches)
        if (name.Contains("finance-api") || name.Contains("financeapi") || name == "api")
        {
            var h = Host("api", env);
            return h.Length > 0 ? (h, $"{h}/swagger", $"{h}/health") : null;
        }

        // ===== Web Apps =====

        // Hospital Billing (EXP Billing) Web
        if (name.Contains("expbilling"))
        {
            var h = Host("expbilling", env);
            return h.Length > 0 ? (h, "", "") : null;
        }

        // PFM Billing Web
        if (name.Contains("pfm"))
        {
            var h = Host("pfm", env);
            return h.Length > 0 ? (h, "", "") : null;
        }

        // Check Detail Reporting (Dev + Prod only in wiki)
        if (name.Contains("checkdetail"))
        {
            if (env is "Development" or "Production")
            {
                var h = Host("checkdetail", env);
                return (h, "", "");
            }
            return null;
        }

        // Finance Insights Web
        if (name.Contains("insights"))
        {
            var h = Host("insights", env);
            return h.Length > 0 ? (h, "", "") : null;
        }

        // Finance Central Web
        if (name.Contains("central"))
        {
            var h = Host("central", env);
            return h.Length > 0 ? (h, "", "") : null;
        }

        return null;
    }

    private static bool IsSystemNamespace(string name)
    {
        return name is "kube-system" or "kube-public" or "kube-node-lease"
            or "gatekeeper-system" or "calico-system" or "tigera-operator"
            or "cert-manager" or "ingress-nginx" or "monitoring"
            or "azure-arc" or "azureservicemesh-system";
    }

    private static string GetNodeRegion(V1NodeList nodes)
    {
        var node = nodes.Items.FirstOrDefault();
        if (node?.Metadata?.Labels != null &&
            node.Metadata.Labels.TryGetValue("topology.kubernetes.io/region", out var region))
            return region;
        return "unknown";
    }

    private static string GetDeploymentStatus(V1Deployment dep)
    {
        var replicas = dep.Spec?.Replicas ?? 0;
        var ready = dep.Status?.ReadyReplicas ?? 0;
        if (replicas == 0) return "Scaled Down";
        if (ready >= replicas) return "Running";
        if (ready > 0) return "Degraded";
        return "Failed";
    }

    private static string GetResourceValue(V1Container? container, string resource, bool isRequest)
    {
        if (container == null) return "";
        var resources = isRequest ? container.Resources?.Requests : container.Resources?.Limits;
        if (resources != null && resources.TryGetValue(resource, out var val))
            return val.ToString();
        return "";
    }

    private static string DetectServiceType(string name)
    {
        if (name.Contains("api", StringComparison.OrdinalIgnoreCase)) return "API";
        if (name.Contains("web", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("portal", StringComparison.OrdinalIgnoreCase)) return "WebApp";
        return "API";
    }

    private async Task SeedCronJobsAsServicesAsync(IKubernetes client, string clusterName,
        List<V1Namespace> namespaces)
    {
        foreach (var k8sNs in namespaces)
        {
            try
            {
                var cronJobs = await client.BatchV1.ListNamespacedCronJobAsync(k8sNs.Metadata.Name);
                foreach (var cj in cronJobs.Items)
                {
                    var containers = cj.Spec?.JobTemplate?.Spec?.Template?.Spec?.Containers
                                     ?? new List<V1Container>();
                    var image = containers.FirstOrDefault()?.Image ?? "unknown";
                    var env = DetectEnvironment(k8sNs.Metadata.Name);

                    _context.Services.Add(new ServiceInfo
                    {
                        Id = Guid.NewGuid(),
                        Name = cj.Metadata.Name,
                        Type = "CronJob",
                        Description = $"CronJob in {k8sNs.Metadata.Name} namespace on {clusterName}",
                        Environment = env,
                        Category = "Finance",
                        ClusterName = clusterName,
                        Namespace = k8sNs.Metadata.Name,
                        Url = "",
                        SwaggerUrl = "",
                        HealthCheckUrl = "",
                        Repository = "",
                        AzureDevOpsLink = "",
                        PipelineStatus = "",
                        Team = "",
                        ContactEmail = "",
                        IsActive = !(cj.Spec?.Suspend ?? false),
                        CreatedAt = cj.Metadata.CreationTimestamp?.ToUniversalTime() ?? DateTime.UtcNow,
                        LastUpdatedAt = DateTime.UtcNow,
                        Notes = $"Cluster: {clusterName} | Schedule: {cj.Spec?.Schedule} | Image: {image} | Suspended: {cj.Spec?.Suspend ?? false}"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to fetch cronjobs as services for namespace {Ns}", k8sNs.Metadata.Name);
            }
        }
    }

    private static string DetectEnvironment(string namespaceName)
    {
        if (namespaceName.StartsWith("dev", StringComparison.OrdinalIgnoreCase) ||
            namespaceName == "dev") return "Development";
        if (namespaceName.StartsWith("qa", StringComparison.OrdinalIgnoreCase) ||
            namespaceName == "qa") return "QA";
        if (namespaceName.StartsWith("uat", StringComparison.OrdinalIgnoreCase) ||
            namespaceName == "uat") return "UAT";
        if (namespaceName.StartsWith("staging", StringComparison.OrdinalIgnoreCase)) return "Staging";
        return "Development";
    }
}
