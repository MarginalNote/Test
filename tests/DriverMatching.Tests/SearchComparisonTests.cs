using DriverMatching.Core;
using NUnit.Framework;

namespace DriverMatching.Tests;

[Category("Дополнительные")]
public class SearchComparisonTests
{
    private const int MapCount = 500;
    private const int MaxSide = 12;

    private static readonly INearestDriversSearch[] ComparedSearches =
    {
        new SelectionSearch(),
        new DiamondSearch(),
    };

    private static readonly INearestDriversSearch[] AllSearches =
    {
        new SortingSearch(),
        new SelectionSearch(),
        new DiamondSearch(),
    };

    [TestCaseSource(nameof(ComparedSearches))]
    [Description("Остальные алгоритмы на случайных картах находят тех же водителей, что и перебор с сортировкой (POST1-4)")]
    public void FindsSameDriversAsSortingSearch(INearestDriversSearch search)
    {
        for (var seed = 0; seed < MapCount; seed++)
        {
            var (map, order) = CreateRandomMap(new Random(seed));

            var nearest = search.Find(map, order);

            Assert.That(nearest, Is.EqualTo(new SortingSearch().Find(map, order)), $"Карта {seed}");
        }
    }

    [TestCaseSource(nameof(AllSearches))]
    [Description("Поиск не меняет состав водителей на карте (POST1-3)")]
    public void KeepsDriversOnMap(INearestDriversSearch search)
    {
        for (var seed = 0; seed < MapCount; seed++)
        {
            var (map, order) = CreateRandomMap(new Random(seed));
            var driversBefore = map.Drivers.ToArray();

            search.Find(map, order);

            Assert.That(map.Drivers, Is.EqualTo(driversBefore), $"Карта {seed}");
        }
    }

    private static (Map Map, Location Order) CreateRandomMap(Random random)
    {
        var width = random.Next(1, MaxSide + 1);
        var height = random.Next(1, MaxSide + 1);
        var cellCount = width * height;
        var cells = Shuffle(Enumerable.Range(0, cellCount), random);
        var ids = Shuffle(Enumerable.Range(1, cellCount), random);

        var drivers = cells
            .Zip(ids, (cell, id) => new Driver(id, new Location(cell % width, cell / width)))
            .Take(random.Next(cellCount + 1))
            .ToArray();
        var order = new Location(random.Next(width), random.Next(height));

        return (new Map(width, height, drivers), order);
    }

    private static int[] Shuffle(IEnumerable<int> numbers, Random random)
    {
        return numbers.OrderBy(_ => random.Next()).ToArray();
    }
}
