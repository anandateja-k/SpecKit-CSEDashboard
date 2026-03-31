namespace InmarDashboard.Domain.Entities;

public class CronJobInfo
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid NamespaceId { get; set; }
    public Namespace Namespace { get; set; } = null!;
    public string Schedule { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public bool IsSuspended { get; set; }
    public DateTime? LastScheduleTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
