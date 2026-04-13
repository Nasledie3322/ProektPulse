namespace PulseInventoryApi.Models;

public class CreateOrderModel
{
    public List<OrderItemModel> Items { get; set; } = new();
}