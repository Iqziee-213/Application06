namespace Application06.Models
{
    public class NotificationConfig
    {
        // Global configuration option flags
        public int DefaultNumberOfNotifications { get; set; } = 3;
        public string NotificationStyle { get; set; } = "Compact"; // Options: "Compact" or "Detailed"
    }
}