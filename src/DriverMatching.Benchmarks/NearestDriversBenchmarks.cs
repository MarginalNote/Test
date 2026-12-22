using BenchmarkDotNet.Attributes;
using DriverMatching.Core;

namespace DriverMatching.Benchmarks;

[ShortRunJob]
[MemoryDiagnoser]
public class NearestDriversBenchmarks
{
    private const int MapSide = 1000;
    private const int OrderCount = 20;
    private const int Seed = 1;

    private readonly SortingSearch _sorting = new();
    private readonly SelectionSearch _selection = new();
    private readonly DiamondSearch _diamond = new();

    private Map _map = null!;
    private Location[] _orders = null!;

    [Params(100, 10_000, 100_000)]
    public int DriverCount { get; set; }

    [GlobalSetup]
    public void CreateMap()
    {
        var random = new Random(Seed);
        var drivers = Enumerable.Range(0, MapSide * MapSide)
            .OrderBy(_ => random.Next())
            .Take(DriverCount)
            .Select((cell, index) => new Driver(index + 1, new Location(cell % MapSide, cell / MapSide)))
            .ToArray();

        _map = new Map(MapSide, MapSide, drivers);
        _orders = Enumerable.Range(0, OrderCount)
            .Select(_ => new Location(random.Next(MapSide), random.Next(MapSide)))
            .ToArray();
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = OrderCount)]
    public int Sorting()
    {
        return FindForAllOrders(_sorting);
    }

    [Benchmark(OperationsPerInvoke = OrderCount)]
    public int Selection()
    {
        return FindForAllOrders(_selection);
    }

    [Benchmark(OperationsPerInvoke = OrderCount)]
    public int Diamond()
    {
        return FindForAllOrders(_diamond);
    }

    private int FindForAllOrders(INearestDriversSearch search)
    {
        var foundCount = 0;
        foreach (var order in _orders)
        {
            foundCount += search.Find(_map, order).Count;
        }

        return foundCount;
    }
}
