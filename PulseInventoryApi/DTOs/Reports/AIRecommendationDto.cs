namespace PulseInventoryApi.DTOs.Reports;

public class AIRecommendationDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public decimal AvgDailySales { get; set; }
    public int RecommendedRestockAmount { get; set; }
    public int DaysUntilDepletion { get; set; }
}
