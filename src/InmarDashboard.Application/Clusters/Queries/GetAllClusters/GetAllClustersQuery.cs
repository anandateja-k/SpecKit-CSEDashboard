using InmarDashboard.Application.Common.DTOs;
using MediatR;

namespace InmarDashboard.Application.Clusters.Queries.GetAllClusters;

public record GetAllClustersQuery : IRequest<List<ClusterDto>>;
