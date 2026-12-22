using System.Net;
using System.Text.Json;
using DriverMatching.Core;
using NUnit.Framework;
using static DriverMatching.Tests.TestDrivers;

namespace DriverMatching.Tests;

public class RandomNumberTests
{
    private static readonly Location Order = new(0, 0);

    [TestCaseSource(nameof(ApiAnswers))]
    [TestCaseSource(nameof(ApiFailures))]
    public async Task SelectsDriverByNumber(Func<StubRandomNumberApi> createApi, int driverCount, int expectedNumber)
    {
        using var handler = createApi();
        using var factory = new ApiFactory().WithRandomNumberApi(handler).WithDrivers(DriversInRow(driverCount));

        using var response = await factory.SendOrderAsync(Order);

        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(body.GetProperty("driverId").GetInt32(), Is.EqualTo(expectedNumber));
        Assert.That(handler.RequestedAddress, Is.Not.Null);
    }

    [Test]
    [Description("T2-51 Случайный номер – водителей на карте шесть – верхняя граница запроса 5")]
    public async Task RequestsNumberWithinFoundDrivers()
    {
        using var handler = StubRandomNumberApi.Returns("[1]");
        var drivers = DriversInRow(5).Append(DriverAt(6, 4, 3));
        using var factory = new ApiFactory().WithRandomNumberApi(handler).WithDrivers(drivers);

        using var response = await factory.SendOrderAsync(Order);

        Assert.That(handler.RequestedAddress?.PathAndQuery, Is.EqualTo("/api/v1.0/random?min=1&max=5&count=1"));
    }

    private static IEnumerable<TestCaseData> ApiAnswers()
    {
        yield return Example("T2-27 Случайный номер – ответ [1] – первый водитель", () => StubRandomNumberApi.Returns("[1]"), 2, 1);
        yield return Example("T2-28 Случайный номер – ответ [2] – второй водитель", () => StubRandomNumberApi.Returns("[2]"), 2, 2);
    }

    private static IEnumerable<TestCaseData> ApiFailures()
    {
        yield return Failure("T2-29 Сбой API – код 503", () => StubRandomNumberApi.Returns("[1]", HttpStatusCode.ServiceUnavailable));
        yield return Failure("T2-30 Сбой API – превышено время ожидания", () => StubRandomNumberApi.Throws(new TaskCanceledException()));
        yield return Failure("T2-31 Сбой API – сетевая ошибка", () => StubRandomNumberApi.Throws(new HttpRequestException()));
        yield return Failure("T2-32 Сбой API – ответ не число", () => StubRandomNumberApi.Returns("<html>"));
        yield return Failure("T2-33 Сбой API – пустой список", () => StubRandomNumberApi.Returns("[]"));
        yield return Failure("T2-34 Сбой API – число меньше диапазона", () => StubRandomNumberApi.Returns("[0]"));
        yield return Failure("T2-35 Сбой API – число больше диапазона", () => StubRandomNumberApi.Returns("[2]"));
    }

    private static TestCaseData Failure(string name, Func<StubRandomNumberApi> create)
    {
        return Example($"{name} – номер создаёт сервис", create, 1, 1);
    }

    private static TestCaseData Example(string name, Func<StubRandomNumberApi> create, int driverCount, int expectedNumber)
    {
        return new TestCaseData(create, driverCount, expectedNumber).SetName(name);
    }

    /// <summary>Id водителя совпадает с его номером в списке ближайших к заказу.</summary>
    private static IEnumerable<Driver> DriversInRow(int count)
    {
        return Enumerable.Range(1, count).Select(id => DriverAt(id, id - 1, 0));
    }
}
