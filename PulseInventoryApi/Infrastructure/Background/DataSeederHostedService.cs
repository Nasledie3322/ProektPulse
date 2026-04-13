using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Models;

namespace PulseInventoryApi.Infrastructure.Background;

public class DataSeederHostedService : IHostedService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<DataSeederHostedService> _logger;

    public DataSeederHostedService(IServiceProvider sp, ILogger<DataSeederHostedService> logger)
    {
        _sp = sp;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        using var scope = _sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        // --- 1. Seed User role account ---
        await SeedUserAccount(userManager, scope);

        // --- 2. Smart Seeding: Warehouses ---
        _logger.LogInformation("Smart seeding demo data...");

        var defaultWarehouses = new[]
        {
            new Warehouse { Name = "Основной склад", Location = "Душанбе, ул. Рудаки 10" },
            new Warehouse { Name = "Склад Душанбе", Location = "Душанбе, ул. Исмоили Сомони 42" },
            new Warehouse { Name = "Склад Худжанд", Location = "Худжанд, ул. Ленина 15" },
            new Warehouse { Name = "Склад Кулоб", Location = "Куляб, ул. Сомони 5" }
        };

        var kulobWh = await db.Warehouses.FirstOrDefaultAsync(w => w.Name == "Склад Kulob", ct);
        if (kulobWh != null)
        {
            kulobWh.Name = "Склад Кулоб";
            await db.SaveChangesAsync(ct);
        }

        foreach (var w in defaultWarehouses)
        {
            if (!await db.Warehouses.AnyAsync(x => x.Name == w.Name, ct))
            {
                db.Warehouses.Add(w);
            }
        }
        await db.SaveChangesAsync(ct);

        var dbWarehouses = await db.Warehouses.ToListAsync(ct);

        // --- 4. Smart Seeding: External JSON Products ---
        if (await db.Products.CountAsync(ct) < 50)
        {
            _logger.LogInformation("Purging old data to load external JSON seed...");
            db.OrderItems.RemoveRange(db.OrderItems);
            db.Orders.RemoveRange(db.Orders);
            db.StockHistories.RemoveRange(db.StockHistories);
            db.Discounts.RemoveRange(db.Discounts);
            db.Products.RemoveRange(db.Products);
            await db.SaveChangesAsync(ct);
        }

        var productsPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "products.json");
        var rnd = new Random(42);
        if (File.Exists(productsPath))
        {
            var seedProductsText = await File.ReadAllTextAsync(productsPath, ct);
            using var document = System.Text.Json.JsonDocument.Parse(seedProductsText);
            var seedProducts = document.RootElement.EnumerateArray();
            
            foreach (var item in seedProducts)
            {
                var name = item.GetProperty("Name").GetString();
                var targetWhName = item.GetProperty("TargetWarehouse").GetString();
                var wh = dbWarehouses.FirstOrDefault(w => w.Name == targetWhName);
                if (wh == null) continue;

                if (!await db.Products.AnyAsync(p => p.Name == name && p.WarehouseId == wh.Id, ct))
                {
                    var p = new Product
                    {
                        Name = name,
                        Description = item.GetProperty("Description").GetString(),
                        Price = item.GetProperty("Price").GetDecimal(),
                        StockQuantity = rnd.Next(10, 200),
                        WarehouseId = wh.Id,
                        ImageUrl = item.GetProperty("ImageUrl").GetString()
                    };
                    db.Products.Add(p);
                }
            }
            await db.SaveChangesAsync(ct);
        }
        else
        {
            _logger.LogWarning($"products.json not found at {productsPath}");
        }

        var products = await db.Products.ToListAsync(ct);

        // Static realistic images are already directly inserted via baseProducts.

        // --- 5. Discounts ---
        if (!await db.Discounts.AnyAsync(ct) && products.Count >= 20)
        {
            var now = DateTime.UtcNow;
            var discounts = new[]
            {
                new Discount { ProductId = products[1].Id, Percentage = 15, StartDate = now.AddDays(-5), EndDate = now.AddDays(25) },
                new Discount { ProductId = products[4].Id, Percentage = 20, StartDate = now.AddDays(-10), EndDate = now.AddDays(20) },
                new Discount { ProductId = products[6].Id, Percentage = 10, StartDate = now.AddDays(-3), EndDate = now.AddDays(27) },
                new Discount { ProductId = products[9].Id, Percentage = 25, StartDate = now.AddDays(-7), EndDate = now.AddDays(23) },
                new Discount { ProductId = products[12].Id, Percentage = 12, StartDate = now.AddDays(-1), EndDate = now.AddDays(29) },
                new Discount { ProductId = products[15].Id, Percentage = 8, StartDate = now.AddDays(-2), EndDate = now.AddDays(28) },
            };
            db.Discounts.AddRange(discounts);
            await db.SaveChangesAsync(ct);
        }

        // --- 6. Get admin user for orders ---
        var adminUser = await userManager.FindByNameAsync("admin");
        if (adminUser == null)
        {
            _logger.LogWarning("Admin user not found, skipping order seeding.");
            return;
        }

        // --- 7. Seed Orders (last 30 days) ensuring data per warehouse ---
        if (products.Count > 0)
        {
            var orders = new List<Order>();
            foreach (var wh in dbWarehouses)
            {
                var whProducts = products.Where(p => p.WarehouseId == wh.Id).ToList();
                if (whProducts.Count == 0) continue;

                var existingOrdersCount = await db.OrderItems
                    .Where(oi => oi.Product != null && oi.Product.WarehouseId == wh.Id)
                    .Select(oi => oi.OrderId)
                    .Distinct()
                    .CountAsync(ct);

                int ordersToCreate = 12 - existingOrdersCount;
                if (ordersToCreate <= 0) continue;

                for (int i = 0; i < ordersToCreate; i++)
                {
                    var daysAgo = rnd.Next(0, 30);
                    var orderDate = DateTime.UtcNow.AddDays(-daysAgo).AddHours(rnd.Next(8, 22)).AddMinutes(rnd.Next(0, 60));

                    var order = new Order
                    {
                        UserId = adminUser.Id,
                        OrderDate = orderDate,
                        Status = OrderStatus.Created,
                        TotalAmount = 0
                    };

                    int itemCount = rnd.Next(1, 4);
                    var usedProducts = new HashSet<int>();
                    for (int j = 0; j < itemCount; j++)
                    {
                        int pIdx;
                        do { pIdx = rnd.Next(0, whProducts.Count); } while (usedProducts.Contains(pIdx));
                        usedProducts.Add(pIdx);

                        var product = whProducts[pIdx];
                        int qty = rnd.Next(1, 5);
                        if (qty > product.StockQuantity) qty = Math.Max(1, product.StockQuantity / 2);

                        int previousStock = product.StockQuantity;
                        product.StockQuantity -= qty;

                        var orderItem = new OrderItem
                        {
                            ProductId = product.Id,
                            Quantity = qty,
                            Price = product.Price
                        };
                        order.Items.Add(orderItem);
                        order.TotalAmount += product.Price * qty;

                        db.StockHistories.Add(new StockHistory
                        {
                            ProductId = product.Id,
                            Change = -qty,
                            Reason = "Order",
                            PreviousStock = previousStock,
                            NewStock = product.StockQuantity,
                            CreatedAt = orderDate
                        });
                    }
                    orders.Add(order);
                }
            }
            if (orders.Any())
            {
                db.Orders.AddRange(orders);
                await db.SaveChangesAsync(ct);
                _logger.LogInformation($"Created {orders.Count} warehouse-specific orders.");
            }
        }

        _logger.LogInformation("Seeded warehouses, products, missing discounts, and orders. Total warehouses: {W}, Total Products: {P}",
            dbWarehouses.Count, products.Count);
    }

    private async Task SeedUserAccount(UserManager<AppUser> userManager, IServiceScope scope)
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleManager.RoleExistsAsync(Roles.User))
            await roleManager.CreateAsync(new IdentityRole(Roles.User));

        var user = await userManager.FindByNameAsync("user");
        if (user == null)
        {
            user = new AppUser
            {
                UserName = "user",
                Email = "user@example.com",
                FullName = "Обычный пользователь"
            };
            var result = await userManager.CreateAsync(user, "User_123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, Roles.User);
                _logger.LogInformation("Seed user 'user' created with role User.");
            }
        }
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}
