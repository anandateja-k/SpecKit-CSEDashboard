using AutoMapper;
using InmarDashboard.Application.Common.DTOs;
using InmarDashboard.Domain.Interfaces;
using MediatR;

namespace InmarDashboard.Application.Deployments.Queries.GetAllDeployments;

public class GetAllDeploymentsQueryHandler : IRequestHandler<GetAllDeploymentsQuery, List<DeploymentDto>>
{
    private readonly IDeploymentRepository _deploymentRepository;
    private readonly IMapper _mapper;

    public GetAllDeploymentsQueryHandler(IDeploymentRepository deploymentRepository, IMapper mapper)
    {
        _deploymentRepository = deploymentRepository;
        _mapper = mapper;
    }

    public async Task<List<DeploymentDto>> Handle(GetAllDeploymentsQuery request, CancellationToken cancellationToken)
    {
        var deployments = await _deploymentRepository.GetAllDeploymentsAsync();
        return _mapper.Map<List<DeploymentDto>>(deployments);
    }
}
