using System.ComponentModel.DataAnnotations;

namespace PulseInventoryApi.DTOs.Warehouse;

public class CreateWarehouseDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string Location { get; set; } = string.Empty;
}
