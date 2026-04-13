using PulseInventoryApi.DTOs.Product;

namespace PulseInventoryApi.Services.Interfaces;

public interface IStockHistoryService
{
    Task<List<StockHistoryDto>> GetByProductIdAsync(int productId);
}
