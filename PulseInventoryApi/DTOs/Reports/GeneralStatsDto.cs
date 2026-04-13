using System.Collections.Generic;

namespace PulseInventoryApi.DTOs.Reports;

public class TopProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int TotalSold { get; set; }
    public decimal RevenueGenerated { get; set; }
}

public class GeneralStatsDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrdersCount { get; set; }
    public int TotalSoldProducts { get; set; }
    public List<TopProductDto> TopProducts { get; set; } = new();
}
