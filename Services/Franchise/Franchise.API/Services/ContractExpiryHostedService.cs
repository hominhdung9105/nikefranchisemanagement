using Franchise.Application.Interface.Repositories;

namespace Franchise.API.Services;

public class ContractExpiryHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ContractExpiryHostedService> _logger;

    public ContractExpiryHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<ContractExpiryHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IFranchiseContractRepository>();
                var expired = await repository.ExpireSentContractsAsync(DateTime.UtcNow);

                if (expired > 0)
                    _logger.LogInformation("Expired {Count} stale sent contracts.", expired);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to expire stale contracts.");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
