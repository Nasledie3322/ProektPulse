namespace PulseInventoryApi.DTOs.Reports;

public class OrdersSummaryRowDto
{
    public DateTime Day { get; set; }
    public int OrdersCount { get; set; }
    public decimal TotalAmount { get; set; }
}
