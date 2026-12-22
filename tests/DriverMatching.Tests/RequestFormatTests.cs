using System.Net;
using System.Text;
using DriverMatching.Core;
using NUnit.Framework;
using static DriverMatching.Tests.TestDrivers;

namespace DriverMatching.Tests;

public class RequestFormatTests
{
    private static readonly Driver[] Drivers = { DriverAt(1, 1, 1) };

    [TestCase("", TestName = "T2-42 Формат запроса водителя – пустое тело – отказ")]
    [TestCase("{ \"id\": 1, \"y\": 2 }", TestName = "T2-43 Формат запроса водителя – нет поля x – отказ")]
    [TestCase("{ \"id\": 1, \"x\": \"abc\", \"y\": 2 }", TestName = "T2-44 Формат запроса водителя – x не число – отказ")]
    [TestCase("{ \"id\": 1, \"x\": 3000000000, \"y\": 2 }", TestName = "T2-45 Формат запроса водителя – x больше int – отказ")]
    public Task RejectsDriverRequest(string body)
    {
        return AssertRejectedAsync("/drivers/location", body);
    }

    [TestCase("", TestName = "T2-42 Формат запроса заказа – пустое тело – отказ")]
    [TestCase("{ \"id\": 1, \"y\": 2 }", TestName = "T2-43 Формат запроса заказа – нет поля x – отказ")]
    [TestCase("{ \"id\": 1, \"x\": \"abc\", \"y\": 2 }", TestName = "T2-44 Формат запроса заказа – x не число – отказ")]
    [TestCase("{ \"id\": 1, \"x\": 3000000000, \"y\": 2 }", TestName = "T2-45 Формат запроса заказа – x больше int – отказ")]
    public Task RejectsOrderRequest(string body)
    {
        return AssertRejectedAsync("/orders/assign", body);
    }

    private static async Task AssertRejectedAsync(string path, string body)
    {
        using var factory = new ApiFactory().WithDrivers(Drivers);
        using var content = new StringContent(body, Encoding.UTF8, "application/json");

        using var response = await factory.CreateClient().PostAsync(new Uri(path, UriKind.Relative), content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        Assert.That(factory.GetDrivers(), Is.EqualTo(Drivers));
    }
}
