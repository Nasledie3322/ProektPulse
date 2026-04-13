using PulseInventoryApi.DTOs.Warehouse;

namespace PulseInventoryApi.Services.Interfaces;

public interface IWarehouseService
{
    Task<List<WarehouseDto>> GetAllAsync();
    Task<WarehouseDto?> GetByIdAsync(int id);
    Task<WarehouseDto> CreateAsync(CreateWarehouseDto dto);
    Task<WarehouseDto?> UpdateAsync(int id, CreateWarehouseDto dto);
    Task<bool> DeleteAsync(int id);
}
