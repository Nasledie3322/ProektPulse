using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.DTOs.Auth;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.Register(dto);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.Login(dto);
        return Ok(ApiResponse.Ok(result));
    }
}
