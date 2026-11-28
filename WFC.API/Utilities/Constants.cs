namespace WFC.API.Utilities
{
    public static class Constants
    {
        public const string BookingStatusPending = "Pending";
        public const string BookingStatusConfirmed = "Confirmed";
        public const string BookingStatusCancelled = "Cancelled";

        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusCompleted = "Completed";
        public const string PaymentStatusFailed = "Failed";
        public const string PaymentStatusRefunded = "Refunded";

        public const string RazorpayStatusCreated = "Created";
        public const string RazorpayStatusAuthorized = "Authorized";
        public const string RazorpayStatusCaptured = "Captured";
        public const string RazorpayStatusFailed = "Failed";
        public const string RazorpayStatusRefunded = "Refunded";

        public const string WaitingListStatusActive = "Active";
        public const string WaitingListStatusNotified = "Notified";
        public const string WaitingListStatusConverted = "Converted";
        public const string WaitingListStatusExpired = "Expired";

        public const string NotificationTypeEmail = "Email";
        public const string NotificationTypeWhatsApp = "WhatsApp";

        public const string NotificationStatusSent = "Sent";
        public const string NotificationStatusFailed = "Failed";
        public const string NotificationStatusPending = "Pending";
    }
}
