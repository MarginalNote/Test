using System.Text.Json;

namespace DriverMatching.Api.Services;

/// <summary>Берёт число у внешнего API, а при любом его сбое создаёт число средствами .NET.</summary>
public sealed class RandomNumberApiClient : IRandomNumberSource
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RandomNumberApiClient> _logger;

    public RandomNumberApiClient(HttpClient httpClient, ILogger<RandomNumberApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<int> GetNumberAsync(int max, CancellationToken cancellationToken)
    {
        var number = await RequestNumberAsync(max, cancellationToken);

        if (number >= 1 && number <= max)
        {
            return number.Value;
        }

        _logger.RandomNumberCreatedLocally(max);
        return Random.Shared.Next(1, max + 1);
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
            _logger.RandomNumberApiFailed(exception);
            return null;
        }
    }

    private static bool IsApiFailure(Exception exception, CancellationToken cancellationToken)
    {
        var isTimeout = exception is OperationCanceledException && !cancellationToken.IsCancellationRequested;

        return isTimeout || exception is HttpRequestException or JsonException;
    }
}
