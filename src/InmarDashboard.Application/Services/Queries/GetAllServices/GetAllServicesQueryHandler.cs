using AutoMapper;
using InmarDashboard.Application.Common.DTOs;
using InmarDashboard.Domain.Interfaces;
using MediatR;

namespace InmarDashboard.Application.Services.Queries.GetAllServices;

public class GetAllServicesQueryHandler : IRequestHandler<GetAllServicesQuery, List<ServiceInfoDto>>
{
    private readonly IServiceInfoRepository _serviceRepository;
    private readonly IMapper _mapper;

    public GetAllServicesQueryHandler(IServiceInfoRepository serviceRepository, IMapper mapper)
    {
        _serviceRepository = serviceRepository;
        _mapper = mapper;
    }

    public async Task<List<ServiceInfoDto>> Handle(GetAllServicesQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Domain.Entities.ServiceInfo> services;

        if (!string.IsNullOrEmpty(request.Type))
            services = await _serviceRepository.GetServicesByTypeAsync(request.Type);
        else if (!string.IsNullOrEmpty(request.Environment))
            services = await _serviceRepository.GetServicesByEnvironmentAsync(request.Environment);
        else if (!string.IsNullOrEmpty(request.Category))
            services = await _serviceRepository.GetServicesByCategoryAsync(request.Category);
        else
            services = await _serviceRepository.GetAllServicesAsync();

        return _mapper.Map<List<ServiceInfoDto>>(services);
    }
}
