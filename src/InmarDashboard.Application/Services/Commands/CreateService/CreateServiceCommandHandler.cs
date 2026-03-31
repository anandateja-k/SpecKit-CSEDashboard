using AutoMapper;
using InmarDashboard.Application.Common.DTOs;
using InmarDashboard.Domain.Entities;
using InmarDashboard.Domain.Interfaces;
using MediatR;

namespace InmarDashboard.Application.Services.Commands.CreateService;

public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, ServiceInfoDto>
{
    private readonly IServiceInfoRepository _serviceRepository;
    private readonly IMapper _mapper;

    public CreateServiceCommandHandler(IServiceInfoRepository serviceRepository, IMapper mapper)
    {
        _serviceRepository = serviceRepository;
        _mapper = mapper;
    }

    public async Task<ServiceInfoDto> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = new ServiceInfo
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Type = request.Type,
            Description = request.Description,
            Environment = request.Environment,
            Category = request.Category,
            Url = request.Url,
            SwaggerUrl = request.SwaggerUrl,
            HealthCheckUrl = request.HealthCheckUrl,
            Repository = request.Repository,
            AzureDevOpsLink = request.AzureDevOpsLink,
            Team = request.Team,
            ContactEmail = request.ContactEmail,
            Notes = request.Notes,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedAt = DateTime.UtcNow
        };

        await _serviceRepository.AddServiceAsync(service);
        return _mapper.Map<ServiceInfoDto>(service);
    }
}
