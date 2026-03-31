using InmarDashboard.Domain.Interfaces;
using k8s;
using k8s.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InmarDashboard.Infrastructure.Kubernetes;

public class KubernetesLiveService : IKubernetesLiveService
{
    private readonly ILogger<KubernetesLiveService> _logger;
    private readonly string _kubeConfigPath;
    private readonly string[] _defaultClusters;

    public KubernetesLiveService(ILogger<KubernetesLiveService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _kubeConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".kube", "config");
        _defaultClusters = configuration.GetSection("Kubernetes:Clusters").Get<string[]>() ?? Array.Empty<string>();
    }

    public Task<IEnumerable<string>> GetAvailableContextsAsync()
    {
        var config = KubernetesClientConfiguration.LoadKubeConfig(_kubeConfigPath);
        var contexts = config.Contexts.Select(c => c.Name).AsEnumerable();
        return Task.FromResult(contexts);
    }

    public async Task<IEnumerable<LiveCronJobResult>> GetCronJobsAsync(string? context = null, string? namespaceName = null)
    {
        var results = new List<LiveCronJobResult>();
        var contexts = GetTargetContexts(context);

        foreach (var ctx in contexts)
        {
            try
            {
                using var client = CreateClient(ctx);
                var cronJobs = namespaceName != null
                    ? await client.BatchV1.ListNamespacedCronJobAsync(namespaceName)
                    : await client.BatchV1.ListCronJobForAllNamespacesAsync();

                foreach (var cj in cronJobs.Items)
                {
                    var containers = cj.Spec?.JobTemplate?.Spec?.Template?.Spec?.Containers ?? new List<V1Container>();
                    results.Add(new LiveCronJobResult
                    {
                        Name = cj.Metadata.Name,
                        Namespace = cj.Metadata.NamespaceProperty ?? "default",
                        Cluster = ctx,
                        Schedule = cj.Spec?.Schedule ?? "",
                        IsSuspended = cj.Spec?.Suspend ?? false,
                        ActiveJobs = cj.Status?.Active?.Count ?? 0,
                        LastScheduleTime = cj.Status?.LastScheduleTime?.ToUniversalTime(),
                        CreatedAt = cj.Metadata.CreationTimestamp?.ToUniversalTime() ?? DateTime.UtcNow,
                        Containers = containers.Select(c => c.Name).ToList(),
                        Images = containers.Select(c => c.Image).ToList()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to fetch cronjobs from context {Context}", ctx);
            }
        }

        return results;
    }

    public async Task<IEnumerable<LiveServiceResult>> GetServicesAsync(string? context = null, string? namespaceName = null)
    {
        var results = new List<LiveServiceResult>();
        var contexts = GetTargetContexts(context);

        foreach (var ctx in contexts)
        {
            try
            {
                using var client = CreateClient(ctx);
                var services = namespaceName != null
                    ? await client.CoreV1.ListNamespacedServiceAsync(namespaceName)
                    : await client.CoreV1.ListServiceForAllNamespacesAsync();

                foreach (var svc in services.Items)
                {
                    var ports = svc.Spec?.Ports?.Select(p =>
                        $"{p.Port}{(p.TargetPort != null ? $":{p.TargetPort}" : "")}/{p.Protocol}").ToList() ?? new List<string>();

                    var externalIps = svc.Status?.LoadBalancer?.Ingress?.Select(i => i.Ip ?? i.Hostname ?? "").ToList();
                    var externalIp = externalIps?.FirstOrDefault(e => !string.IsNullOrEmpty(e)) ?? 
                                    (svc.Spec?.ExternalIPs?.FirstOrDefault() ?? "<none>");

                    results.Add(new LiveServiceResult
                    {
                        Name = svc.Metadata.Name,
                        Namespace = svc.Metadata.NamespaceProperty ?? "default",
                        Cluster = ctx,
                        Type = svc.Spec?.Type ?? "ClusterIP",
                        ClusterIP = svc.Spec?.ClusterIP ?? "<none>",
                        ExternalIP = externalIp,
                        Ports = ports,
                        CreatedAt = svc.Metadata.CreationTimestamp?.ToUniversalTime() ?? DateTime.UtcNow,
                        Selector = svc.Spec?.Selector?.ToDictionary(k => k.Key, v => v.Value) ?? new()
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to fetch services from context {Context}", ctx);
            }
        }

        return results;
    }

    public async Task<PodLogsResult> GetPodLogsAsync(string name, string namespaceName, string context, string type, int tailLines = 200)
    {
        var result = new PodLogsResult();
        try
        {
            using var client = CreateClient(context);

            V1Pod? targetPod = null;

            if (type.Equals("CronJob", StringComparison.OrdinalIgnoreCase))
            {
                // Find the latest Job owned by this CronJob, then its pod
                var jobs = await client.BatchV1.ListNamespacedJobAsync(namespaceName);
                var ownedJobs = jobs.Items
                    .Where(j => j.Metadata?.OwnerReferences?.Any(o => o.Name == name && o.Kind == "CronJob") == true)
                    .OrderByDescending(j => j.Status?.StartTime)
                    .ToList();

                V1Job? lastJob = null;

                foreach (var job in ownedJobs)
                {
                    lastJob ??= job;
                    var pods = await client.CoreV1.ListNamespacedPodAsync(namespaceName,
                        labelSelector: $"job-name={job.Metadata.Name}");
                    // Include all pods (Running, Succeeded, Failed) — prefer most recent
                    targetPod = pods.Items
                        .OrderByDescending(p => p.Status?.StartTime)
                        .FirstOrDefault();
                    if (targetPod != null) break;
                }

                // If no pods found via job labels, try matching pods by CronJob name prefix
                if (targetPod == null)
                {
                    var allPods = await client.CoreV1.ListNamespacedPodAsync(namespaceName);
                    targetPod = allPods.Items
                        .Where(p => p.Metadata.Name.StartsWith(name + "-", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(p => p.Status?.StartTime)
                        .FirstOrDefault();
                }

                // If still no pods, return last Job status info so user sees something useful
                if (targetPod == null && lastJob != null)
                {
                    result.PodName = lastJob.Metadata.Name;
                    result.ContainerName = lastJob.Spec?.Template?.Spec?.Containers?.FirstOrDefault()?.Name ?? "";
                    result.StartTime = lastJob.Status?.StartTime?.ToUniversalTime();
                    result.Status = lastJob.Status?.Succeeded > 0 ? "Succeeded"
                        : lastJob.Status?.Failed > 0 ? "Failed"
                        : lastJob.Status?.Active > 0 ? "Active" : "Unknown";

                    var completionTime = lastJob.Status?.CompletionTime?.ToUniversalTime();
                    var conditions = lastJob.Status?.Conditions?
                        .Select(c => $"[{c.Type}] {c.Status} — {c.Message}")
                        .ToList() ?? new List<string>();

                    var sb = new System.Text.StringBuilder();
                    sb.AppendLine($"--- Last Job: {lastJob.Metadata.Name} ---");
                    sb.AppendLine($"Started:   {lastJob.Status?.StartTime?.ToUniversalTime():u}");
                    if (completionTime.HasValue)
                        sb.AppendLine($"Completed: {completionTime:u}");
                    sb.AppendLine($"Status:    {result.Status}");
                    if (conditions.Count > 0)
                    {
                        sb.AppendLine("Conditions:");
                        foreach (var c in conditions) sb.AppendLine($"  {c}");
                    }
                    sb.AppendLine();
                    sb.AppendLine("Pod logs are unavailable — the pod has been cleaned up by Kubernetes after job completion.");
                    result.Logs = sb.ToString();
                    return result;
                }
            }
            else
            {
                // For deployments/services: find pods matching the name prefix
                var pods = await client.CoreV1.ListNamespacedPodAsync(namespaceName);
                targetPod = pods.Items
                    .Where(p => p.Metadata.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(p => p.Status?.StartTime)
                    .FirstOrDefault();
            }

            if (targetPod == null)
            {
                result.Logs = $"No pods found for {type} '{name}' in namespace '{namespaceName}'";
                return result;
            }

            result.PodName = targetPod.Metadata.Name;
            result.StartTime = targetPod.Status?.StartTime?.ToUniversalTime();
            result.Status = targetPod.Status?.Phase ?? "Unknown";
            result.RestartCount = targetPod.Status?.ContainerStatuses?.Sum(c => c.RestartCount) ?? 0;

            var containerName = targetPod.Spec?.Containers?.FirstOrDefault()?.Name;
            result.ContainerName = containerName ?? "";

            var logStream = await client.CoreV1.ReadNamespacedPodLogAsync(
                targetPod.Metadata.Name,
                namespaceName,
                container: containerName,
                tailLines: tailLines,
                timestamps: true);

            using var reader = new StreamReader(logStream);
            result.Logs = await reader.ReadToEndAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch logs for {Type} {Name} in {Namespace}/{Context}", type, name, namespaceName, context);
            result.Logs = $"Error fetching logs: {ex.Message}";
        }

        return result;
    }

    private IKubernetes CreateClient(string contextName)
    {
        var config = KubernetesClientConfiguration.BuildConfigFromConfigFile(
            kubeconfigPath: _kubeConfigPath,
            currentContext: contextName);
        return new k8s.Kubernetes(config);
    }

    private List<string> GetTargetContexts(string? context)
    {
        if (!string.IsNullOrEmpty(context))
            return new List<string> { context };

        if (_defaultClusters.Length > 0)
            return _defaultClusters.ToList();

        var config = KubernetesClientConfiguration.LoadKubeConfig(_kubeConfigPath);
        return config.Contexts
            .Select(c => c.Name)
            .Where(n => n.Contains("nonprod", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
