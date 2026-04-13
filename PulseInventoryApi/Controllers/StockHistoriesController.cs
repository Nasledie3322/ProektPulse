using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StockHistoriesController : ControllerBase
{
    private readonly IStockHistoryService _service;

    public StockHistoriesController(IStockHistoryService service)
    {
        _service = service;
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        var history = await _service.GetByProductIdAsync(productId);
        return Ok(ApiResponse.Ok(history));
    }
}
