namespace PulseInventoryApi.DTOs.Product;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int? WarehouseId { get; set; }
    public string? ImageUrl { get; set; }
    public decimal? ActiveDiscountPercentage { get; set; }
    public DateTime? ActiveDiscountEndDate { get; set; }
}
