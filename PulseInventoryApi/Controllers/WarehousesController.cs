using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.DTOs.Warehouse;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _service;

    public WarehousesController(IWarehouseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(ApiResponse.Ok(await _service.GetAllAsync()));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var warehouse = await _service.GetByIdAsync(id);
        if (warehouse == null) return NotFound();
        return Ok(ApiResponse.Ok(warehouse));
    }

    [Authorize(Roles = Roles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> Create(CreateWarehouseDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponse.Ok(created));
    }

    [Authorize(Roles = Roles.AdminOrManager)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateWarehouseDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (updated == null) return NotFound();
        return Ok(ApiResponse.Ok(updated));
    }

    [Authorize(Roles = Roles.AdminOrManager)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
