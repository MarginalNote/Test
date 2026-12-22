using DriverMatching.Core;
using NUnit.Framework;

namespace DriverMatching.Tests;

[TestFixture(typeof(SortingSearch))]
[TestFixture(typeof(SelectionSearch))]
[TestFixture(typeof(DiamondSearch))]
public class NearestDriversTests<TSearch>
    where TSearch : INearestDriversSearch, new()
{
    [TestCaseSource(nameof(DistanceAndOrder))]
    [TestCaseSource(nameof(DriverCount))]
    [TestCaseSource(nameof(MapBorders))]
    public void FindsNearestDrivers(Map map, Location order, (int Id, int Distance)[] expected)
    {
        var nearest = new TSearch().Find(map, order);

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

        yield return Example(
            "T1-04 Поиск – равные расстояния – раньше меньший Id",
            new Map(5, 5, new[] { DriverAt(8, 2, 1), DriverAt(3, 2, 3), DriverAt(5, 1, 2) }),
            new Location(2, 2),
            (3, 1), (5, 1), (8, 1));

        yield return Example(
            "T1-05 Поиск – больший Id ближе – расстояние важнее Id",
            new Map(5, 5, new[] { DriverAt(8, 2, 2), DriverAt(3, 2, 3), DriverAt(5, 1, 2) }),
            new Location(2, 2),
            (8, 0), (3, 1), (5, 1));
    }

    private static IEnumerable<TestCaseData> DriverCount()
    {
        yield return Example(
            "T1-06 Поиск – водителей нет – пустой список",
            new Map(5, 5, Array.Empty<Driver>()),
            new Location(2, 2));

        yield return Example(
            "T1-07 Поиск – водителей четыре – возвращаются все",
            new Map(5, 5, new[] { DriverAt(1, 2, 3), DriverAt(2, 4, 2), DriverAt(3, 4, 3), DriverAt(4, 0, 0) }),
            new Location(2, 2),
            (1, 1), (2, 2), (3, 3), (4, 4));

        yield return Example(
            "T1-08 Поиск – водителей пять – возвращаются все",
            new Map(5, 5, new[]
            {
                DriverAt(1, 2, 3),
                DriverAt(2, 4, 2),
                DriverAt(3, 4, 3),
                DriverAt(4, 0, 0),
                DriverAt(5, 2, 2),
            }),
            new Location(2, 2),
            (5, 0), (1, 1), (2, 2), (3, 3), (4, 4));

        yield return Example(
            "T1-09 Поиск – водителей шесть – самый дальний не входит",
            new Map(5, 5, new[]
            {
                DriverAt(1, 2, 3),
                DriverAt(2, 4, 2),
                DriverAt(3, 4, 3),
                DriverAt(4, 0, 0),
                DriverAt(5, 2, 2),
                DriverAt(6, 1, 2),
            }),
            new Location(2, 2),
            (5, 0), (1, 1), (6, 1), (2, 2), (3, 3));

        yield return Example(
            "T1-10 Поиск – ничья за пятое место – проходит меньший Id",
            new Map(5, 5, new[]
            {
                DriverAt(60, 2, 4),
                DriverAt(50, 4, 2),
                DriverAt(40, 2, 3),
                DriverAt(30, 3, 2),
                DriverAt(20, 1, 2),
                DriverAt(10, 2, 1),
            }),
            new Location(2, 2),
            (10, 1), (20, 1), (30, 1), (40, 1), (50, 2));
    }

    private static IEnumerable<TestCaseData> MapBorders()
    {
        yield return Example(
            "T1-11 Поиск – заказ в начальном углу карты 6×3 – порядок по расстоянию",
            new Map(6, 3, new[] { DriverAt(1, 5, 2), DriverAt(2, 0, 2), DriverAt(3, 5, 0) }),
            new Location(0, 0),
            (2, 2), (3, 5), (1, 7));

        yield return Example(
            "T1-12 Поиск – заказ в дальнем углу карты 6×3 – порядок по расстоянию",
            new Map(6, 3, new[] { DriverAt(1, 0, 0), DriverAt(2, 0, 2), DriverAt(3, 5, 1) }),
            new Location(5, 2),
            (3, 1), (2, 5), (1, 7));

        yield return Example(
            "T1-13 Поиск – заказ на краю карты 6×3 – порядок по расстоянию и Id",
            new Map(6, 3, new[] { DriverAt(1, 3, 2), DriverAt(2, 0, 0), DriverAt(3, 5, 0), DriverAt(4, 5, 2) }),
            new Location(3, 0),
            (1, 2), (3, 2), (2, 3), (4, 4));

        yield return Example(
            "T1-14 Поиск – карта 1×1 – водитель в единственной клетке",
            new Map(1, 1, new[] { DriverAt(1, 0, 0) }),
            new Location(0, 0),
            (1, 0));

        yield return Example(
            "T1-15 Поиск – заказ в дальнем углу карты 3×7 – порядок по расстоянию",
            new Map(3, 7, new[] { DriverAt(1, 0, 0), DriverAt(2, 0, 6), DriverAt(3, 2, 1) }),
            new Location(2, 6),
            (2, 2), (3, 5), (1, 8));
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
