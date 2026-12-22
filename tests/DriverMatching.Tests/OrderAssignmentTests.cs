using System.Net;
using System.Net.Http.Json;
using DriverMatching.Core;
using NUnit.Framework;
using static DriverMatching.Tests.TestDrivers;

namespace DriverMatching.Tests;

public class OrderAssignmentTests
{
    private const string Invalid = "Координаты некорректны";

    private static readonly Driver[] NoDrivers = Array.Empty<Driver>();
    private static readonly Driver[] OneDriver = { DriverAt(1, 1, 1) };
    private static readonly Driver[] TwoDrivers = { DriverAt(1, 1, 1), DriverAt(2, 3, 2) };
    private static readonly Driver[] SixDrivers =
    {
        DriverAt(1, 0, 0),
        DriverAt(2, 1, 0),
        DriverAt(3, 1, 1),
        DriverAt(4, 2, 1),
        DriverAt(5, 3, 1),
        DriverAt(6, 4, 3),
    };

    [TestCaseSource(nameof(Refusals))]
    public async Task RefusesOrder(Driver[] drivers, Location order, (int Code, string Text) expected)
    {
        using var factory = new ApiFactory().WithDrivers(drivers);

        using var response = await factory.SendOrderAsync(order);

        Assert.That(await ApiResponse.ReadAsync(response), Is.EqualTo(expected));
        Assert.That(factory.GetDrivers(), Is.EqualTo(drivers));
    }

    [TestCaseSource(nameof(Assignments))]
    public async Task AssignsDriver(Driver[] drivers, Location order, int number, Driver expected, Location[] route)
    {
        using var api = StubRandomNumberApi.Returns($"[{number}]");
        using var factory = new ApiFactory().WithRandomNumberApi(api).WithDrivers(drivers);

        using var response = await factory.SendOrderAsync(order);

        var body = await response.Content.ReadFromJsonAsync<AssignmentBody>();
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That((body!.DriverId, body.Location), Is.EqualTo((expected.Id, expected.Location)));
        Assert.That(body.RouteLength, Is.EqualTo(route.Length - 1));
        Assert.That(body.Route, Is.EqualTo(route));
        Assert.That(factory.GetDrivers(), Is.EqualTo(drivers));
    }

    private static IEnumerable<TestCaseData> Refusals()
    {
        yield return Refusal("T2-16 Подбор – X заказа меньше 0 – отказ", OneDriver, new Location(-1, 2), (400, Invalid));
        yield return Refusal("T2-17 Подбор – X заказа равен N – отказ", OneDriver, new Location(5, 2), (400, Invalid));
        yield return Refusal("T2-18 Подбор – Y заказа меньше 0 – отказ", OneDriver, new Location(2, -1), (400, Invalid));
        yield return Refusal("T2-19 Подбор – Y заказа равен M – отказ", OneDriver, new Location(2, 4), (400, Invalid));
        yield return Refusal("T2-20 Подбор – водителей нет, заказ вне карты – отказ по координатам", NoDrivers, new Location(5, 2), (400, Invalid));
        yield return Refusal("T2-21 Подбор – водителей нет – отказ", NoDrivers, new Location(2, 2), (404, "Свободных водителей нет"));
    }

    private static IEnumerable<TestCaseData> Assignments()
    {
        yield return Assignment(
            "T2-22 Подбор – номер 1 – ближайший водитель", TwoDrivers, new Location(3, 3), 1, DriverAt(2, 3, 2), (3, 2), (3, 3));
        yield return Assignment(
            "T2-23 Подбор – номер 2 – второй водитель, путь сначала по X",
            TwoDrivers, new Location(3, 3), 2, DriverAt(1, 1, 1), (1, 1), (2, 1), (3, 1), (3, 2), (3, 3));
        yield return Assignment(
            "T2-24 Подбор – заказ в начальном углу – путь в сторону уменьшения X и Y",
            TwoDrivers, new Location(0, 0), 2, DriverAt(2, 3, 2), (3, 2), (2, 2), (1, 2), (0, 2), (0, 1), (0, 0));
        yield return Assignment(
            "T2-25 Подбор – водитель в клетке заказа – длина 0", TwoDrivers, new Location(1, 1), 1, DriverAt(1, 1, 1), (1, 1));
        yield return Assignment(
            "T2-26 Подбор – водителей шесть, номер 5 – последний в списке",
            SixDrivers, new Location(0, 0), 5, DriverAt(5, 3, 1), (3, 1), (2, 1), (1, 1), (0, 1), (0, 0));
    }

    private static TestCaseData Refusal(string name, Driver[] drivers, Location order, (int Code, string Text) expected)
    {
        return new TestCaseData(drivers, order, expected).SetName(name);
    }

    private static TestCaseData Assignment(
        string name,
        Driver[] drivers,
        Location order,
        int number,
        Driver expected,
        params (int X, int Y)[] route)
    {
        var cells = route.Select(cell => new Location(cell.X, cell.Y)).ToArray();
        return new TestCaseData(drivers, order, number, expected, cells).SetName(name);
    }

    private sealed record AssignmentBody(int DriverId, Location Location, int RouteLength, Location[] Route);
}
