namespace DriverMatching.Core;

public static class DriverRoute
{
    /// <summary>Клетки от начала до конца включительно: сначала по X, затем по Y.</summary>
    public static IReadOnlyList<Location> Build(Location from, Location to)
    {
        var route = new List<Location> { from };
        var current = from;

        while (current != to)
        {
            current = NextCell(current, to);
            route.Add(current);
        }

        return route;
    }

    private static Location NextCell(Location current, Location to)
    {
        return current.X == to.X
            ? current with { Y = current.Y + Math.Sign(to.Y - current.Y) }
            : current with { X = current.X + Math.Sign(to.X - current.X) };
    }
}
