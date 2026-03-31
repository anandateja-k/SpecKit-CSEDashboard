using InmarDashboard.Domain.Interfaces;
using InmarDashboard.Infrastructure.Kubernetes;
using InmarDashboard.Infrastructure.Persistence;
using InmarDashboard.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InmarDashboard.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            // Use InMemory database for development
            services.AddDbContext<DashboardDbContext>(options =>
                options.UseInMemoryDatabase("InmarDashboard"));
        }
        else
        {
            services.AddDbContext<DashboardDbContext>(options =>
                options.UseSqlServer(connectionString,
                    b => b.MigrationsAssembly(typeof(DashboardDbContext).Assembly.FullName)));
        }

        services.AddScoped<IClusterRepository, ClusterRepository>();
        services.AddScoped<IDeploymentRepository, DeploymentRepository>();
        services.AddScoped<IServiceInfoRepository, ServiceInfoRepository>();
        services.AddScoped<DataSeeder>();
        services.AddSingleton<IKubernetesLiveService, KubernetesLiveService>();

        return services;
    }
}
