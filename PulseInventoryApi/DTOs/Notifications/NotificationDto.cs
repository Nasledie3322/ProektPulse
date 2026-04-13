namespace PulseInventoryApi.DTOs.Notifications;

public class NotificationDto
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? ProductId { get; set; }
    public bool IsRead { get; set; }
}
