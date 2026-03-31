using InmarDashboard.Application.Common.DTOs;
using MediatR;

namespace InmarDashboard.Application.Services.Commands.CreateService;

public record CreateServiceCommand : IRequest<ServiceInfoDto>
{
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Environment { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string SwaggerUrl { get; init; } = string.Empty;
    public string HealthCheckUrl { get; init; } = string.Empty;
    public string Repository { get; init; } = string.Empty;
    public string AzureDevOpsLink { get; init; } = string.Empty;
    public string Team { get; init; } = string.Empty;
    public string ContactEmail { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
}
