namespace InmarDashboard.Domain.Entities;

public class Namespace
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid ClusterId { get; set; }
    public KubernetesCluster Cluster { get; set; } = null!;
    public string Status { get; set; } = string.Empty;
    public ICollection<Deployment> Deployments { get; set; } = new List<Deployment>();
    public ICollection<CronJobInfo> CronJobs { get; set; } = new List<CronJobInfo>();
}
