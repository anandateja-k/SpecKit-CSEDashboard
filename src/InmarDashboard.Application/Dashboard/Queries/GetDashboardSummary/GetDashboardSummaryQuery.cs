using InmarDashboard.Application.Common.DTOs;
using MediatR;

namespace InmarDashboard.Application.Dashboard.Queries.GetDashboardSummary;

public record GetDashboardSummaryQuery : IRequest<DashboardSummaryDto>;
