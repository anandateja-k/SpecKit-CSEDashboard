using InmarDashboard.Infrastructure;
using InmarDashboard.Infrastructure.Persistence;

namespace InmarDashboard.Api;

public class DataSeederHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DataSeederHostedService> _logger;
    private readonly IConfiguration _configuration;

    public DataSeederHostedService(IServiceProvider serviceProvider, ILogger<DataSeederHostedService> logger, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                var clusters = _configuration.GetSection("Kubernetes:Clusters").Get<string[]>() ?? Array.Empty<string>();
                _logger.LogInformation("Starting background data seeding from {Count} Kubernetes clusters: {Clusters}", clusters.Length, string.Join(", ", clusters));
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<DashboardDbContext>();
                var seederLogger = scope.ServiceProvider.GetRequiredService<ILogger<DataSeeder>>();
                var seeder = new DataSeeder(context, seederLogger, clusters);
                await seeder.SeedAsync();
                _logger.LogInformation("Background data seeding completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Background data seeding failed.");
            }
        }, cancellationToken);

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
