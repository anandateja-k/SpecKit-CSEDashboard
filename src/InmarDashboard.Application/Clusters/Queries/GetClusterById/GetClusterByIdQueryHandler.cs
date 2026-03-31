using AutoMapper;
using InmarDashboard.Application.Common.DTOs;
using InmarDashboard.Domain.Interfaces;
using MediatR;

namespace InmarDashboard.Application.Clusters.Queries.GetClusterById;

public class GetClusterByIdQueryHandler : IRequestHandler<GetClusterByIdQuery, ClusterDto?>
{
    private readonly IClusterRepository _clusterRepository;
    private readonly IMapper _mapper;

    public GetClusterByIdQueryHandler(IClusterRepository clusterRepository, IMapper mapper)
    {
        _clusterRepository = clusterRepository;
        _mapper = mapper;
    }

    public async Task<ClusterDto?> Handle(GetClusterByIdQuery request, CancellationToken cancellationToken)
    {
        var cluster = await _clusterRepository.GetClusterWithDetailsAsync(request.Id);
        return cluster == null ? null : _mapper.Map<ClusterDto>(cluster);
    }
}
