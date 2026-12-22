using System.Net;
using NUnit.Framework;

namespace DriverMatching.Tests;

public class ParallelLimitTests
{
    private const int ExtraRequestCount = 5;

    [Test]
    [Description("T2-36 Лимит 2 – обрабатывается один запрос – новый обработан")]
    public async Task HandlesRequestWithinLimit()
    {
        using var service = await BusyService.StartAsync(heldRequestCount: 1);

        var code = await service.SendDriverAsync();

        Assert.That(code, Is.EqualTo(HttpStatusCode.OK));
        await AssertAllPlacesReleasedAsync(service);
    }

    [Test]
    [Description("T2-37 Лимит 2 – обрабатываются два запроса – новый получает 503")]
    public async Task RejectsRequestOverLimit()
    {
        using var service = await BusyService.StartAsync(heldRequestCount: 2);

        var code = await service.SendDriverAsync();

        Assert.That(code, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
        await AssertAllPlacesReleasedAsync(service);
    }

    [Test]
    [Description("T2-38 Лимит 2 – пять лишних запросов одновременно – 503 на все пять")]
    public async Task RejectsEveryExtraRequest()
    {
        using var service = await BusyService.StartAsync(heldRequestCount: 2);

        var codes = await Task.WhenAll(Enumerable.Range(0, ExtraRequestCount).Select(_ => service.SendDriverAsync()));

        Assert.That(codes, Is.EqualTo(Enumerable.Repeat(HttpStatusCode.ServiceUnavailable, ExtraRequestCount)));
        await AssertAllPlacesReleasedAsync(service);
    }

    [Test]
    [Description("T2-39 Лимит 2 – один из двух запросов завершён – новый обработан")]
    public async Task HandlesRequestAfterRelease()
    {
        using var service = await BusyService.StartAsync(heldRequestCount: 2);
        await service.CompleteOneAsync();

        var code = await service.SendDriverAsync();

        Assert.That(code, Is.EqualTo(HttpStatusCode.OK));
        await AssertAllPlacesReleasedAsync(service);
    }

    [Test]
    [Description("T2-40 Лимит 2 – один из двух запросов завершён с исключением – новый обработан")]
    public async Task HandlesRequestAfterException()
    {
        using var service = await BusyService.StartAsync(heldRequestCount: 2);
        var failedCode = await service.FailOneAsync(new InvalidOperationException("Сбой обработки"));

        var code = await service.SendDriverAsync();

        Assert.That(failedCode, Is.EqualTo(HttpStatusCode.InternalServerError));
        Assert.That(code, Is.EqualTo(HttpStatusCode.OK));
        await AssertAllPlacesReleasedAsync(service);
    }

    [Test]
    [Description("T2-50 Лимит 2 – обрабатываются два запроса – Swagger UI получает 503")]
    public async Task CountsSwaggerRequests()
    {
        using var service = await BusyService.StartAsync(heldRequestCount: 2);

        var code = await service.OpenSwaggerAsync();

        Assert.That(code, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
        await AssertAllPlacesReleasedAsync(service);
    }

    private static async Task AssertAllPlacesReleasedAsync(BusyService service)
    {
        await service.CompleteAllAsync();

        Assert.That(service.CurrentRequestCount, Is.Zero);
    }
}
