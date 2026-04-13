using Microsoft.AspNetCore.Identity;
using PulseInventoryApi.Models;

namespace PulseInventoryApi.Infrastructure.Identity;

public class DefaultUsersSeederHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DefaultUsersSeederHostedService> _logger;

    public DefaultUsersSeederHostedService(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<DefaultUsersSeederHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await SeedUser("SeedUsers:Admin", Roles.Admin);
        await SeedUser("SeedUsers:Manager", Roles.Manager);
        await SeedUser("SeedUsers:Accountant", Roles.Accountant);
    }

    private async Task SeedUser(string sectionKey, string role)
    {
        var userName = _configuration[$"{sectionKey}:UserName"];
        var email = _configuration[$"{sectionKey}:Email"];
        var password = _configuration[$"{sectionKey}:Password"];
        var fullName = _configuration[$"{sectionKey}:FullName"];

        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fullName))
        {
            _logger.LogInformation("{Section} seed skipped (not configured).", sectionKey);
            return;
        }

        using var scope = _serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleManager.RoleExistsAsync(role))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
            if (!roleResult.Succeeded)
            {
                _logger.LogWarning("User seed failed: cannot create role {Role}: {Errors}",
                    role, string.Join("; ", roleResult.Errors.Select(e => e.Description)));
                return;
            }
        }

        var user = await userManager.FindByNameAsync(userName);
        if (user == null)
        {
            user = new AppUser
            {
                UserName = userName,
                Email = email,
                FullName = fullName
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                _logger.LogWarning("User seed failed: cannot create user {UserName}: {Errors}",
                    userName, string.Join("; ", createResult.Errors.Select(e => e.Description)));
                return;
            }

            _logger.LogInformation("Seed user created: {UserId} ({UserName})", user.Id, userName);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var addRoleResult = await userManager.AddToRoleAsync(user, role);
            if (!addRoleResult.Succeeded)
            {
                _logger.LogWarning("User seed failed: cannot add role {Role} to {UserName}: {Errors}",
                    role, userName, string.Join("; ", addRoleResult.Errors.Select(e => e.Description)));
                return;
            }

            _logger.LogInformation("Role {Role} assigned to {UserName}", role, userName);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
