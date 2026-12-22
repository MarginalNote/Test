using DriverMatching.Core;

namespace DriverMatching.Api.Services;

public interface IDriverStorage
{
    bool IsOnMap(Location location);

    SetLocationResult SetLocation(Driver driver);

    IReadOnlyList<NearestDriver> FindNearest(Location order);
}
