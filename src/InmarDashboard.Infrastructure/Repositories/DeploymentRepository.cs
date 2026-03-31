using InmarDashboard.Domain.Entities;
using InmarDashboard.Domain.Interfaces;
using InmarDashboard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InmarDashboard.Infrastructure.Repositories;

public class DeploymentRepository : IDeploymentRepository
{
    private readonly DashboardDbContext _context;

    public DeploymentRepository(DashboardDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Deployment>> GetAllDeploymentsAsync()
    {
        return await _context.Deployments
            .Include(d => d.Namespace)
                .ThenInclude(n => n.Cluster)
            .Include(d => d.Pods)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Deployment>> GetDeploymentsByClusterAsync(Guid clusterId)
    {
        return await _context.Deployments
            .Include(d => d.Namespace)
                .ThenInclude(n => n.Cluster)
            .Include(d => d.Pods)
            .Where(d => d.Namespace.ClusterId == clusterId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Deployment>> GetDeploymentsByNamespaceAsync(Guid namespaceId)
    {
        return await _context.Deployments
            .Include(d => d.Namespace)
                .ThenInclude(n => n.Cluster)
            .Include(d => d.Pods)
            .Where(d => d.NamespaceId == namespaceId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Deployment?> GetDeploymentByIdAsync(Guid id)
    {
        return await _context.Deployments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Deployment?> GetDeploymentWithPodsAsync(Guid id)
    {
        return await _context.Deployments
            .Include(d => d.Namespace)
                .ThenInclude(n => n.Cluster)
            .Include(d => d.Pods)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task AddDeploymentAsync(Deployment deployment)
    {
        await _context.Deployments.AddAsync(deployment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateDeploymentAsync(Deployment deployment)
    {
        _context.Deployments.Update(deployment);
        await _context.SaveChangesAsync();
    }
}
