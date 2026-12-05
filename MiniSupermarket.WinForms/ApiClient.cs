using System.Text.Json;
using System.Net.Http.Headers;

namespace MiniSupermarket.WinForms;

internal static class ApiClient
{
    // Cùng địa chỉ với applicationUrl trong launchSettings.json của API.
    internal static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("http://localhost:5000/api/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    internal static void SetToken()
    {
        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", SessionManager.JwtToken);
    }

    internal static async Task CheckAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        string message = $"Thao tác thất bại (HTTP {(int)response.StatusCode}).";
        try
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (json.RootElement.TryGetProperty("message", out var detail))
                message = detail.GetString() ?? message;
            else if (json.RootElement.TryGetProperty("title", out var title))
                message = title.GetString() ?? message;
        }
        catch (JsonException) { }
        throw new HttpRequestException(message);
    }
}