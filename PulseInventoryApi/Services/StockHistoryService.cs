using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.DTOs.Product;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services;

public class StockHistoryService : IStockHistoryService
{
    private readonly AppDbContext _context;

    public StockHistoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StockHistoryDto>> GetByProductIdAsync(int productId)
    {
        return await _context.StockHistories
            .AsNoTracking()
            .Include(sh => sh.Product)
            .Where(sh => sh.ProductId == productId)
            .OrderByDescending(sh => sh.CreatedAt)
            .Select(sh => new StockHistoryDto
            {
                Id = sh.Id,
                ProductId = sh.ProductId,
                ProductName = sh.Product.Name,
                Change = sh.Change,
                Reason = sh.Reason,
                PreviousStock = sh.PreviousStock,
                NewStock = sh.NewStock,
                CreatedAt = sh.CreatedAt
            })
            .ToListAsync();
    }
}
