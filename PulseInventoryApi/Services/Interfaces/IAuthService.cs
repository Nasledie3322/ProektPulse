using PulseInventoryApi.DTOs.Auth;

namespace PulseInventoryApi.Services.Interfaces;

public interface IAuthService
{
    Task<RegisterResponseDto> Register(RegisterDto dto);
    Task<LoginResponseDto> Login(LoginDto dto);
}
