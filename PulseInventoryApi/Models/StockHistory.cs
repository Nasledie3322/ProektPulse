using System;

namespace PulseInventoryApi.Models;

public class StockHistory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Change { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int PreviousStock { get; set; }
    public int NewStock { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
}
