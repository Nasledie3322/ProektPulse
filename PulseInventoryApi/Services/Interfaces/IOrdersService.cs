using PulseInventoryApi.DTOs.Orders;
using PulseInventoryApi.Infrastructure.Pagination;

namespace PulseInventoryApi.Services.Interfaces;

public interface IOrdersService
{
    Task<OrderDto?> CreateOrderAsync(string userId, CreateOrderDto dto);
    Task<PagedResult<OrderDto>> GetOrdersAsync(OrderQueryDto query, string? userId = null);
    Task<OrderDto> CancelOrderAsync(int orderId, string? userId = null);
}
