using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using WFC.API.Services.Interfaces;

namespace WFC.API.Services.Implementations
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<WhatsAppService> _logger;
        private readonly string _adminWhatsAppNumber;

        public WhatsAppService(IConfiguration configuration, ILogger<WhatsAppService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _adminWhatsAppNumber = _configuration["WhatsAppSettings:AdminWhatsAppNumber"];

            // Initialize Twilio
            var accountSid = _configuration["WhatsAppSettings:TwilioAccountSid"];
            var authToken = _configuration["WhatsAppSettings:TwilioAuthToken"];
            TwilioClient.Init(accountSid, authToken);
        }

        public async Task<bool> SendBookingNotificationToAdminAsync(
            string playerName,
            string matchDetails,
            int totalBookings,
            int availableSlots)
        {
            try
            {
                var message = $@"
                                🎉 *New Booking Alert!*

                                👤 *Player:* {playerName}
                                ⚽ *Match:* {matchDetails}
                                📊 *Total Bookings:* {totalBookings}
                                🎫 *Available Slots:* {availableSlots}

                                Book now at your WFC portal!";

                return await SendWhatsAppMessageAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending booking notification to admin");
                return false;
            }
        }

        public async Task<bool> SendCancellationNotificationToAdminAsync(
            string playerName,
            string matchDetails,
            int availableSlots)
        {
            try
            {
                var message = $@"
                                ❌ *Booking Cancelled*

                                👤 *Player:* {playerName}
                                ⚽ *Match:* {matchDetails}
                                🎫 *Available Slots Now:* {availableSlots}

                                A slot has been freed up!";

                return await SendWhatsAppMessageAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending cancellation notification to admin");
                return false;
            }
        }

        public async Task<bool> SendMatchSummaryToAdminAsync(
            int matchId,
            string matchDetails,
            List<string> playerNames,
            int totalBookings)
        {
            try
            {
                var playerList = string.Join("\n", playerNames.Select((name, index) => $"{index + 1}. {name}"));

                var message = $@"
                                📋 *Match Summary*

                                ⚽ *Match:* {matchDetails}
                                👥 *Total Players:* {totalBookings}

                                *Player List:*
                                {playerList}

                                Good luck everyone! ⚽";

                return await SendWhatsAppMessageAsync(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending match summary to admin");
                return false;
            }
        }

        private async Task<bool> SendWhatsAppMessageAsync(string messageBody)
        {
            try
            {
                var fromNumber = _configuration["WhatsAppSettings:TwilioWhatsAppNumber"];

                var message = await MessageResource.CreateAsync(
                    body: messageBody,
                    from: new PhoneNumber(fromNumber),
                    to: new PhoneNumber(_adminWhatsAppNumber)
                );

                _logger.LogInformation("WhatsApp message sent successfully. SID: {Sid}", message.Sid);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending WhatsApp message");
                return false;
            }
        }
    }
}