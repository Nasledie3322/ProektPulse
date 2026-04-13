using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.DTOs.Orders;
using PulseInventoryApi.Infrastructure.Errors;
using PulseInventoryApi.Infrastructure.Pagination;
using PulseInventoryApi.Models;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services;

public class OrdersService : IOrdersService
{
    private readonly AppDbContext _context;
    private readonly ILogger<OrdersService> _logger;

    public OrdersService(AppDbContext context, ILogger<OrdersService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<OrderDto?> CreateOrderAsync(string userId, CreateOrderDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted);

        try
        {
            var productNames = new Dictionary<int, string>();

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = 0,
                Status = OrderStatus.Created
            };

            foreach (var item in dto.Items)
            {
                var product = await _context.Products
                    .FromSqlInterpolated($"""SELECT * FROM "Products" WHERE "Id" = {item.ProductId} FOR UPDATE""")
                    .FirstOrDefaultAsync();

                if (product == null)
                    throw new ApiException(StatusCodes.Status400BadRequest, "Product not available");

                if (product.StockQuantity < item.Quantity)
                    throw new ApiException(StatusCodes.Status409Conflict, $"Insufficient stock: {product.Name}");

                productNames[product.Id] = product.Name;

                int previousStock = product.StockQuantity;
                product.StockQuantity -= item.Quantity;

                _context.StockHistories.Add(new StockHistory
                {
                    ProductId = product.Id,
                    Change = -item.Quantity,
                    Reason = "Order",
                    PreviousStock = previousStock,
                    NewStock = product.StockQuantity
                });

                decimal finalPrice = product.Price;
                var now = DateTime.UtcNow;
                var activeDiscount = await _context.Discounts
                    .Where(d => d.ProductId == product.Id && d.StartDate <= now && d.EndDate >= now)
                    .FirstOrDefaultAsync();

                if (activeDiscount != null)
                {
                    finalPrice = finalPrice - (finalPrice * (activeDiscount.Percentage / 100m));
                }

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = finalPrice
                };

                order.TotalAmount += finalPrice * item.Quantity;
                order.Items.Add(orderItem);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Created order {OrderId} for user {UserId}", order.Id, userId);

            return new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                Items = order.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = productNames.GetValueOrDefault(i.ProductId, string.Empty),
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<PagedResult<OrderDto>> GetOrdersAsync(OrderQueryDto query, string? userId = null)
    {
        IQueryable<Order> ordersQuery = _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .ThenInclude(i => i.Product);

        if (!string.IsNullOrWhiteSpace(userId))
            ordersQuery = ordersQuery.Where(o => o.UserId == userId);

        var totalCount = await ordersQuery.CountAsync();

        var items = await ordersQuery
            .OrderByDescending(o => o.OrderDate)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                Items = o.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            })
            .ToListAsync();

        return new PagedResult<OrderDto>
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            Items = items
        };
    }

    public async Task<OrderDto> CancelOrderAsync(int orderId, string? userId = null)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted);

        try
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                throw new ApiException(StatusCodes.Status404NotFound, "Order not found");

            if (!string.IsNullOrEmpty(userId) && order.UserId != userId)
                throw new ApiException(StatusCodes.Status403Forbidden, "You do not have permission to cancel this order");

            if (order.Status == OrderStatus.Cancelled)
                return await MapOrderDto(orderId);

            if (order.Status == OrderStatus.Completed)
                throw new ApiException(StatusCodes.Status409Conflict, "Completed order cannot be cancelled");

            foreach (var item in order.Items)
            {
                var product = await _context.Products
                    .FromSqlInterpolated($"""SELECT * FROM "Products" WHERE "Id" = {item.ProductId} FOR UPDATE""")
                    .FirstOrDefaultAsync();

                if (product != null)
                {
                    int previousStock = product.StockQuantity;
                    product.StockQuantity += item.Quantity;

                    _context.StockHistories.Add(new StockHistory
                    {
                        ProductId = product.Id,
                        Change = item.Quantity,
                        Reason = "Cancel",
                        PreviousStock = previousStock,
                        NewStock = product.StockQuantity
                    });
                }
            }

            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Cancelled order {OrderId}", orderId);
            return await MapOrderDto(orderId);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task<OrderDto> MapOrderDto(int orderId)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstAsync(o => o.Id == orderId);

        return new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status.ToString(),
            Items = order.Items.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
    }
}
