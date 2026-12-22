using DriverMatching.Core;

namespace DriverMatching.Tests;

internal static class TestDrivers
{
    public static Driver DriverAt(int id, int x, int y)
    {
        return new Driver(id, new Location(x, y));
    }
}
