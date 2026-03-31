using AutoMapper;
using InmarDashboard.Application.Common.Mappings;
using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Application.Common.DTOs;

public class ClusterDto : IMapFrom<KubernetesCluster>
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
    public int NamespaceCount { get; set; }
    public int DeploymentCount { get; set; }
    public int PodCount { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<KubernetesCluster, ClusterDto>()
            .ForMember(d => d.NamespaceCount, opt => opt.MapFrom(s => s.Namespaces.Count))
            .ForMember(d => d.DeploymentCount, opt => opt.MapFrom(s => s.Namespaces.SelectMany(n => n.Deployments).Count()))
            .ForMember(d => d.PodCount, opt => opt.MapFrom(s => s.Namespaces.SelectMany(n => n.Deployments).SelectMany(d => d.Pods).Count()));
    }
}
