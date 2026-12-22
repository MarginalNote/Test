using DriverMatching.Api.Settings;
using DriverMatching.Core;
using Microsoft.Extensions.Options;

namespace DriverMatching.Api.Services;

/// <summary>Потокобезопасно: любое обращение к карте выполняется под одной блокировкой.</summary>
public sealed class DriverStorage : IDriverStorage
{
    private readonly object _lock = new();
    private readonly Map _map;
    private readonly INearestDriversSearch _search;

    public DriverStorage(IOptions<MapSettings> settings, INearestDriversSearch search)
    {
        _map = new Map(settings.Value.N, settings.Value.M, Array.Empty<Driver>());
        _search = search;
    }

    public bool IsOnMap(Location location)
    {
        lock (_lock)
        {
            return _map.Contains(location);
        }
    }

    public SetLocationResult SetLocation(Driver driver)
    {
        lock (_lock)
        {
            if (!_map.Contains(driver.Location))
            {
                _map.Remove(driver.Id);
                return SetLocationResult.OutsideMap;
            }

            return PlaceOnMap(driver);
        }
    }

    public IReadOnlyList<NearestDriver> FindNearest(Location order)
    {
        lock (_lock)
        {
            return _search.Find(_map, order);
        }
    }

    private SetLocationResult PlaceOnMap(Driver driver)
    {
        var occupant = _map.FindDriver(driver.Location);
        if (occupant is not null && occupant.Id != driver.Id)
        {
            return SetLocationResult.Occupied;
        }

        return _map.Place(driver) ? SetLocationResult.Changed : SetLocationResult.Added;
    }
}
