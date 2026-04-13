using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PulseInventoryApi.DTOs.Reports;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Infrastructure.Responses;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Admin + "," + Roles.Accountant)]
public class ReportsController : ControllerBase
{
    private readonly IReportsService _reportsService;

    public ReportsController(IReportsService reportsService)
    {
        _reportsService = reportsService;
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock([FromQuery] int threshold = 5)
    {
        var result = await _reportsService.GetLowStockProductsDapperAsync(threshold);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("orders-summary")]
    public async Task<IActionResult> OrdersSummary([FromQuery] DateTime fromUtc, [FromQuery] DateTime toUtc, [FromQuery] int? warehouseId)
    {
        var result = await _reportsService.GetOrdersSummaryAdoNetAsync(fromUtc, toUtc, warehouseId);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("orders-summary-dataset")]
    public async Task<IActionResult> OrdersSummaryDataSet([FromQuery] DateTime fromUtc, [FromQuery] DateTime toUtc, [FromQuery] int? warehouseId)
    {
        var dataSet = await _reportsService.GetOrdersSummaryDataSetAdoNetAsync(fromUtc, toUtc, warehouseId);
        return Ok(ApiResponse.Ok(DataSetToSerializable(dataSet)));
    }

    private static object DataSetToSerializable(DataSet ds)
    {
        var tables = new List<object>();
        foreach (DataTable table in ds.Tables)
        {
            var rows = new List<Dictionary<string, object?>>();
            foreach (DataRow row in table.Rows)
            {
                var dict = new Dictionary<string, object?>();
                foreach (DataColumn col in table.Columns)
                    dict[col.ColumnName] = row[col];

                rows.Add(dict);
            }

            tables.Add(new { table.TableName, Rows = rows });
        }

        return new { Tables = tables };
    }

    [HttpGet("general-stats")]
    public async Task<IActionResult> GetGeneralStats([FromQuery] int? warehouseId, [FromQuery] int? days)
    {
        var result = await _reportsService.GetGeneralStatsAsync(warehouseId, days);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("ai-recommendations")]
    public async Task<IActionResult> GetAIRecommendations([FromQuery] int? warehouseId)
    {
        var result = await _reportsService.GetAIRecommendationsAsync(warehouseId);
        return Ok(ApiResponse.Ok(result));
    }
}
