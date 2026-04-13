using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.DTOs.Orders;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Models;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IOrdersService _ordersService;


    public OrdersController(UserManager<AppUser> userManager, IOrdersService ordersService)
    {
        _userManager = userManager;
        _ordersService = ordersService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
        if (user == null) return Unauthorized();

        var created = await _ordersService.CreateOrderAsync(user.Id, dto);
        return Ok(ApiResponse.Ok(created!));
    }

	    [Authorize(Roles = Roles.AdminManagerAccountant + "," + Roles.User)]
	    [HttpGet]
	    public async Task<IActionResult> GetOrders([FromQuery] OrderQueryDto query)
	    {
	        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
	        if (user == null) return Unauthorized();

	        string? userIdFilter = null;
	        if (User.IsInRole(Roles.User) && !User.IsInRole(Roles.Admin) && !User.IsInRole(Roles.Manager) && !User.IsInRole(Roles.Accountant))
	            userIdFilter = user.Id;

	        var orders = await _ordersService.GetOrdersAsync(query, userIdFilter);
	        return Ok(ApiResponse.Ok(orders));
	    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
        if (user == null) return Unauthorized();

        string? userIdFilter = null;
        if (User.IsInRole(Roles.User) && !User.IsInRole(Roles.Admin) && !User.IsInRole(Roles.Manager) && !User.IsInRole(Roles.Accountant))
            userIdFilter = user.Id;

        var result = await _ordersService.CancelOrderAsync(id, userIdFilter);
        return Ok(ApiResponse.Ok(result));
    }
}
