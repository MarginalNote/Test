using DriverMatching.Core;
using NUnit.Framework;

namespace DriverMatching.Tests;

public class NearestDriversTests
{
    [TestCaseSource(nameof(DistanceAndOrder))]
    public void FindsNearestDrivers(Map map, Location order, (int Id, int Distance)[] expected)
    {
        var nearest = SortingSearch.Find(map, order);

        Assert.That(nearest.Select(found => (found.Driver.Id, found.Distance)), Is.EqualTo(expected));
    }

    private static IEnumerable<TestCaseData> DistanceAndOrder()
    {
        yield return Example(
            "T1-01 Поиск – водитель в клетке заказа – расстояние 0",
            new Map(5, 5, new[] { DriverAt(7, 2, 2) }),
            new Location(2, 2),
            (7, 0));

        yield return Example(
            "T1-02 Поиск – расстояние по шагам сетки – не по прямой",
            new Map(10, 10, new[] { DriverAt(1, 3, 3), DriverAt(2, 0, 5) }),
            new Location(0, 0),
            (2, 5), (1, 6));

        yield return Example(
            "T1-03 Поиск – разные расстояния – раньше ближайший",
            new Map(5, 5, new[] { DriverAt(1, 4, 4), DriverAt(2, 2, 3), DriverAt(3, 0, 2) }),
            new Location(2, 2),
            (2, 1), (3, 2), (1, 4));
    }

    private static TestCaseData Example(string name, Map map, Location order, params (int Id, int Distance)[] expected)
    {
        return new TestCaseData(map, order, expected).SetName(name);
    }

    private static Driver DriverAt(int id, int x, int y)
    {
        return new Driver(id, new Location(x, y));
    }
}
