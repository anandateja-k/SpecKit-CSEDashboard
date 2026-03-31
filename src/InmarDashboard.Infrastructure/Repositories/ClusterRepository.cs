using InmarDashboard.Domain.Entities;
using InmarDashboard.Domain.Interfaces;
using InmarDashboard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InmarDashboard.Infrastructure.Repositories;

public class ClusterRepository : IClusterRepository
{
    private readonly DashboardDbContext _context;

    public ClusterRepository(DashboardDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<KubernetesCluster>> GetAllClustersAsync()
    {
        return await _context.Clusters
            .Include(c => c.Namespaces)
                .ThenInclude(n => n.Deployments)
                    .ThenInclude(d => d.Pods)
            .Include(c => c.Namespaces)
                .ThenInclude(n => n.CronJobs)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<KubernetesCluster?> GetClusterByIdAsync(Guid id)
    {
        return await _context.Clusters
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<KubernetesCluster?> GetClusterWithDetailsAsync(Guid id)
    {
        return await _context.Clusters
            .Include(c => c.Namespaces)
                .ThenInclude(n => n.Deployments)
                    .ThenInclude(d => d.Pods)
            .Include(c => c.Namespaces)
                .ThenInclude(n => n.CronJobs)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddClusterAsync(KubernetesCluster cluster)
    {
        await _context.Clusters.AddAsync(cluster);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateClusterAsync(KubernetesCluster cluster)
    {
        _context.Clusters.Update(cluster);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteClusterAsync(Guid id)
    {
        var cluster = await _context.Clusters.FindAsync(id);
        if (cluster != null)
        {
            _context.Clusters.Remove(cluster);
            await _context.SaveChangesAsync();
        }
    }
}
