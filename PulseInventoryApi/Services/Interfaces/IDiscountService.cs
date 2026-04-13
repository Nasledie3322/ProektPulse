using PulseInventoryApi.DTOs.Discount;

namespace PulseInventoryApi.Services.Interfaces;

public interface IDiscountService
{
    Task<List<DiscountDto>> GetActiveDiscountsAsync();
    Task<List<DiscountDto>> GetProductDiscountsAsync(int productId);
    Task<DiscountDto> CreateAsync(CreateDiscountDto dto);
    Task<bool> DeleteAsync(int id);
}
