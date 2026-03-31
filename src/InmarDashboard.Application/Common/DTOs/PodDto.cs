using InmarDashboard.Application.Common.Mappings;
using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Application.Common.DTOs;

public class PodDto : IMapFrom<Pod>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string NodeName { get; set; } = string.Empty;
    public string PodIP { get; set; } = string.Empty;
    public int RestartCount { get; set; }
    public DateTime StartTime { get; set; }
    public string Phase { get; set; } = string.Empty;
}
