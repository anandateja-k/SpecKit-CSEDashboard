namespace InmarDashboard.Domain.Entities;

public class KubernetesCluster
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ResourceGroup { get; set; } = string.Empty;
    public string SubscriptionId { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string KubernetesVersion { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int NodeCount { get; set; }
    public DateTime LastSyncedAt { get; set; }
    public ICollection<Namespace> Namespaces { get; set; } = new List<Namespace>();
}
