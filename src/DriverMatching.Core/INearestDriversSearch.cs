namespace DriverMatching.Core;

public interface INearestDriversSearch
{
    const int MaxDrivers = 5;

    IReadOnlyList<NearestDriver> Find(Map map, Location order);
}
