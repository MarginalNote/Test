namespace DriverMatching.Core;

/// <summary>
/// Обходит карту от заказа наружу: клетки на одинаковом расстоянии от заказа образуют ромб.
/// Останавливается, как только найдено нужное число водителей.
/// </summary>
public sealed class DiamondSearch : INearestDriversSearch
{
    public IReadOnlyList<NearestDriver> Find(Map map, Location order)
    {
        var nearest = new List<NearestDriver>(INearestDriversSearch.MaxDrivers);
        var required = Math.Min(INearestDriversSearch.MaxDrivers, map.Drivers.Count);
        var maxDistance = map.Width + map.Height - 2;

        for (var distance = 0; distance <= maxDistance && nearest.Count < required; distance++)
        {
            var found = FindAtDistance(map, order, distance)
                .OrderBy(driver => driver.Id)
                .Take(required - nearest.Count)
                .Select(driver => new NearestDriver(driver, distance));
            nearest.AddRange(found);
        }

        return nearest;
    }

    private static List<Driver> FindAtDistance(Map map, Location order, int distance)
    {
        var drivers = new List<Driver>();
        var firstX = Math.Max(0, order.X - distance);
        var lastX = Math.Min(map.Width - 1, order.X + distance);

        for (var x = firstX; x <= lastX; x++)
        {
            var offsetY = distance - Math.Abs(x - order.X);
            AddDriverAt(drivers, map, new Location(x, order.Y - offsetY));
            if (offsetY > 0)
            {
                AddDriverAt(drivers, map, new Location(x, order.Y + offsetY));
            }
        }

        return drivers;
    }

    private static void AddDriverAt(List<Driver> drivers, Map map, Location location)
    {
        var isOnMap = location.Y >= 0 && location.Y < map.Height;
        if (isOnMap && map.FindDriver(location) is { } driver)
        {
            drivers.Add(driver);
        }
    }
}
