namespace DriverMatching.Core;

public sealed class Map
{
    private readonly Driver?[,] _driversByCell;
    private readonly Dictionary<int, Driver> _driversById = new();

    public Map(int width, int height, IReadOnlyCollection<Driver> drivers)
    {
        Width = width;
        Height = height;
        _driversByCell = new Driver?[width, height];

        foreach (var driver in drivers)
        {
            Place(driver);
        }
    }

    public int Width { get; }

    public int Height { get; }

    public IReadOnlyCollection<Driver> Drivers => _driversById.Values;

    public bool Contains(Location location)
    {
        return location.X >= 0 && location.X < Width
            && location.Y >= 0 && location.Y < Height;
    }

    public Driver? FindDriver(Location location)
    {
        return _driversByCell[location.X, location.Y];
    }

    /// <summary>Ставит водителя в свободную клетку; если он уже на карте, прежняя клетка освобождается.</summary>
    /// <returns>true, если водитель уже был на карте.</returns>
    /// <exception cref="InvalidOperationException">Клетка занята другим водителем.</exception>
    public bool Place(Driver driver)
    {
        var occupant = FindDriver(driver.Location);
        if (occupant is not null && occupant.Id != driver.Id)
        {
            throw new InvalidOperationException($"Клетка ({driver.Location.X}, {driver.Location.Y}) занята другим водителем.");
        }

        var wasOnMap = Remove(driver.Id);
        _driversById[driver.Id] = driver;
        _driversByCell[driver.Location.X, driver.Location.Y] = driver;

        return wasOnMap;
    }

    public bool Remove(int driverId)
    {
        if (!_driversById.Remove(driverId, out var driver))
        {
            return false;
        }

        _driversByCell[driver.Location.X, driver.Location.Y] = null;
        return true;
    }
}
