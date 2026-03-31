namespace InmarDashboard.Domain.Interfaces;

public interface IKubernetesLiveService
{
    Task<IEnumerable<LiveCronJobResult>> GetCronJobsAsync(string? context = null, string? namespaceName = null);
    Task<IEnumerable<LiveServiceResult>> GetServicesAsync(string? context = null, string? namespaceName = null);
    Task<IEnumerable<string>> GetAvailableContextsAsync();
    Task<PodLogsResult> GetPodLogsAsync(string name, string namespaceName, string context, string type, int tailLines = 200);
}

public class PodLogsResult
{
    public string PodName { get; set; } = string.Empty;
    public string ContainerName { get; set; } = string.Empty;
    public string Logs { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public int RestartCount { get; set; }
}

public class LiveCronJobResult
{
    public string Name { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public string Cluster { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public bool IsSuspended { get; set; }
    public int ActiveJobs { get; set; }
    public DateTime? LastScheduleTime { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> Containers { get; set; } = new();
    public List<string> Images { get; set; } = new();
}

public class LiveServiceResult
{
    public string Name { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public string Cluster { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string ClusterIP { get; set; } = string.Empty;
    public string ExternalIP { get; set; } = string.Empty;
    public List<string> Ports { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public Dictionary<string, string> Selector { get; set; } = new();
}
