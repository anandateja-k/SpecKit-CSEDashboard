using AutoMapper;
using InmarDashboard.Application.Common.DTOs;
using InmarDashboard.Domain.Interfaces;
using MediatR;

namespace InmarDashboard.Application.Clusters.Queries.GetAllClusters;

public class GetAllClustersQueryHandler : IRequestHandler<GetAllClustersQuery, List<ClusterDto>>
{
    private readonly IClusterRepository _clusterRepository;
    private readonly IMapper _mapper;

    public GetAllClustersQueryHandler(IClusterRepository clusterRepository, IMapper mapper)
    {
        _clusterRepository = clusterRepository;
        _mapper = mapper;
    }

    public async Task<List<ClusterDto>> Handle(GetAllClustersQuery request, CancellationToken cancellationToken)
    {
        var clusters = await _clusterRepository.GetAllClustersAsync();
        return _mapper.Map<List<ClusterDto>>(clusters);
    }
}
