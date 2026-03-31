using InmarDashboard.Domain.Entities;
using InmarDashboard.Domain.Interfaces;
using InmarDashboard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InmarDashboard.Infrastructure.Repositories;

public class ServiceInfoRepository : IServiceInfoRepository
{
    private readonly DashboardDbContext _context;

    public ServiceInfoRepository(DashboardDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ServiceInfo>> GetAllServicesAsync()
    {
        return await _context.Services
            .AsNoTracking()
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<ServiceInfo>> GetServicesByTypeAsync(string type)
    {
        return await _context.Services
            .Where(s => s.Type == type)
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<ServiceInfo>> GetServicesByEnvironmentAsync(string environment)
    {
        return await _context.Services
            .Where(s => s.Environment == environment)
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<ServiceInfo>> GetServicesByCategoryAsync(string category)
    {
        return await _context.Services
            .Where(s => s.Category == category)
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<ServiceInfo?> GetServiceByIdAsync(Guid id)
    {
        return await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddServiceAsync(ServiceInfo service)
    {
        await _context.Services.AddAsync(service);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateServiceAsync(ServiceInfo service)
    {
        _context.Services.Update(service);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteServiceAsync(Guid id)
    {
        var service = await _context.Services.FindAsync(id);
        if (service != null)
        {
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
        }
    }
}
