namespace DriverMatching.Core;

public interface INearestDriversSearch
{
    IReadOnlyList<NearestDriver> Find(Map map, Location order);
}
