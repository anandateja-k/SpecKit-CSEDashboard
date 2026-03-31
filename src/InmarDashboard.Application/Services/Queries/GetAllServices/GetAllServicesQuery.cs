using InmarDashboard.Application.Common.DTOs;
using MediatR;

namespace InmarDashboard.Application.Services.Queries.GetAllServices;

public record GetAllServicesQuery(string? Type = null, string? Environment = null, string? Category = null) : IRequest<List<ServiceInfoDto>>;
