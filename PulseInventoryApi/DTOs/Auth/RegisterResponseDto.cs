namespace PulseInventoryApi.DTOs.Auth;

public class RegisterResponseDto
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
}
