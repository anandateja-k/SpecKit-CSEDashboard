using AutoMapper;
using InmarDashboard.Application.Common.Mappings;
using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Application.Common.DTOs;

public class CronJobDto : IMapFrom<CronJobInfo>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NamespaceName { get; set; } = string.Empty;
    public string ClusterName { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public bool IsSuspended { get; set; }
    public DateTime? LastScheduleTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<CronJobInfo, CronJobDto>()
            .ForMember(d => d.NamespaceName, opt => opt.MapFrom(s => s.Namespace.Name))
            .ForMember(d => d.ClusterName, opt => opt.MapFrom(s => s.Namespace.Cluster.Name));
    }
}
