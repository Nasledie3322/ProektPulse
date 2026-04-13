using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.DTOs.Product;
using PulseInventoryApi.Infrastructure.Pagination;
using PulseInventoryApi.Models;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ProductService> _logger;

        public ProductService(AppDbContext context, IMemoryCache cache, ILogger<ProductService> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        public async Task<PagedResult<ProductDto>> Get(ProductQueryDto query)
        {
            var productsQuery = _context.Products.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim().ToLower();
                productsQuery = productsQuery.Where(p => p.Name.ToLower().Contains(search));
            }

            if (query.MinPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price >= query.MinPrice.Value);

            if (query.MaxPrice.HasValue)
                productsQuery = productsQuery.Where(p => p.Price <= query.MaxPrice.Value);

            if (query.InStockOnly == true)
                productsQuery = productsQuery.Where(p => p.StockQuantity > 0);

            if (query.WarehouseId.HasValue)
                productsQuery = productsQuery.Where(p => p.WarehouseId == query.WarehouseId.Value);

            var totalCount = await productsQuery.CountAsync();

            var items = await productsQuery
                .Include(p => p.Discounts)
                .OrderBy(p => p.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(p => ToDto(p))
                .ToListAsync();

            return new PagedResult<ProductDto>
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount,
                Items = items
            };
        }

        public async Task<ProductDto?> GetById(int id)
        {
            var cacheKey = $"product:{id}";
            if (_cache.TryGetValue(cacheKey, out ProductDto? cached) && cached != null)
                return cached;

            var product = await _context.Products
                .Include(p => p.Discounts)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return null;

            var dto = ToDto(product);
            _cache.Set(cacheKey, dto, TimeSpan.FromSeconds(60));
            return dto;
        }

        public async Task<ProductDto> Create(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                WarehouseId = dto.WarehouseId,
                ImageUrl = dto.ImageUrl
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created product {ProductId}", product.Id);
            return ToDto(product);
        }

        public async Task<ProductDto?> Update(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            int previousStock = product.StockQuantity;
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.WarehouseId = dto.WarehouseId;
            product.ImageUrl = dto.ImageUrl;

            if (previousStock != product.StockQuantity)
            {
                _context.StockHistories.Add(new StockHistory
                {
                    ProductId = product.Id,
                    Change = product.StockQuantity - previousStock,
                    Reason = "Manual",
                    PreviousStock = previousStock,
                    NewStock = product.StockQuantity
                });
            }

            await _context.SaveChangesAsync();

            _cache.Remove($"product:{id}");
            return ToDto(product);
        }

        public async Task<bool> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            _cache.Remove($"product:{id}");
            return true;
        }

        private static ProductDto ToDto(Product product)
        {
            var now = DateTime.UtcNow;
            var activeDiscount = product.Discounts?.FirstOrDefault(d => d.StartDate <= now && d.EndDate >= now);

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                WarehouseId = product.WarehouseId,
                ImageUrl = product.ImageUrl,
                ActiveDiscountPercentage = activeDiscount?.Percentage,
                ActiveDiscountEndDate = activeDiscount?.EndDate
            };
        }
    }
}
