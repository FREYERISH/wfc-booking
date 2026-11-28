// BackgroundServices/BookingExpiryService.cs
using Microsoft.Extensions.DependencyInjection;
using WFC.API.Services.Interfaces;

namespace WFC.API.BackgroundServices
{
    public class BookingExpiryService : BackgroundService
    {
        private readonly ILogger<BookingExpiryService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1); // Check every minute

        public BookingExpiryService(
            ILogger<BookingExpiryService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("BookingExpiryService started at: {time}", DateTimeOffset.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessExpiredBookingsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing expired bookings");
                }

                // Wait for the next interval
                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("BookingExpiryService stopped at: {time}", DateTimeOffset.Now);
        }

        private async Task ProcessExpiredBookingsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

            try
            {
                _logger.LogDebug("Checking for expired bookings at: {time}", DateTimeOffset.Now);

                var result = await bookingService.ProcessExpiredBookingsAsync();

                if (result.Success)
                {
                    var expiredCount = result.Data;
                    if (expiredCount)
                    {
                        _logger.LogInformation("Processed expired bookings successfully at: {time}", DateTimeOffset.Now);
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to process expired bookings: {message}", result.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in ProcessExpiredBookingsAsync");
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("BookingExpiryService is stopping");
            await base.StopAsync(cancellationToken);
        }
    }
}