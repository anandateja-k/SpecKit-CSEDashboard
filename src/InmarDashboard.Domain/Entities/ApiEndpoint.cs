namespace InmarDashboard.Domain.Entities;

public class ApiEndpoint
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string SwaggerUrl { get; set; } = string.Empty;
    public string HealthCheckUrl { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty;
    public string Repository { get; set; } = string.Empty;
    public string AzureDevOpsLink { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}
