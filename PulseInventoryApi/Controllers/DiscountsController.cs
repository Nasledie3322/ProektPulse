using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.DTOs.Discount;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DiscountsController : ControllerBase
{
    private readonly IDiscountService _service;

    public DiscountsController(IDiscountService service)
    {
        _service = service;
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActiveDiscounts()
    {
        return Ok(ApiResponse.Ok(await _service.GetActiveDiscountsAsync()));
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetProductDiscounts(int productId)
    {
        return Ok(ApiResponse.Ok(await _service.GetProductDiscountsAsync(productId)));
    }

    [Authorize(Roles = Roles.AdminOrManager)]
    [HttpPost]
    public async Task<IActionResult> Create(CreateDiscountDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return Ok(ApiResponse.Ok(created));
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
