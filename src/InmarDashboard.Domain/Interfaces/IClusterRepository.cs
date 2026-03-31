using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Domain.Interfaces;

public interface IClusterRepository
{
    Task<IEnumerable<KubernetesCluster>> GetAllClustersAsync();
    Task<KubernetesCluster?> GetClusterByIdAsync(Guid id);
    Task<KubernetesCluster?> GetClusterWithDetailsAsync(Guid id);
    Task AddClusterAsync(KubernetesCluster cluster);
    Task UpdateClusterAsync(KubernetesCluster cluster);
    Task DeleteClusterAsync(Guid id);
}
