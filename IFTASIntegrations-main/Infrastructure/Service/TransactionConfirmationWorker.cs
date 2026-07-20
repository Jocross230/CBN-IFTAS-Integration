namespace IFTASIntegration.Infrastructure.Service
{
    public class TransactionConfirmationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TransactionIngestionWorker> _logger;

        public TransactionConfirmationWorker(ILogger<TransactionIngestionWorker> logger,IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("TransactionConfirmationWorker started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var confirmer =
                        scope.ServiceProvider.GetRequiredService<TransactionConfirmationService>();

                    var end = DateTime.UtcNow;
                    var start = end.AddHours(-24); // ✅ LAST 24 HOURS ONLY

                    await confirmer.ConfirmAsync(start, end, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Transaction confirmation failed. Will retry.");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

    }

}
