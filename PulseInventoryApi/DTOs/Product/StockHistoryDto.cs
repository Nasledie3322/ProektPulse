using System;

namespace PulseInventoryApi.DTOs.Product;

public class StockHistoryDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Change { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int PreviousStock { get; set; }
    public int NewStock { get; set; }
    public DateTime CreatedAt { get; set; }
}
