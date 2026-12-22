using DriverMatching.Core;
using NUnit.Framework;
using static DriverMatching.Tests.TestDrivers;

namespace DriverMatching.Tests;

public class DriverLocationTests
{
    private const string Invalid = "Координаты некорректны";
    private const string Occupied = "Здесь уже находится другой водитель";
    private const string Added = "Координаты успешно добавлены";
    private const string Changed = "Координаты успешно изменены";

    private static readonly Driver[] OneDriver = { DriverAt(1, 1, 1) };
    private static readonly Driver[] TwoDrivers = { DriverAt(1, 1, 1), DriverAt(2, 3, 2) };

    [TestCaseSource(nameof(MapBorders))]
    [TestCaseSource(nameof(AddAndChange))]
    public async Task SetsDriverLocation(Driver[] before, Driver[] requests, (int Code, string Text) expected, Driver[] after)
    {
        using var factory = new ApiFactory().WithDrivers(before.Concat(requests.SkipLast(1)));

        using var response = await factory.SendDriverAsync(requests.Last());

        Assert.That(await ApiResponse.ReadAsync(response), Is.EqualTo(expected));
        Assert.That(factory.GetDrivers(), Is.EqualTo(after));
    }

    private static IEnumerable<TestCaseData> MapBorders()
    {
        yield return Example("T2-01 Координаты – X меньше 0 – отказ", OneDriver, new[] { DriverAt(9, -1, 2) }, (400, Invalid), OneDriver);
        yield return Example("T2-02 Координаты – X равен N – отказ", OneDriver, new[] { DriverAt(9, 5, 2) }, (400, Invalid), OneDriver);
        yield return Example("T2-03 Координаты – Y меньше 0 – отказ", OneDriver, new[] { DriverAt(9, 2, -1) }, (400, Invalid), OneDriver);
        yield return Example("T2-04 Координаты – Y равен M – отказ", OneDriver, new[] { DriverAt(9, 2, 4) }, (400, Invalid), OneDriver);
        yield return Example(
            "T2-05 Координаты – начальный угол карты – водитель добавлен",
            OneDriver,
            new[] { DriverAt(9, 0, 0) },
            (200, Added),
            new[] { DriverAt(1, 1, 1), DriverAt(9, 0, 0) });
        yield return Example(
            "T2-06 Координаты – дальний угол карты – водитель добавлен",
            OneDriver,
            new[] { DriverAt(9, 4, 3) },
            (200, Added),
            new[] { DriverAt(1, 1, 1), DriverAt(9, 4, 3) });
    }

    private static IEnumerable<TestCaseData> AddAndChange()
    {
        yield return Example(
            "T2-07 Координаты – новый водитель в свободной клетке – добавлен",
            TwoDrivers,
            new[] { DriverAt(3, 2, 2) },
            (200, Added),
            new[] { DriverAt(1, 1, 1), DriverAt(2, 3, 2), DriverAt(3, 2, 2) });
        yield return Example(
            "T2-08 Координаты – переход в свободную клетку – изменены",
            TwoDrivers,
            new[] { DriverAt(1, 2, 2) },
            (200, Changed),
            new[] { DriverAt(1, 2, 2), DriverAt(2, 3, 2) });
        yield return Example(
            "T2-09 Координаты – переход в занятую клетку – водитель остаётся на месте",
            TwoDrivers,
            new[] { DriverAt(1, 3, 2) },
            (409, Occupied),
            TwoDrivers);
        yield return Example(
            "T2-10 Координаты – новый водитель в занятой клетке – не добавлен",
            TwoDrivers,
            new[] { DriverAt(3, 3, 2) },
            (409, Occupied),
            TwoDrivers);
        yield return Example(
            "T2-11 Координаты – своя же клетка – изменены",
            TwoDrivers,
            new[] { DriverAt(1, 1, 1) },
            (200, Changed),
            TwoDrivers);
        yield return Example(
            "T2-12 Координаты – выход за карту – водитель удалён",
            TwoDrivers,
            new[] { DriverAt(1, 5, 1) },
            (400, Invalid),
            new[] { DriverAt(2, 3, 2) });
        yield return Example(
            "T2-13 Координаты – клетка после перехода – свободна для другого",
            TwoDrivers,
            new[] { DriverAt(1, 2, 2), DriverAt(3, 1, 1) },
            (200, Added),
            new[] { DriverAt(1, 2, 2), DriverAt(2, 3, 2), DriverAt(3, 1, 1) });
        yield return Example(
            "T2-14 Координаты – клетка после удаления – свободна для другого",
            TwoDrivers,
            new[] { DriverAt(1, 5, 1), DriverAt(3, 1, 1) },
            (200, Added),
            new[] { DriverAt(2, 3, 2), DriverAt(3, 1, 1) });
        yield return Example(
            "T2-15 Координаты – удалённый водитель вернулся – добавлен заново",
            TwoDrivers,
            new[] { DriverAt(1, 5, 1), DriverAt(1, 0, 0) },
            (200, Added),
            new[] { DriverAt(1, 0, 0), DriverAt(2, 3, 2) });
    }

    private static TestCaseData Example(
        string name,
        Driver[] before,
        Driver[] requests,
        (int Code, string Text) expected,
        Driver[] after)
    {
        return new TestCaseData(before, requests, expected, after).SetName(name);
    }
}
