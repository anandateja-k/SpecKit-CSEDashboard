using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Domain.Interfaces;

public interface IDeploymentRepository
{
    Task<IEnumerable<Deployment>> GetAllDeploymentsAsync();
    Task<IEnumerable<Deployment>> GetDeploymentsByClusterAsync(Guid clusterId);
    Task<IEnumerable<Deployment>> GetDeploymentsByNamespaceAsync(Guid namespaceId);
    Task<Deployment?> GetDeploymentByIdAsync(Guid id);
    Task<Deployment?> GetDeploymentWithPodsAsync(Guid id);
    Task AddDeploymentAsync(Deployment deployment);
    Task UpdateDeploymentAsync(Deployment deployment);
}
