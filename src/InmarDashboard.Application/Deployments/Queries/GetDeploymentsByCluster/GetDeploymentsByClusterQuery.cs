using InmarDashboard.Application.Common.DTOs;
using MediatR;

namespace InmarDashboard.Application.Deployments.Queries.GetDeploymentsByCluster;

public record GetDeploymentsByClusterQuery(Guid ClusterId) : IRequest<List<DeploymentDto>>;
