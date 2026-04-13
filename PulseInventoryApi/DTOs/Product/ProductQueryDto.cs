using System.ComponentModel.DataAnnotations;
using PulseInventoryApi.DTOs.Common;

namespace PulseInventoryApi.DTOs.Product;

public class ProductQueryDto : PagedQueryDto
{
    [StringLength(200)]
    public string? Search { get; set; }

    [Range(0, 999999999)]
    public decimal? MinPrice { get; set; }

    [Range(0, 999999999)]
    public decimal? MaxPrice { get; set; }

    public bool? InStockOnly { get; set; }

    public int? WarehouseId { get; set; }
}
