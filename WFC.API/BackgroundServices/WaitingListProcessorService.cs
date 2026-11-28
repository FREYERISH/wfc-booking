// BackgroundServices/WaitingListProcessorService.cs
using Microsoft.Extensions.DependencyInjection;
using WFC.API.Repositories.Interfaces;
using WFC.API.Services.Interfaces;
using WFC.API.Utilities;

namespace WFC.API.BackgroundServices
{
    public class WaitingListProcessorService : BackgroundService
    {
        private readonly ILogger<WaitingListProcessorService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(2); // Check every 2 minutes

        public WaitingListProcessorService(
            ILogger<WaitingListProcessorService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("WaitingListProcessorService started at: {time}", DateTimeOffset.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessExpiredWaitingListNotificationsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing waiting list");
                }

                // Wait for the next interval
                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("WaitingListProcessorService stopped at: {time}", DateTimeOffset.Now);
        }

        private async Task ProcessExpiredWaitingListNotificationsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var waitingListRepository = scope.ServiceProvider.GetRequiredService<IWaitingListRepository>();
            var matchRepository = scope.ServiceProvider.GetRequiredService<IMatchRepository>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            try
            {
                _logger.LogDebug("Checking for expired waiting list notifications at: {time}", DateTimeOffset.Now);

                // Get all expired notifications (people who were notified but didn't book within time limit)
                var expiredNotifications = await waitingListRepository.GetExpiredNotificationsAsync();

                foreach (var expiredEntry in expiredNotifications)
                {
                    try
                    {
                        _logger.LogInformation(
                            "Processing expired notification for {Email} on match {MatchId}",
                            expiredEntry.Email,
                            expiredEntry.MatchId);

                        // Mark as expired
                        expiredEntry.Status = Constants.WaitingListStatusExpired;
                        await waitingListRepository.UpdateAsync(expiredEntry);

                        // Get next person in queue for this match
                        var nextInQueue = await waitingListRepository.GetNextInQueueAsync(expiredEntry.MatchId);

                        if (nextInQueue != null)
                        {
                            // Check if slots are still available
                            var match = await matchRepository.GetByIdAsync(expiredEntry.MatchId);

                            if (match != null && match.AvailableSlots >= nextInQueue.NumberOfPlayers)
                            {
                                // Notify next person
                                var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                                var expiryMinutes = configuration.GetValue<int>("BookingSettings:WaitingListNotificationExpiryMinutes");

                                nextInQueue.Status = Constants.WaitingListStatusNotified;
                                nextInQueue.NotifiedAt = DateTime.Now;
                                nextInQueue.ExpiryTime = DateTime.Now.AddMinutes(expiryMinutes);

                                await waitingListRepository.UpdateAsync(nextInQueue);

                                var matchDetails = $"{match.Location} - {match.MatchDate:dd MMM yyyy, hh:mm tt}";
                                await emailService.SendWaitingListNotificationAsync(
                                    nextInQueue.Email,
                                    nextInQueue.PlayerName,
                                    matchDetails);

                                _logger.LogInformation(
                                    "Notified next person in queue: {Email} for match {MatchId}",
                                    nextInQueue.Email,
                                    nextInQueue.MatchId);
                            }
                            else
                            {
                                _logger.LogInformation(
                                    "No slots available for next person in queue for match {MatchId}",
                                    expiredEntry.MatchId);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Error processing expired notification for waiting list entry {WaitingListId}",
                            expiredEntry.WaitingListId);
                    }
                }

                if (expiredNotifications.Any())
                {
                    _logger.LogInformation(
                        "Processed {Count} expired waiting list notifications",
                        expiredNotifications.Count());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in ProcessExpiredWaitingListNotificationsAsync");
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("WaitingListProcessorService is stopping");
            await base.StopAsync(cancellationToken);
        }
    }
}