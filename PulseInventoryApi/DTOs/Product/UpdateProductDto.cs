using System.ComponentModel.DataAnnotations;

namespace PulseInventoryApi.DTOs.Product;

public class UpdateProductDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 999999999)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public int? WarehouseId { get; set; }

    [Url(ErrorMessage = "Invalid URL format for ImageUrl")]
    public string? ImageUrl { get; set; }
}
