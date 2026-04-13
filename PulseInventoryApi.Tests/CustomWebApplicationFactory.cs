using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PulseInventoryApi.Data;
using PulseInventoryApi.Models;

namespace PulseInventoryApi.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private static readonly InMemoryDatabaseRoot DbRoot = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        // Minimal hosting reads configuration very early in Program.cs.
        // Environment variables are guaranteed to be available at that time.
        Environment.SetEnvironmentVariable("Jwt__Key", Convert.ToBase64String(Guid.NewGuid().ToByteArray()).PadRight(64, 'x'));
        Environment.SetEnvironmentVariable("Jwt__Issuer", "PulseInventoryApi");
        Environment.SetEnvironmentVariable("Jwt__Audience", "PulseInventoryApi");

        builder.ConfigureServices(services =>
        {
            // Remove the app's Npgsql DbContext configuration so we can replace it with InMemory for tests.
            services.RemoveAll<AppDbContext>();
            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));
            services.RemoveAll(typeof(IDbContextOptionsConfiguration<AppDbContext>));

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase("tests", DbRoot);
            });

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
        });
    }

    public async Task<(string userId, string userName, string password)> CreateUserAsync(string role)
    {
        await using var scope = Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleManager.RoleExistsAsync(role))
        {
            var createdRole = await roleManager.CreateAsync(new IdentityRole(role));
            if (!createdRole.Succeeded)
                throw new InvalidOperationException(string.Join("; ", createdRole.Errors.Select(e => e.Description)));
        }

        var userName = "u" + Guid.NewGuid().ToString("N")[..8];
        var password = "Pass_123!";

        var user = new AppUser
        {
            UserName = userName,
            Email = $"{userName}@example.com",
            FullName = "Test User"
        };

        var created = await userManager.CreateAsync(user, password);
        if (!created.Succeeded)
            throw new InvalidOperationException(string.Join("; ", created.Errors.Select(e => e.Description)));

        var addRole = await userManager.AddToRoleAsync(user, role);
        if (!addRole.Succeeded)
            throw new InvalidOperationException(string.Join("; ", addRole.Errors.Select(e => e.Description)));

        return (user.Id, userName, password);
    }
}
