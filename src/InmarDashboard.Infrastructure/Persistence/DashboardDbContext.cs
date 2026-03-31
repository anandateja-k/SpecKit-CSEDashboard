using InmarDashboard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InmarDashboard.Infrastructure.Persistence;

public class DashboardDbContext : DbContext
{
    public DashboardDbContext(DbContextOptions<DashboardDbContext> options)
        : base(options)
    {
    }

    public DbSet<KubernetesCluster> Clusters => Set<KubernetesCluster>();
    public DbSet<Namespace> Namespaces => Set<Namespace>();
    public DbSet<Deployment> Deployments => Set<Deployment>();
    public DbSet<Pod> Pods => Set<Pod>();
    public DbSet<CronJobInfo> CronJobs => Set<CronJobInfo>();
    public DbSet<ApiEndpoint> ApiEndpoints => Set<ApiEndpoint>();
    public DbSet<ServiceInfo> Services => Set<ServiceInfo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<KubernetesCluster>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasMany(e => e.Namespaces)
                  .WithOne(n => n.Cluster)
                  .HasForeignKey(n => n.ClusterId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Namespace>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasMany(e => e.Deployments)
                  .WithOne(d => d.Namespace)
                  .HasForeignKey(d => d.NamespaceId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.CronJobs)
                  .WithOne(c => c.Namespace)
                  .HasForeignKey(c => c.NamespaceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Deployment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasMany(e => e.Pods)
                  .WithOne(p => p.Deployment)
                  .HasForeignKey(p => p.DeploymentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Pod>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<CronJobInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<ApiEndpoint>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<ServiceInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });
    }
}
