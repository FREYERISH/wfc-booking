
using Microsoft.Extensions.DependencyInjection;
using WFC.API.Repositories.Interfaces;

namespace WFC.API.BackgroundServices
{
    public class MatchStatusProcessorService : BackgroundService
    {
        private readonly ILogger<MatchStatusProcessorService> _logger;
        private readonly IServiceProvider _serviceProvider;

        private readonly TimeSpan _checkInterval =
            TimeSpan.FromMinutes(5);

        public MatchStatusProcessorService(
            ILogger<MatchStatusProcessorService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "MatchStatusProcessorService started at: {time}",
                DateTimeOffset.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await DeactivateCompletedMatchesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error while deactivating completed matches");
                }

                try
                {
                    await Task.Delay(_checkInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }

            _logger.LogInformation(
                "MatchStatusProcessorService stopped at: {time}",
                DateTimeOffset.Now);
        }

        private async Task DeactivateCompletedMatchesAsync()
        {
            using var scope = _serviceProvider.CreateScope();

            var matchRepository = scope.ServiceProvider
                .GetRequiredService<IMatchRepository>();

            _logger.LogDebug(
                "Checking for completed matches at: {time}",
                DateTimeOffset.Now);

            var affectedCount =
                await matchRepository.DeactivateCompletedMatchesAsync();

            if (affectedCount > 0)
            {
                _logger.LogInformation(
                    "Deactivated {Count} completed matches",
                    affectedCount);
            }
        }
    }
}
