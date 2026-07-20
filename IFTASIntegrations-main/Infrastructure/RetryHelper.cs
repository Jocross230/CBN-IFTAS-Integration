namespace IFTASIntegration.Infrastructure
{
    public static class RetryHelper
    {
        public static async Task ExecuteAsync(
            Func<Task> action,
            ILogger logger,
            int maxRetries = 3)
        {
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    await action();
                    return;
                }
                catch (Exception ex) when (attempt < maxRetries)
                {
                    logger.LogWarning(
                        ex,
                        "Retry attempt {Attempt} failed. Retrying...",
                        attempt);

                    await Task.Delay(TimeSpan.FromSeconds(attempt * 2));
                }
            }

            // Last attempt – let it crash so monitoring picks it up
            await action();
        }
    }

}
