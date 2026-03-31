using InmarDashboard.Application.Common.DTOs;
using MediatR;

namespace InmarDashboard.Application.Clusters.Queries.GetClusterById;

public record GetClusterByIdQuery(Guid Id) : IRequest<ClusterDto?>;
