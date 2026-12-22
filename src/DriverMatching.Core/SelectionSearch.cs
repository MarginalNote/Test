namespace DriverMatching.Core;

public sealed class SelectionSearch : INearestDriversSearch
{
    public IReadOnlyList<NearestDriver> Find(Map map, Location order)
    {
        var nearest = new List<NearestDriver>(INearestDriversSearch.MaxDrivers + 1);

        foreach (var driver in map.Drivers)
        {
            AddIfNear(nearest, driver, driver.Location.DistanceTo(order));
        }

        return nearest;
    }

    private static void AddIfNear(List<NearestDriver> nearest, Driver driver, int distance)
    {
        var position = nearest.Count;
        while (position > 0 && IsBefore(driver, distance, nearest[position - 1]))
        {
            position--;
        }

        if (position == INearestDriversSearch.MaxDrivers)
        {
            return;
        }

        nearest.Insert(position, new NearestDriver(driver, distance));
        if (nearest.Count > INearestDriversSearch.MaxDrivers)
        {
            nearest.RemoveAt(INearestDriversSearch.MaxDrivers);
        }
    }

    private static bool IsBefore(Driver driver, int distance, NearestDriver other)
    {
        return distance < other.Distance
            || (distance == other.Distance && driver.Id < other.Driver.Id);
    }
}
