using System.Text.Json;

namespace DriverMatching.Api.Services;

/// <summary>Берёт число у внешнего API, а при любом его сбое создаёт число средствами .NET.</summary>
public sealed class RandomNumberApiClient : IRandomNumberSource
{
    private readonly HttpClient _httpClient;

    public RandomNumberApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<int> GetNumberAsync(int max, CancellationToken cancellationToken)
    {
        var number = await RequestNumberAsync(max, cancellationToken);

        return number >= 1 && number <= max
            ? number.Value
            : Random.Shared.Next(1, max + 1);
    }

    private async Task<int?> RequestNumberAsync(int max, CancellationToken cancellationToken)
    {
        try
        {
            var address = new Uri($"/api/v1.0/random?min=1&max={max}&count=1", UriKind.Relative);
            var body = await _httpClient.GetByteArrayAsync(address, cancellationToken);
            var numbers = JsonSerializer.Deserialize<int[]>(body);

            return numbers is { Length: 1 } ? numbers[0] : null;
        }
        catch (Exception exception) when (IsApiFailure(exception, cancellationToken))
        {
            return null;
        }
    }

    private static bool IsApiFailure(Exception exception, CancellationToken cancellationToken)
    {
        var isTimeout = exception is OperationCanceledException && !cancellationToken.IsCancellationRequested;

        return isTimeout || exception is HttpRequestException or JsonException;
    }
}
