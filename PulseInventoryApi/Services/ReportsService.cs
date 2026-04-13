using System.Data;
using Dapper;
using Npgsql;
using PulseInventoryApi.DTOs.Reports;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services;

public class ReportsService : IReportsService
{
    private readonly string _connectionString;
    private readonly ILogger<ReportsService> _logger;

    public ReportsService(IConfiguration configuration, ILogger<ReportsService> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        _logger = logger;
    }

    public async Task<List<LowStockProductDto>> GetLowStockProductsDapperAsync(int threshold)
    {
        await using var connection = new NpgsqlConnection(_connectionString);

        const string sql = """
                           SELECT "Id" AS "Id",
                                  "Name" AS "Name",
                                  "StockQuantity" AS "StockQuantity"
                           FROM "Products"
                           WHERE "StockQuantity" <= @Threshold
                           ORDER BY "StockQuantity" ASC, "Id" ASC
                           """;

        var rows = await connection.QueryAsync<LowStockProductDto>(sql, new { Threshold = threshold });
        var list = rows.ToList();

        _logger.LogInformation("Low stock report rows={Count} threshold={Threshold}", list.Count, threshold);
        return list;
    }

    public async Task<List<OrdersSummaryRowDto>> GetOrdersSummaryAdoNetAsync(DateTime fromUtc, DateTime toUtc, int? warehouseId = null)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        string sql = warehouseId.HasValue
            ? """
              SELECT date_trunc('day', o."OrderDate") AS day,
                     COUNT(DISTINCT o."Id") AS orders_count,
                     COALESCE(SUM(oi."Price" * oi."Quantity"), 0) AS total_amount
              FROM "Orders" o
              JOIN "OrderItems" oi ON o."Id" = oi."OrderId"
              JOIN "Products" p ON oi."ProductId" = p."Id"
              WHERE o."OrderDate" >= @fromUtc AND o."OrderDate" < @toUtc AND p."WarehouseId" = @warehouseId
              GROUP BY date_trunc('day', o."OrderDate")
              ORDER BY day ASC
              """
            : """
              SELECT date_trunc('day', "OrderDate") AS day,
                     COUNT(*) AS orders_count,
                     COALESCE(SUM("TotalAmount"), 0) AS total_amount
              FROM "Orders"
              WHERE "OrderDate" >= @fromUtc AND "OrderDate" < @toUtc
              GROUP BY date_trunc('day', "OrderDate")
              ORDER BY day ASC
              """;

        await using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("fromUtc", fromUtc);
        cmd.Parameters.AddWithValue("toUtc", toUtc);
        if (warehouseId.HasValue)
        {
            cmd.Parameters.AddWithValue("warehouseId", warehouseId.Value);
        }

