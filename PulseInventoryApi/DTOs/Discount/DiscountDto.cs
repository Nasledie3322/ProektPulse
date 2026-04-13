using System;

namespace PulseInventoryApi.DTOs.Discount;

public class DiscountDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public decimal Percentage { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
