using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using PulseInventoryApi.DTOs.Auth;
using PulseInventoryApi.Infrastructure.Errors;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Models;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services;

public class AuthService : IAuthService
{
    private const string DefaultUserRole = Roles.User;

    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<RegisterResponseDto> Register(RegisterDto dto)
    {
        if (!await _roleManager.RoleExistsAsync(DefaultUserRole))
        {
            var created = await _roleManager.CreateAsync(new IdentityRole(DefaultUserRole));
            if (!created.Succeeded)
                throw new ApiException(StatusCodes.Status500InternalServerError, "Unable to create default role");
        }

        var user = new AppUser
        {
            UserName = dto.UserName,
            Email = dto.Email,
            FullName = dto.FullName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new ApiException(StatusCodes.Status400BadRequest, string.Join("; ", result.Errors.Select(e => e.Description)));

        var addRoleResult = await _userManager.AddToRoleAsync(user, DefaultUserRole);
        if (!addRoleResult.Succeeded)
            throw new ApiException(StatusCodes.Status500InternalServerError, "Unable to assign role");

        _logger.LogInformation("Registered user {UserId} ({UserName})", user.Id, user.UserName);

        return new RegisterResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName ?? string.Empty,
            Roles = new List<string> { DefaultUserRole }
        };
    }

    public async Task<LoginResponseDto> Login(LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.UserName);
        if (user == null)
            throw new ApiException(StatusCodes.Status401Unauthorized, "Invalid username or password", "Unauthorized");

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
            throw new ApiException(StatusCodes.Status401Unauthorized, "Invalid username or password", "Unauthorized");

        var roles = await _userManager.GetRolesAsync(user);
        var (token, expiresAtUtc) = CreateJwt(user, roles);

        _logger.LogInformation("User logged in {UserId} ({UserName})", user.Id, user.UserName);

        return new LoginResponseDto
        {
            UserId = user.Id,
            UserName = user.UserName ?? string.Empty,
            Roles = roles.ToList(),
            Token = token,
            ExpiresAtUtc = expiresAtUtc
        };
    }

    private (string token, DateTime expiresAtUtc) CreateJwt(AppUser user, IEnumerable<string> roles)
    {
        var keyString = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(keyString))
            throw new ApiException(StatusCodes.Status500InternalServerError, "JWT signing key is not configured");

        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];

        var expiresAtUtc = DateTime.UtcNow.AddHours(1);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

        if (!string.IsNullOrWhiteSpace(user.FullName))
            claims.Add(new Claim("full_name", user.FullName));

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
