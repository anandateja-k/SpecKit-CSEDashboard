using AutoMapper;
using InmarDashboard.Application.Common.Mappings;
using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Application.Common.DTOs;

public class DeploymentDto : IMapFrom<Deployment>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NamespaceName { get; set; } = string.Empty;
    public string ClusterName { get; set; } = string.Empty;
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
    public int PodCount { get; set; }
    public List<PodDto> Pods { get; set; } = new();

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Deployment, DeploymentDto>()
            .ForMember(d => d.NamespaceName, opt => opt.MapFrom(s => s.Namespace.Name))
            .ForMember(d => d.ClusterName, opt => opt.MapFrom(s => s.Namespace.Cluster.Name))
            .ForMember(d => d.PodCount, opt => opt.MapFrom(s => s.Pods.Count));
    }
}
