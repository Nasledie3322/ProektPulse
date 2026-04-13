namespace PulseInventoryApi.Models;

public class Notification
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string AudienceRole { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? ProductId { get; set; }
    public bool IsRead { get; set; }
}
