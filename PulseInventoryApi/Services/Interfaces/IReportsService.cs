using System.Data;
using PulseInventoryApi.DTOs.Reports;

namespace PulseInventoryApi.Services.Interfaces;

public interface IReportsService
{
    Task<List<LowStockProductDto>> GetLowStockProductsDapperAsync(int threshold);
    Task<List<OrdersSummaryRowDto>> GetOrdersSummaryAdoNetAsync(DateTime fromUtc, DateTime toUtc, int? warehouseId = null);
    Task<DataSet> GetOrdersSummaryDataSetAdoNetAsync(DateTime fromUtc, DateTime toUtc, int? warehouseId = null);
    Task<GeneralStatsDto> GetGeneralStatsAsync(int? warehouseId = null, int? days = null);
    Task<List<AIRecommendationDto>> GetAIRecommendationsAsync(int? warehouseId = null);
}
