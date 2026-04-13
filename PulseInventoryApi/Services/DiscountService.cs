using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.DTOs.Discount;
using PulseInventoryApi.Models;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services;

public class DiscountService : IDiscountService
{
    private readonly AppDbContext _context;

    public DiscountService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DiscountDto>> GetActiveDiscountsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Discounts
            .AsNoTracking()
            .Where(d => d.StartDate <= now && d.EndDate >= now)
            .Select(d => new DiscountDto
            {
                Id = d.Id,
                ProductId = d.ProductId,
                Percentage = d.Percentage,
                StartDate = d.StartDate,
                EndDate = d.EndDate
            })
            .ToListAsync();
    }

    public async Task<List<DiscountDto>> GetProductDiscountsAsync(int productId)
    {
        return await _context.Discounts
            .AsNoTracking()
            .Where(d => d.ProductId == productId)
            .Select(d => new DiscountDto
            {
                Id = d.Id,
                ProductId = d.ProductId,
                Percentage = d.Percentage,
                StartDate = d.StartDate,
                EndDate = d.EndDate
            })
            .ToListAsync();
    }

    public async Task<DiscountDto> CreateAsync(CreateDiscountDto dto)
    {
        var discount = new Discount
        {
            ProductId = dto.ProductId,
            Percentage = dto.Percentage,
            StartDate = dto.StartDate.ToUniversalTime(),
            EndDate = dto.EndDate.ToUniversalTime()
        };

        _context.Discounts.Add(discount);
        await _context.SaveChangesAsync();

        return new DiscountDto
        {
            Id = discount.Id,
            ProductId = discount.ProductId,
            Percentage = discount.Percentage,
            StartDate = discount.StartDate,
            EndDate = discount.EndDate
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var discount = await _context.Discounts.FindAsync(id);
        if (discount == null) return false;

        _context.Discounts.Remove(discount);
        await _context.SaveChangesAsync();

        return true;
    }
}
