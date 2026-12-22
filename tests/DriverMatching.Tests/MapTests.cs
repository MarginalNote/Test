using DriverMatching.Core;
using NUnit.Framework;
using static DriverMatching.Tests.TestDrivers;

namespace DriverMatching.Tests;

[Category("Дополнительные")]
public class MapTests
{
    [Test]
    [Description("Карта не ставит водителя в клетку, занятую другим водителем, и не меняется (INV2-1)")]
    public void RejectsOccupiedCell()
    {
        var first = DriverAt(1, 1, 1);
        var second = DriverAt(2, 3, 2);
        var map = new Map(5, 4, new[] { first, second });

        Assert.That(() => map.Place(DriverAt(1, 3, 2)), Throws.InvalidOperationException);

        Assert.That(map.Drivers, Is.EquivalentTo(new[] { first, second }));
        Assert.That(map.FindDriver(first.Location), Is.EqualTo(first));
        Assert.That(map.FindDriver(second.Location), Is.EqualTo(second));
    }
}
