using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace PulseInventoryApi.Tests;

public class SmokeTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SmokeTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task SwaggerJson_IsAvailable()
    {
        var client = _factory.CreateClient();
        var resp = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task Auth_Register_Then_Login_ReturnsToken()
    {
        var client = _factory.CreateClient();

        var userName = "u" + Guid.NewGuid().ToString("N")[..8];
        var password = "Pass_123!";

        var reg = await client.PostAsJsonAsync("/api/auth/register", new
        {
            userName,
            email = $"{userName}@example.com",
            fullName = "Test User",
            password
        });
        reg.EnsureSuccessStatusCode();

        var token = await HttpTestHelpers.LoginAndGetTokenAsync(client, userName, password);
        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public async Task Accountant_Cannot_Create_Product()
    {
        var client = _factory.CreateClient();
        var (_, userName, password) = await _factory.CreateUserAsync("Accountant");
        var token = await HttpTestHelpers.LoginAndGetTokenAsync(client, userName, password);
        client.SetBearer(token);

        var resp = await client.PostAsJsonAsync("/api/products", new
        {
            name = "X",
            description = "X",
            price = 1.23,
            stockQuantity = 1
        });

        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task Manager_Can_Create_Product()
    {
        var client = _factory.CreateClient();
        var (_, userName, password) = await _factory.CreateUserAsync("Manager");
        var token = await HttpTestHelpers.LoginAndGetTokenAsync(client, userName, password);
        client.SetBearer(token);

        var resp = await client.PostAsJsonAsync("/api/products", new
        {
            name = "Test",
            description = "Desc",
            price = 10.5,
            stockQuantity = 2
        });

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
    }
}
