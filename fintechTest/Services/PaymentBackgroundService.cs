using fintechTest.Data;
using Microsoft.EntityFrameworkCore;

namespace fintechTest.Services
{
    public class PaymentBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PaymentBackgroundService> _logger;

        public PaymentBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<PaymentBackgroundService> logger)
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
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var providerClient = scope.ServiceProvider.GetRequiredService<IProviderClient>();

                    var pending = await context.Operations
                        .Where(o => o.Status == "PROCESSING")
                        .ToListAsync(stoppingToken);

                    foreach (var op in pending)
                    {
                        _logger.LogInformation("Retrying payment for {OperationId}", op.OperationId);

                        try
                        {
                            var response = await providerClient.SendPaymentAsync(
                                op.OperationId,
                                op.Amount,
                                op.Currency);

                            if (!string.IsNullOrEmpty(response.ProviderPaymentId))
                            {
                                op.ProviderPaymentId = response.ProviderPaymentId;
                                op.UpdatedAt = DateTime.UtcNow;
                                await context.SaveChangesAsync(stoppingToken);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Retry failed for {OperationId}", op.OperationId);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Background worker error");
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}