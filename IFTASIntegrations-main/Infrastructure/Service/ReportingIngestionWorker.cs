namespace IFTASIntegration.Infrastructure.Service
{
    public class ReportingIngestionWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ReportingIngestionWorker> _logger;

        public ReportingIngestionWorker(IServiceScopeFactory scopeFactory, ILogger<ReportingIngestionWorker> logger)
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

                await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
            }
        }

        protected async Task RunIngestionAsync(CancellationToken token)
        {
            using var scope = _scopeFactory.CreateScope();
            var reportingService = scope.ServiceProvider.GetRequiredService<ReportingIngestionService>();

            var end = DateTime.UtcNow;
            var start = end.AddHours(-24); // ✅ LAST 24 HOURS

            _logger.LogInformation(
                "Starting reporting ingestion from {Start} to {End}",
                start, end);

            try
            {
                await reportingService.IngestAllAsync(start, end, token);
                _logger.LogInformation("Reporting ingestion completed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Reporting ingestion failed for period {Start} - {End}",
                    start, end);
            }
        }

    }

}
