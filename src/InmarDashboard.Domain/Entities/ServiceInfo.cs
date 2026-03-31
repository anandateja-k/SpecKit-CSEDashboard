namespace InmarDashboard.Domain.Entities;

public class ServiceInfo
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // API, CronJob, WebApp, Function
    public string Description { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty; // Dev, QA, Staging, Production
    public string Category { get; set; } = string.Empty; // Finance, Healthcare, etc.
    public string Url { get; set; } = string.Empty;
    public string SwaggerUrl { get; set; } = string.Empty;
    public string HealthCheckUrl { get; set; } = string.Empty;
    public string Repository { get; set; } = string.Empty;
    public string AzureDevOpsLink { get; set; } = string.Empty;
    public string PipelineStatus { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ClusterName { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public string Notes { get; set; } = string.Empty;
}
