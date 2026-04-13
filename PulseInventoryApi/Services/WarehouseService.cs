using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.DTOs.Warehouse;
using PulseInventoryApi.Models;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services;

public class WarehouseService : IWarehouseService
{
    private readonly AppDbContext _context;

    public WarehouseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<WarehouseDto>> GetAllAsync()
    {
        return await _context.Warehouses
            .AsNoTracking()
            .Select(w => new WarehouseDto { Id = w.Id, Name = w.Name, Location = w.Location })
            .ToListAsync();
    }

    public async Task<WarehouseDto?> GetByIdAsync(int id)
    {
        var warehouse = await _context.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id);
        if (warehouse == null) return null;

        return new WarehouseDto { Id = warehouse.Id, Name = warehouse.Name, Location = warehouse.Location };
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseDto dto)
    {
        var warehouse = new Warehouse
        {
            Name = dto.Name,
            Location = dto.Location
        };

        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync();

        return new WarehouseDto { Id = warehouse.Id, Name = warehouse.Name, Location = warehouse.Location };
    }

    public async Task<WarehouseDto?> UpdateAsync(int id, CreateWarehouseDto dto)
    {
        var warehouse = await _context.Warehouses.FindAsync(id);
        if (warehouse == null) return null;

        warehouse.Name = dto.Name;
        warehouse.Location = dto.Location;

        await _context.SaveChangesAsync();

        return new WarehouseDto { Id = warehouse.Id, Name = warehouse.Name, Location = warehouse.Location };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var warehouse = await _context.Warehouses.FindAsync(id);
        if (warehouse == null) return false;

        _context.Warehouses.Remove(warehouse);
        await _context.SaveChangesAsync();

        return true;
    }
}
