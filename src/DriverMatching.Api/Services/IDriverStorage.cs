using DriverMatching.Core;

namespace DriverMatching.Api.Services;

public interface IDriverStorage
{
    SetLocationResult SetLocation(Driver driver);

    IReadOnlyList<NearestDriver> FindNearest(Location order);
}
