using AutoMapper;
using InmarDashboard.Application.Common.DTOs;
using InmarDashboard.Domain.Interfaces;
using MediatR;

namespace InmarDashboard.Application.Dashboard.Queries.GetDashboardSummary;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IClusterRepository _clusterRepository;
    private readonly IServiceInfoRepository _serviceRepository;
    private readonly IMapper _mapper;

    public GetDashboardSummaryQueryHandler(
        IClusterRepository clusterRepository,
        IServiceInfoRepository serviceRepository,
        IMapper mapper)
    {
        _clusterRepository = clusterRepository;
        _serviceRepository = serviceRepository;
        _mapper = mapper;
    }

    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var clusters = (await _clusterRepository.GetAllClustersAsync()).ToList();
        var services = (await _serviceRepository.GetAllServicesAsync()).ToList();

        var allNamespaces = clusters.SelectMany(c => c.Namespaces).ToList();
        var allDeployments = allNamespaces.SelectMany(n => n.Deployments).ToList();
        var allPods = allDeployments.SelectMany(d => d.Pods).ToList();
        var allCronJobs = allNamespaces.SelectMany(n => n.CronJobs).ToList();

        var environmentGroups = services.GroupBy(s => s.Environment);

        return new DashboardSummaryDto
        {
            TotalClusters = clusters.Count,
            TotalNamespaces = allNamespaces.Count,
            TotalDeployments = allDeployments.Count,
            TotalPods = allPods.Count,
            TotalCronJobs = allCronJobs.Count,
            TotalApis = services.Count(s => s.Type == "API"),
            HealthyDeployments = allDeployments.Count(d => d.Status == "Running" || d.Status == "Available"),
            UnhealthyDeployments = allDeployments.Count(d => d.Status != "Running" && d.Status != "Available"),
            RunningPods = allPods.Count(p => p.Phase == "Running"),
            FailedPods = allPods.Count(p => p.Phase == "Failed"),
            Clusters = _mapper.Map<List<ClusterDto>>(clusters),
            EnvironmentSummaries = environmentGroups.Select(g => new EnvironmentSummaryDto
            {
                Environment = g.Key,
                ApiCount = g.Count(s => s.Type == "API"),
                CronJobCount = g.Count(s => s.Type == "CronJob"),
                WebAppCount = g.Count(s => s.Type == "WebApp"),
                HealthyCount = g.Count(s => s.IsActive),
                UnhealthyCount = g.Count(s => !s.IsActive)
            }).ToList()
        };
    }
}
