using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PulseInventoryApi.Controllers;
using PulseInventoryApi.Data;
using PulseInventoryApi.Infrastructure.Errors;
using PulseInventoryApi.Infrastructure.Identity;
using PulseInventoryApi.Options;

namespace PulseInventoryApi.Services;

public class AIService
{
    private readonly AppDbContext _db;
    private readonly OpenAIOptions _openAIOptions;
    private readonly ILogger<AIService> _logger;
    private readonly HttpClient _httpClient;

    public AIService(
        AppDbContext db,
        IOptions<OpenAIOptions> openAIOptions,
        HttpClient httpClient,
        ILogger<AIService> logger)
    {
        _db = db;
        _openAIOptions = openAIOptions.Value;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<string> ProcessQuestionAsync(string message, List<ChatMessageDto> history, string userRole, string userId)
    {
        message = TextNormalizationHelper.Normalize(message ?? string.Empty);

        var products = await _db.Products.Include(p => p.Warehouse).AsNoTracking().ToListAsync();
        var totalStock = products.Sum(p => p.StockQuantity);
        var lowStock = products.Where(p => p.StockQuantity <= 10)
            .Select(p => $"{p.Name} (остаток: {p.StockQuantity} шт.)")
            .ToList();

        var ordersQuery = _db.Orders.AsNoTracking();
        if (userRole == Roles.User)
            ordersQuery = ordersQuery.Where(o => o.UserId == userId);

        var totalOrders = await ordersQuery.CountAsync();
        var activeOrders = await ordersQuery.Where(o => o.Status == Models.OrderStatus.Created).CountAsync();
        var revenue = await ordersQuery.Where(o => o.Status != Models.OrderStatus.Cancelled).SumAsync(o => o.TotalAmount);

        var topProducts = products.OrderByDescending(p => p.StockQuantity).Take(5)
            .Select(p => $"{p.Name}: {p.StockQuantity} шт. (${p.Price:F2})")
            .ToList();

        var warehouses = await _db.Warehouses.AsNoTracking().ToListAsync();
        var warehouseInfo = warehouses.Select(w => $"{w.Name} — {w.Location}").ToList();

        var systemPrompt = BuildSystemPrompt(
            userRole,
            products.Count,
            totalStock,
            lowStock,
            topProducts,
            warehouseInfo,
            activeOrders,
            totalOrders,
            revenue);

        return await RequestOpenAIAsync(systemPrompt, history, message);
    }

    private string BuildSystemPrompt(
        string userRole,
        int productCount,
        int totalStock,
        List<string> lowStock,
        List<string> topProducts,
        List<string> warehouses,
        int activeOrders,
        int totalOrders,
        decimal revenue)
    {
        var stockStatus = lowStock.Any()
            ? $"⚠️ Дефицит: {string.Join("; ", lowStock)}"
            : "✅ Все позиции в норме";

        var revenueInfo = userRole != Roles.User
            ? $"\n- Общая выручка: ${revenue:F2}\n- Всего заказов: {totalOrders} (активных: {activeOrders})"
            : $"\n- Ваши активные заказы: {activeOrders}";

        return $@"Ты — Pulse AI, умный, проактивный и очень дружелюбный ассистент склада.
Твоя цель: общаться с пользователем живо, как ChatGPT, помогать по инвентарю и активно поддерживать диалог.
Длина ответов: коротко, до 3-5 предложений. Больше конкретики.

ПРАВИЛА:
1. Будь живым и приветливым. Если пишут разговорно 'привет', 'здарова' или 'салам' — отвечай дружелюбно.
2. Строй догадки. Пользователь может писать с ошибками, странными сокращениями или транслитом — постарайся понять намерение по смыслу.
3. Анализируй контекст и давай советы. Если видишь дефицит запасов, проактивно рекомендуй заказать товар.
4. Сохраняй контекст: помни, о чем ты говорил ранее из переданной истории.

ДАННЫЕ В РЕАЛЬНОМ ВРЕМЕНИ:
- Товаров в ассортименте: {productCount} (общий запас {totalStock} шт.)
- Статус запасов: {stockStatus}
- Топ товары (до 5): {(topProducts.Any() ? string.Join("; ", topProducts) : "нет")}
- Склады: {(warehouses.Any() ? string.Join("; ", warehouses) : "нет")}
{revenueInfo}

Пользователь (Роль: {userRole}). {(userRole == Roles.User ? "ВАЖНО: Показывай только его заказы. Не выдавай общую выручку." : string.Empty)}";
    }

    private async Task<string> RequestOpenAIAsync(string systemPrompt, List<ChatMessageDto> history, string message)
    {
        if (string.IsNullOrWhiteSpace(_openAIOptions.ApiKey))
        {
            _logger.LogError("OpenAI API key is not configured. Expected configuration keys: OpenAI:ApiKey or OpenAI__ApiKey.");
            throw new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                "OpenAI API key не настроен в backend. Укажите OpenAI:ApiKey в appsettings, user-secrets или переменной окружения OpenAI__ApiKey.",
                "OpenAI configuration error");
        }

        if (!Uri.TryCreate(_openAIOptions.Endpoint, UriKind.Absolute, out var endpointUri))
        {
            _logger.LogError("Invalid OpenAI endpoint configured: {Endpoint}", _openAIOptions.Endpoint);
            throw new ApiException(
                StatusCodes.Status500InternalServerError,
                "В конфигурации backend указан некорректный OpenAI endpoint.",
                "OpenAI configuration error");
        }

        var payload = new
        {
            model = _openAIOptions.Model,
            messages = BuildMessages(systemPrompt, history, message),
            temperature = _openAIOptions.Temperature,
            max_tokens = _openAIOptions.MaxTokens
        };

        var requestJson = JsonSerializer.Serialize(payload);

        using var request = new HttpRequestMessage(HttpMethod.Post, endpointUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _openAIOptions.ApiKey);
        request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

        _logger.LogInformation(
            "Sending OpenAI chat request. Endpoint: {Endpoint}. Model: {Model}. HistoryCount: {HistoryCount}. MessageLength: {MessageLength}.",
            endpointUri,
            _openAIOptions.Model,
            history.Count,
            message.Length);

        try
        {
            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            var responseBody = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("OpenAI responded with status {StatusCode}.", (int)response.StatusCode);

            if (!response.IsSuccessStatusCode)
            {
                var openAIError = ExtractOpenAIErrorMessage(responseBody);
                _logger.LogWarning(
                    "OpenAI request failed with status {StatusCode}. Body: {ResponseBody}",
                    (int)response.StatusCode,
                    TrimForLogs(responseBody));

                throw CreateOpenAIException(response.StatusCode, openAIError);
            }

            var answer = ExtractAssistantMessage(responseBody);
            if (string.IsNullOrWhiteSpace(answer))
            {
                _logger.LogError("OpenAI returned an empty answer. Body: {ResponseBody}", TrimForLogs(responseBody));
                throw new ApiException(
                    StatusCodes.Status502BadGateway,
                    "OpenAI вернул пустой ответ. Проверьте модель и формат ответа API.",
                    "OpenAI empty response");
            }

            return answer.Trim();
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "OpenAI request timed out after {TimeoutSeconds} seconds.", _openAIOptions.TimeoutSeconds);
            throw new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                $"OpenAI не ответил за {_openAIOptions.TimeoutSeconds} сек. Проверьте соединение или уменьшите нагрузку.",
                "OpenAI timeout");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error while calling OpenAI endpoint {Endpoint}.", endpointUri);
            throw new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                "Не удалось подключиться к OpenAI API. Проверьте доступ к api.openai.com, DNS и сетевые ограничения.",
                "OpenAI network error");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse OpenAI response.");
            throw new ApiException(
                StatusCodes.Status502BadGateway,
                "Backend получил некорректный JSON-ответ от OpenAI и не смог его разобрать.",
                "OpenAI parse error");
        }
    }

    private List<object> BuildMessages(string systemPrompt, List<ChatMessageDto> history, string message)
    {
        var payloadMessages = new List<object>
        {
            new { role = "system", content = systemPrompt }
        };

        foreach (var msg in history.TakeLast(6))
        {
            var role = (msg.Role ?? string.Empty).Trim().ToLowerInvariant();
            if (role is "user" or "assistant")
            {
                payloadMessages.Add(new
                {
                    role,
                    content = msg.Content ?? string.Empty
                });
            }
        }

        payloadMessages.Add(new { role = "user", content = message ?? string.Empty });
        return payloadMessages;
    }

    private static string ExtractAssistantMessage(string responseBody)
    {
        using var doc = JsonDocument.Parse(responseBody);
        var root = doc.RootElement;

        if (!root.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
            return string.Empty;

        var messageElement = choices[0].GetProperty("message");
        if (!messageElement.TryGetProperty("content", out var contentElement))
            return string.Empty;

        if (contentElement.ValueKind == JsonValueKind.String)
            return contentElement.GetString() ?? string.Empty;

        if (contentElement.ValueKind != JsonValueKind.Array)
            return string.Empty;

        var textParts = contentElement.EnumerateArray()
            .Where(item => item.TryGetProperty("type", out var typeElement) && typeElement.GetString() == "text")
            .Select(item => item.TryGetProperty("text", out var textElement) ? textElement.GetString() : null)
            .Where(text => !string.IsNullOrWhiteSpace(text));

        return string.Join(Environment.NewLine, textParts!);
    }

    private static string ExtractOpenAIErrorMessage(string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
            return "Пустой ответ от OpenAI.";

        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            if (doc.RootElement.TryGetProperty("error", out var errorElement) &&
                errorElement.TryGetProperty("message", out var messageElement))
            {
                return messageElement.GetString() ?? "OpenAI вернул ошибку без текста.";
            }
        }
        catch (JsonException)
        {
        }

        return responseBody;
    }

    private static ApiException CreateOpenAIException(HttpStatusCode statusCode, string errorMessage)
    {
        return statusCode switch
        {
            HttpStatusCode.Unauthorized => new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                $"OpenAI отклонил запрос с кодом 401: неверный API ключ или ключ больше не активен. Детали: {errorMessage}",
                "Invalid OpenAI API key"),
            HttpStatusCode.TooManyRequests => new ApiException(
                StatusCodes.Status429TooManyRequests,
                $"OpenAI вернул 429: превышен лимит запросов или закончилась квота. Детали: {errorMessage}",
                "OpenAI quota exceeded"),
            HttpStatusCode.InternalServerError or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout => new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                $"OpenAI временно недоступен и вернул {(int)statusCode}. Детали: {errorMessage}",
                "OpenAI server error"),
            _ => new ApiException(
                StatusCodes.Status502BadGateway,
                $"OpenAI вернул ошибку {(int)statusCode}. Детали: {errorMessage}",
                "OpenAI request failed")
        };
    }

    private static string TrimForLogs(string value)
    {
        const int maxLength = 1500;
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
