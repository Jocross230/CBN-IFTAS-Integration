using IFTASIntegration.Infrastructure.Data;
//using IFTASIntegration.Interface;

namespace IFTASIntegration.Infrastructure.Service
{
    public class TransactionIngestionWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TransactionIngestionWorker> _logger;

        public TransactionIngestionWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<TransactionIngestionWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await RetryHelper.ExecuteAsync(
                    () => RunIngestionAsync(stoppingToken),
                    _logger);

                await Task.Delay(TimeSpan.FromHours(4), stoppingToken);
            }
        }

        private async Task RunIngestionAsync(CancellationToken token)
        {
            using var scope = _scopeFactory.CreateScope();

            var ingestionService = scope.ServiceProvider
                .GetRequiredService<TransactionIngestionService>();

            var end = DateTime.UtcNow;
            var start = end.AddHours(-24); // ✅ LAST 24 HOURS

            _logger.LogInformation(
                "Starting transaction ingestion for period {Start} - {End}",
                start, end);

            try
            {
                await ingestionService.IngestAsync(start, end, token);
                _logger.LogInformation("Transaction ingestion completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Transaction ingestion failed for period {Start} - {End}",
                    start, end);
            }
        }


    }

}


