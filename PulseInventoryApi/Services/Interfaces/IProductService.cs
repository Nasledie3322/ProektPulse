using PulseInventoryApi.DTOs.Product;
using PulseInventoryApi.Infrastructure.Pagination;

namespace PulseInventoryApi.Services.Interfaces
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> Get(ProductQueryDto query);
        Task<ProductDto?> GetById(int id);
        Task<ProductDto> Create(CreateProductDto dto);
        Task<ProductDto?> Update(int id, UpdateProductDto dto);
        Task<bool> Delete(int id);
    }
}