        var result = new List<OrdersSummaryRowDto>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new OrdersSummaryRowDto
            {
                Day = reader.GetDateTime(0),
                OrdersCount = reader.GetInt32(1),
                TotalAmount = reader.GetDecimal(2)
            });
        }

        return result;
    }

    public Task<DataSet> GetOrdersSummaryDataSetAdoNetAsync(DateTime fromUtc, DateTime toUtc, int? warehouseId = null)
    {
        return Task.Run(() =>
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            string sql = warehouseId.HasValue
                ? """
                  SELECT date_trunc('day', o."OrderDate") AS day,
                         COUNT(DISTINCT o."Id") AS orders_count,
                         COALESCE(SUM(oi."Price" * oi."Quantity"), 0) AS total_amount
                  FROM "Orders" o
                  JOIN "OrderItems" oi ON o."Id" = oi."OrderId"
                  JOIN "Products" p ON oi."ProductId" = p."Id"
                  WHERE o."OrderDate" >= @fromUtc AND o."OrderDate" < @toUtc AND p."WarehouseId" = @warehouseId
                  GROUP BY date_trunc('day', o."OrderDate")
                  ORDER BY day ASC
                  """
                : """
                  SELECT date_trunc('day', "OrderDate") AS day,
                         COUNT(*) AS orders_count,
                         COALESCE(SUM("TotalAmount"), 0) AS total_amount
                  FROM "Orders"
                  WHERE "OrderDate" >= @fromUtc AND "OrderDate" < @toUtc
                  GROUP BY date_trunc('day', "OrderDate")
                  ORDER BY day ASC
                  """;

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("fromUtc", fromUtc);
            cmd.Parameters.AddWithValue("toUtc", toUtc);
            if (warehouseId.HasValue)
            {
                cmd.Parameters.AddWithValue("warehouseId", warehouseId.Value);
            }

            using var adapter = new NpgsqlDataAdapter(cmd);
            var dataSet = new DataSet();
            adapter.Fill(dataSet);
            return dataSet;
        });
    }

    public async Task<GeneralStatsDto> GetGeneralStatsAsync(int? warehouseId = null, int? days = null)
    {
        await using var connection = new NpgsqlConnection(_connectionString);

        var stats = new GeneralStatsDto();
        string dateFilter = days.HasValue ? $" AND \"OrderDate\" >= (NOW() - INTERVAL '{days.Value} days')" : "";
        string orderDateFilter = days.HasValue ? $" AND o.\"OrderDate\" >= (NOW() - INTERVAL '{days.Value} days')" : "";

        string ordersCountSql = warehouseId.HasValue 
            ? $"SELECT COUNT(DISTINCT o.\"Id\") FROM \"Orders\" o JOIN \"OrderItems\" oi ON o.\"Id\" = oi.\"OrderId\" JOIN \"Products\" p ON oi.\"ProductId\" = p.\"Id\" WHERE o.\"Status\" != 'Cancelled' AND p.\"WarehouseId\" = @WarehouseId {orderDateFilter}"
            : $"SELECT COUNT(*) FROM \"Orders\" WHERE \"Status\" != 'Cancelled' {dateFilter}";
        stats.TotalOrdersCount = await connection.ExecuteScalarAsync<int>(ordersCountSql, new { WarehouseId = warehouseId });

        string revenueSql = warehouseId.HasValue
            ? $"SELECT COALESCE(SUM(oi.\"Price\" * oi.\"Quantity\"), 0) FROM \"OrderItems\" oi JOIN \"Orders\" o ON oi.\"OrderId\" = o.\"Id\" JOIN \"Products\" p ON oi.\"ProductId\" = p.\"Id\" WHERE o.\"Status\" != 'Cancelled' AND p.\"WarehouseId\" = @WarehouseId {orderDateFilter}"
            : $"SELECT COALESCE(SUM(\"TotalAmount\"), 0) FROM \"Orders\" WHERE \"Status\" != 'Cancelled' {dateFilter}";
        stats.TotalRevenue = await connection.ExecuteScalarAsync<decimal>(revenueSql, new { WarehouseId = warehouseId });

        string soldSql = warehouseId.HasValue
            ? $"SELECT COALESCE(SUM(oi.\"Quantity\"), 0) FROM \"OrderItems\" oi JOIN \"Orders\" o ON oi.\"OrderId\" = o.\"Id\" JOIN \"Products\" p ON oi.\"ProductId\" = p.\"Id\" WHERE o.\"Status\" != 'Cancelled' AND p.\"WarehouseId\" = @WarehouseId {orderDateFilter}"
            : $"SELECT COALESCE(SUM(oi.\"Quantity\"), 0) FROM \"OrderItems\" oi JOIN \"Orders\" o ON oi.\"OrderId\" = o.\"Id\" WHERE o.\"Status\" != 'Cancelled' {orderDateFilter}";
        stats.TotalSoldProducts = await connection.ExecuteScalarAsync<int>(soldSql, new { WarehouseId = warehouseId });

        string topProductsSql = warehouseId.HasValue
            ? $@"
              SELECT 
                  p.""Id"" as ProductId,
                  p.""Name"" as ProductName,
                  COALESCE(SUM(oi.""Quantity""), 0) as TotalSold,
                  COALESCE(SUM(oi.""Price"" * oi.""Quantity""), 0) as RevenueGenerated
              FROM ""OrderItems"" oi
              JOIN ""Orders"" o ON oi.""OrderId"" = o.""Id""
              JOIN ""Products"" p ON oi.""ProductId"" = p.""Id""
              WHERE o.""Status"" != 'Cancelled' AND p.""WarehouseId"" = @WarehouseId {orderDateFilter}
              GROUP BY p.""Id"", p.""Name""
              ORDER BY TotalSold DESC
              LIMIT 5
              "
            : $@"
              SELECT 
                  p.""Id"" as ProductId,
                  p.""Name"" as ProductName,
                  COALESCE(SUM(oi.""Quantity""), 0) as TotalSold,
                  COALESCE(SUM(oi.""Price"" * oi.""Quantity""), 0) as RevenueGenerated
              FROM ""OrderItems"" oi
              JOIN ""Orders"" o ON oi.""OrderId"" = o.""Id""
              JOIN ""Products"" p ON oi.""ProductId"" = p.""Id""
              WHERE o.""Status"" != 'Cancelled' {orderDateFilter}
              GROUP BY p.""Id"", p.""Name""
              ORDER BY TotalSold DESC
              LIMIT 5
              ";

        var topProducts = await connection.QueryAsync<TopProductDto>(topProductsSql, new { WarehouseId = warehouseId });
        stats.TopProducts = topProducts.ToList();

        return stats;
    }

    public async Task<List<AIRecommendationDto>> GetAIRecommendationsAsync(int? warehouseId = null)
    {
        await using var connection = new NpgsqlConnection(_connectionString);

        string sql = warehouseId.HasValue 
            ? """
              WITH ProductSales AS (
                SELECT 
                  oi."ProductId",
                  COALESCE(SUM(oi."Quantity"), 0) as SoldLast30Days
                FROM "OrderItems" oi
                JOIN "Orders" o ON oi."OrderId" = o."Id"
                WHERE o."Status" != 'Cancelled' AND o."OrderDate" >= CURRENT_DATE - INTERVAL '30 days'
                GROUP BY oi."ProductId"
              )
              SELECT 
                p."Id" as ProductId,
                p."Name" as ProductName,
                p."StockQuantity" as CurrentStock,
                CAST(ps.SoldLast30Days AS DECIMAL) / 30.0 as AvgDailySales,
                CASE WHEN ps.SoldLast30Days > 0 THEN CAST(p."StockQuantity" / (CAST(ps.SoldLast30Days AS DECIMAL) / 30.0) AS INTEGER) ELSE 9999 END as DaysUntilDepletion,
                CAST(ROUND((CAST(ps.SoldLast30Days AS DECIMAL) / 30.0) * 30) AS INTEGER) as RecommendedRestockAmount
              FROM "Products" p
              JOIN ProductSales ps ON p."Id" = ps."ProductId"
              WHERE p."WarehouseId" = @WarehouseId 
                AND (CAST(ps.SoldLast30Days AS DECIMAL) / 30.0) > 0 
                AND (p."StockQuantity" / (CAST(ps.SoldLast30Days AS DECIMAL) / 30.0)) < 7
              ORDER BY DaysUntilDepletion ASC
              """
            : """
              WITH ProductSales AS (
                SELECT 
                  oi."ProductId",
                  COALESCE(SUM(oi."Quantity"), 0) as SoldLast30Days
                FROM "OrderItems" oi
                JOIN "Orders" o ON oi."OrderId" = o."Id"
                WHERE o."Status" != 'Cancelled' AND o."OrderDate" >= CURRENT_DATE - INTERVAL '30 days'
                GROUP BY oi."ProductId"
              )
              SELECT 
                p."Id" as ProductId,
                p."Name" as ProductName,
                p."StockQuantity" as CurrentStock,
                CAST(ps.SoldLast30Days AS DECIMAL) / 30.0 as AvgDailySales,
                CASE WHEN ps.SoldLast30Days > 0 THEN CAST(p."StockQuantity" / (CAST(ps.SoldLast30Days AS DECIMAL) / 30.0) AS INTEGER) ELSE 9999 END as DaysUntilDepletion,
                CAST(ROUND((CAST(ps.SoldLast30Days AS DECIMAL) / 30.0) * 30) AS INTEGER) as RecommendedRestockAmount
              FROM "Products" p
              JOIN ProductSales ps ON p."Id" = ps."ProductId"
              WHERE (CAST(ps.SoldLast30Days AS DECIMAL) / 30.0) > 0 
                AND (p."StockQuantity" / (CAST(ps.SoldLast30Days AS DECIMAL) / 30.0)) < 7
              ORDER BY DaysUntilDepletion ASC
              """;

        var rows = await connection.QueryAsync<AIRecommendationDto>(sql, new { WarehouseId = warehouseId });
        return rows.ToList();
    }
}
