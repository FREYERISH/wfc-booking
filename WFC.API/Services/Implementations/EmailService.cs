using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using WFC.API.Services.Interfaces;

namespace WFC.API.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendBookingConfirmationEmailAsync(
            string toEmail,
            string playerName,
            string matchDetails,
            string bookingId,
            decimal amount)
        {
            try
            {
                var subject = "Booking Confirmation - WFC Match";
                var body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #4CAF50;'>Booking Confirmed! ✓</h2>
                        <p>Dear {playerName},</p>
                        <p>Your booking has been confirmed successfully!</p>
                        
                        <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <h3>Match Details:</h3>
                            <p><strong>Match:</strong> {matchDetails}</p>
                            <p><strong>Booking ID:</strong> {bookingId}</p>
                            <p><strong>Amount Paid:</strong> ₹{amount}</p>
                        </div>
                        
                        <p>Thank you for booking with WFC. See you on the field!</p>
                        
                        <p style='color: #666; font-size: 12px; margin-top: 30px;'>
                            If you need to cancel this booking, please contact us.
                        </p>
                    </body>
                    </html>";

                return await SendEmailAsync(toEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending booking confirmation email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendBookingCancellationEmailAsync(
            string toEmail,
            string playerName,
            string matchDetails,
            decimal refundAmount)
        {
            try
            {
                var subject = "Booking Cancellation - WFC Match";
                var body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #f44336;'>Booking Cancelled</h2>
                        <p>Dear {playerName},</p>
                        <p>Your booking has been cancelled as requested.</p>
                        
                        <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <h3>Cancellation Details:</h3>
                            <p><strong>Match:</strong> {matchDetails}</p>
                            <p><strong>Refund Amount:</strong> ₹{refundAmount}</p>
                        </div>
                        
                        <p>The refund will be processed within 5-7 business days to your original payment method.</p>
                        
                        <p>We hope to see you in future matches!</p>
                    </body>
                    </html>";

                return await SendEmailAsync(toEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending cancellation email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendWaitingListNotificationAsync(
            string toEmail,
            string playerName,
            string matchDetails)
        {
            try
            {
                var subject = "Slot Available - WFC Match";
                var body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #2196F3;'>Good News! A Slot is Now Available</h2>
                        <p>Dear {playerName},</p>
                        <p>A slot has become available for the match you were waiting for!</p>
                        
                        <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <h3>Match Details:</h3>
                            <p><strong>Match:</strong> {matchDetails}</p>
                        </div>
                        
                        <p style='color: #f44336;'><strong>Important:</strong> This slot is reserved for you for the next 30 minutes. Please book soon!</p>
                        
                        <p>Visit the booking page to complete your booking.</p>
                    </body>
                    </html>";

                return await SendEmailAsync(toEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending waiting list notification to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendPaymentReceiptAsync(
            string toEmail,
            string playerName,
            string matchDetails,
            string transactionId,
            decimal amount)
        {
            try
            {
                var subject = "Payment Receipt - WFC Match";
                var body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2 style='color: #4CAF50;'>Payment Receipt</h2>
                        <p>Dear {playerName},</p>
                        <p>Thank you for your payment. Here are your transaction details:</p>
                        
                        <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                            <h3>Transaction Details:</h3>
                            <p><strong>Match:</strong> {matchDetails}</p>
                            <p><strong>Transaction ID:</strong> {transactionId}</p>
                            <p><strong>Amount Paid:</strong> ₹{amount}</p>
                            <p><strong>Payment Date:</strong> {DateTime.Now:dd MMM yyyy, hh:mm tt}</p>
                            <p><strong>Status:</strong> <span style='color: #4CAF50;'>Successful</span></p>
                        </div>
                        
                        <p>Keep this receipt for your records.</p>
                    </body>
                    </html>";

                return await SendEmailAsync(toEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending payment receipt to {Email}", toEmail);
                return false;
            }
        }

        private async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    _configuration["EmailSettings:SenderName"],
                    _configuration["EmailSettings:SenderEmail"]));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(
                        _configuration["EmailSettings:SmtpHost"],
                        int.Parse(_configuration["EmailSettings:SmtpPort"]),
                        SecureSocketOptions.StartTls);

                    await client.AuthenticateAsync(
                        _configuration["EmailSettings:SenderEmail"],
                        _configuration["EmailSettings:Password"]);

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {Email}", toEmail);
                return false;
            }
        }
    }
}