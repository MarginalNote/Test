namespace DriverMatching.Core;

public sealed class Map
{
    public Map(int width, int height, IReadOnlyCollection<Driver> drivers)
    {
        Width = width;
        Height = height;
        Drivers = drivers;
    }

    public int Width { get; }

    public int Height { get; }

    public IReadOnlyCollection<Driver> Drivers { get; }
}
