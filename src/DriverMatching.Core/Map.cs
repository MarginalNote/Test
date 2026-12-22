namespace DriverMatching.Core;

public sealed class Map
{
    private readonly Driver?[,] _driversByCell;

    public Map(int width, int height, IReadOnlyCollection<Driver> drivers)
    {
        Width = width;
        Height = height;
        Drivers = drivers;
        _driversByCell = new Driver?[width, height];

        foreach (var driver in drivers)
        {
            _driversByCell[driver.Location.X, driver.Location.Y] = driver;
        }
    }

    public int Width { get; }

    public int Height { get; }

    public IReadOnlyCollection<Driver> Drivers { get; }

    public Driver? FindDriver(Location location)
    {
        return _driversByCell[location.X, location.Y];
    }
}
