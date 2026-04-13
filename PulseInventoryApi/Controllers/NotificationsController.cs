using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.AdminManagerAccountant)]
public class NotificationsController : ControllerBase
{
    private readonly INotificationsService _notificationsService;

    public NotificationsController(INotificationsService notificationsService)
    {
        _notificationsService = notificationsService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var roles = Roles.All.Where(User.IsInRole).ToList();
        var result = await _notificationsService.GetForRolesAsync(roles, page, pageSize);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var roles = Roles.All.Where(User.IsInRole).ToList();
        await _notificationsService.MarkReadAsync(id, roles);
        return NoContent();
    }
}
