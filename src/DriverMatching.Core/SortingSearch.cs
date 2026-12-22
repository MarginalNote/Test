namespace DriverMatching.Core;

public static class SortingSearch
{
    private const int MaxDrivers = 5;

    public static IReadOnlyList<NearestDriver> Find(Map map, Location order)
    {
        return map.Drivers
            .Select(driver => new NearestDriver(driver, driver.Location.DistanceTo(order)))
            .OrderBy(found => found.Distance)
            .ThenBy(found => found.Driver.Id)
            .Take(MaxDrivers)
            .ToArray();
    }
}
