namespace InmarDashboard.Application.Common.DTOs;

public class DashboardSummaryDto
{
    public int TotalClusters { get; set; }
    public int TotalNamespaces { get; set; }
    public int TotalDeployments { get; set; }
    public int TotalPods { get; set; }
    public int TotalCronJobs { get; set; }
    public int TotalApis { get; set; }
    public int HealthyDeployments { get; set; }
    public int UnhealthyDeployments { get; set; }
    public int RunningPods { get; set; }
    public int FailedPods { get; set; }
    public List<ClusterDto> Clusters { get; set; } = new();
    public List<EnvironmentSummaryDto> EnvironmentSummaries { get; set; } = new();
}

public class EnvironmentSummaryDto
{
    public string Environment { get; set; } = string.Empty;
    public int ApiCount { get; set; }
    public int CronJobCount { get; set; }
    public int WebAppCount { get; set; }
    public int HealthyCount { get; set; }
    public int UnhealthyCount { get; set; }
}
