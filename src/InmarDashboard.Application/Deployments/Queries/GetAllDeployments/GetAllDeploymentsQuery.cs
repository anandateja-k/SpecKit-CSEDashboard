using InmarDashboard.Application.Common.DTOs;
using MediatR;

namespace InmarDashboard.Application.Deployments.Queries.GetAllDeployments;

public record GetAllDeploymentsQuery : IRequest<List<DeploymentDto>>;
