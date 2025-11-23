namespace NotificationService.Models;

public class Notification
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public NotificationType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}

public enum NotificationType
{
    OrderCreated,
    InventoryUpdated,
    OutOfStock,
    OrderConfirmed,
    OrderFailed
}
