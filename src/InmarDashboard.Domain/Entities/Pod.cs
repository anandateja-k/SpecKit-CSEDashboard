namespace InmarDashboard.Domain.Entities;

public class Pod
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid DeploymentId { get; set; }
    public Deployment Deployment { get; set; } = null!;
    public string Status { get; set; } = string.Empty;
    public string NodeName { get; set; } = string.Empty;
    public string PodIP { get; set; } = string.Empty;
    public int RestartCount { get; set; }
    public DateTime StartTime { get; set; }
    public string Phase { get; set; } = string.Empty;
}
