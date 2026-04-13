using System;
using System.ComponentModel.DataAnnotations;

namespace PulseInventoryApi.DTOs.Discount;

public class CreateDiscountDto
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(0.01, 100)]
    public decimal Percentage { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }
}
