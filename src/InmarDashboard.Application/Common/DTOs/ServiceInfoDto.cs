using AutoMapper;
using InmarDashboard.Application.Common.Mappings;
using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Application.Common.DTOs;

public class ServiceInfoDto : IMapFrom<ServiceInfo>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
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
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public string Notes { get; set; } = string.Empty;
}
