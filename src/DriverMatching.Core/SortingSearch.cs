namespace DriverMatching.Core;

public sealed class SortingSearch : INearestDriversSearch
{
    private const int MaxDrivers = 5;

    public IReadOnlyList<NearestDriver> Find(Map map, Location order)
    {
        return map.Drivers
            .Select(driver => new NearestDriver(driver, driver.Location.DistanceTo(order)))
            .OrderBy(found => found.Distance)
            .ThenBy(found => found.Driver.Id)
            .Take(MaxDrivers)
            .ToArray();
    }
}
