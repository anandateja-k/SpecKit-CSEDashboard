using InmarDashboard.Domain.Entities;

namespace InmarDashboard.Domain.Interfaces;

public interface IServiceInfoRepository
{
    Task<IEnumerable<ServiceInfo>> GetAllServicesAsync();
    Task<IEnumerable<ServiceInfo>> GetServicesByTypeAsync(string type);
    Task<IEnumerable<ServiceInfo>> GetServicesByEnvironmentAsync(string environment);
    Task<IEnumerable<ServiceInfo>> GetServicesByCategoryAsync(string category);
    Task<ServiceInfo?> GetServiceByIdAsync(Guid id);
    Task AddServiceAsync(ServiceInfo service);
    Task UpdateServiceAsync(ServiceInfo service);
    Task DeleteServiceAsync(Guid id);
}
