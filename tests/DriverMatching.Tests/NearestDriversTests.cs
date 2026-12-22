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
