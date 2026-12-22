using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DriverMatching.Tests;

internal static class ApiResponse
{
    /// <summary>Возвращает код и текст: из поля message при успехе, из поля detail при ошибке.</summary>
    public static async Task<(int Code, string? Text)> ReadAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var field = response.StatusCode == HttpStatusCode.OK ? "message" : "detail";

        return ((int)response.StatusCode, body.GetProperty(field).GetString());
    }
}
