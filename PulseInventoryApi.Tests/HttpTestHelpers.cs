using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PulseInventoryApi.Tests;

public static class HttpTestHelpers
{
    public static async Task<string> LoginAndGetTokenAsync(HttpClient client, string userName, string password)
    {
        var resp = await client.PostAsJsonAsync("/api/auth/login", new { userName, password });
        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Login failed: {(int)resp.StatusCode} {resp.StatusCode}. Body: {body}");
        }

        var payload = await resp.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();
        if (payload?.Data?.Token is null || payload.Data.Token.Length == 0)
            throw new InvalidOperationException("Token is missing in response");

        return payload.Data.Token;
    }

    public static void SetBearer(this HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private sealed class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
    }

    private sealed class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
    }
}
