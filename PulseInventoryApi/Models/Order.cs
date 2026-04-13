namespace PulseInventoryApi.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Created;

    public AppUser User { get; set; } = null!;
    public List<OrderItem> Items { get; set; } = new();
}
