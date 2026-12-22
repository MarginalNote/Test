namespace DriverMatching.Core;

public sealed class SortingSearch : INearestDriversSearch
{
    public IReadOnlyList<NearestDriver> Find(Map map, Location order)
    {
        return map.Drivers
            .Select(driver => new NearestDriver(driver, driver.Location.DistanceTo(order)))
            .OrderBy(found => found.Distance)
            .ThenBy(found => found.Driver.Id)
            .Take(INearestDriversSearch.MaxDrivers)
            .ToArray();
    }
}
