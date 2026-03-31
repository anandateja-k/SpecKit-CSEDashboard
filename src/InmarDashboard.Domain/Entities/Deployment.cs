namespace InmarDashboard.Domain.Entities;

public class Deployment
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid NamespaceId { get; set; }
    public Namespace Namespace { get; set; } = null!;
    public string Image { get; set; } = string.Empty;
    public int Replicas { get; set; }
    public int ReadyReplicas { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public string CpuRequest { get; set; } = string.Empty;
    public string MemoryRequest { get; set; } = string.Empty;
    public string CpuLimit { get; set; } = string.Empty;
    public string MemoryLimit { get; set; } = string.Empty;
    public ICollection<Pod> Pods { get; set; } = new List<Pod>();
}
