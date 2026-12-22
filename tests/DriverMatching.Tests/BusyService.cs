using System.Net;
using DriverMatching.Api.Limiting;
using DriverMatching.Core;
using Microsoft.Extensions.DependencyInjection;
using static DriverMatching.Tests.TestDrivers;

namespace DriverMatching.Tests;

/// <summary>Сервис с лимитом 2, который удерживает запросы на подбор до команды теста.</summary>
internal sealed class BusyService : IDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    private readonly HeldRandomNumberApi _api = new();
    private readonly ApiFactory _factory;
    private readonly List<(Task<HttpResponseMessage> Request, TaskCompletionSource<HttpResponseMessage> Gate)> _held = new();

    private BusyService()
    {
        _factory = new ApiFactory()
            .WithSetting("Settings:ParallelLimit", "2")
            .WithSetting("RandomNumberApi:TimeoutSeconds", "60")
            .WithRandomNumberApi(_api)
            .WithDrivers(new[] { DriverAt(1, 1, 1) });
    }

    public int CurrentRequestCount => _factory.Services.GetRequiredService<ParallelRequestCounter>().Current;

    public static async Task<BusyService> StartAsync(int heldRequestCount)
    {
        var service = new BusyService();
        for (var i = 0; i < heldRequestCount; i++)
        {
            var request = service._factory.SendOrderAsync(new Location(2, 2));
            service._held.Add((request, await service._api.WaitForRequestAsync(Timeout)));
        }

        return service;
    }

    public async Task<HttpStatusCode> SendDriverAsync()
    {
        using var response = await _factory.SendDriverAsync(DriverAt(2, 3, 2)).WaitAsync(Timeout);
        return response.StatusCode;
    }

    public async Task<HttpStatusCode> OpenSwaggerAsync()
    {
        var address = new Uri("/swagger/index.html", UriKind.Relative);
        using var response = await _factory.CreateClient().GetAsync(address).WaitAsync(Timeout);
        return response.StatusCode;
    }

    public Task<HttpStatusCode> CompleteOneAsync()
    {
        var answer = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[1]") };
        return OpenGateAsync(gate => gate.SetResult(answer));
    }

    public Task<HttpStatusCode> FailOneAsync(Exception exception)
    {
        return OpenGateAsync(gate => gate.SetException(exception));
    }

    public async Task CompleteAllAsync()
    {
        while (_held.Count > 0)
        {
            await CompleteOneAsync();
        }
    }

    public void Dispose()
    {
        _factory.Dispose();
        _api.Dispose();
    }

    private async Task<HttpStatusCode> OpenGateAsync(Action<TaskCompletionSource<HttpResponseMessage>> open)
    {
        var (request, gate) = _held[0];
        _held.RemoveAt(0);
        open(gate);

        using var response = await request.WaitAsync(Timeout);
        return response.StatusCode;
    }
}
