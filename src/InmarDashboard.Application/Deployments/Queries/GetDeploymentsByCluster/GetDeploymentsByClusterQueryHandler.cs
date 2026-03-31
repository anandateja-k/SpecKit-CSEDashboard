using AutoMapper;
using InmarDashboard.Application.Common.DTOs;
using InmarDashboard.Domain.Interfaces;
using MediatR;

namespace InmarDashboard.Application.Deployments.Queries.GetDeploymentsByCluster;

public class GetDeploymentsByClusterQueryHandler : IRequestHandler<GetDeploymentsByClusterQuery, List<DeploymentDto>>
{
    private readonly IDeploymentRepository _deploymentRepository;
    private readonly IMapper _mapper;

    public GetDeploymentsByClusterQueryHandler(IDeploymentRepository deploymentRepository, IMapper mapper)
    {
        _deploymentRepository = deploymentRepository;
        _mapper = mapper;
    }

    public async Task<List<DeploymentDto>> Handle(GetDeploymentsByClusterQuery request, CancellationToken cancellationToken)
    {
        var deployments = await _deploymentRepository.GetDeploymentsByClusterAsync(request.ClusterId);
        return _mapper.Map<List<DeploymentDto>>(deployments);
    }
}
