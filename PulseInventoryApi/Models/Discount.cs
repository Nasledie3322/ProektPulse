using System;

namespace PulseInventoryApi.Models;

public class Discount
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public decimal Percentage { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public Product Product { get; set; } = null!;
}
