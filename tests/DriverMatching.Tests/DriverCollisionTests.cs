using DriverMatching.Api.Services;
using DriverMatching.Api.Settings;
using DriverMatching.Core;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using static DriverMatching.Tests.TestDrivers;

namespace DriverMatching.Tests;

public class DriverCollisionTests
{
    private const int DriverCount = 20;
    private const int RoundCount = 200;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    [Test]
    [Description("T2-41 Координаты – 20 водителей одновременно в одну клетку – успешен ровно один")]
    public async Task OnlyOneDriverTakesFreeCell()
    {
        for (var round = 0; round < RoundCount; round++)
        {
            var storage = new DriverStorage(Options.Create(new MapSettings { N = 5, M = 4 }), new DiamondSearch());
            using var start = new Barrier(DriverCount);

            var attempts = Enumerable.Range(1, DriverCount)
                .Select(id => Task.Factory.StartNew(
                    () => TakeCell(storage, start, id),
                    CancellationToken.None,
                    TaskCreationOptions.LongRunning,
                    TaskScheduler.Default))
                .ToArray();
            var results = await Task.WhenAll(attempts).WaitAsync(Timeout);

            var winnerId = Array.IndexOf(results, SetLocationResult.Added) + 1;
            Assert.That(results.Count(result => result == SetLocationResult.Added), Is.EqualTo(1), $"Повтор {round}");
            Assert.That(results.Count(result => result == SetLocationResult.Occupied), Is.EqualTo(DriverCount - 1));
            Assert.That(
                storage.FindNearest(new Location(2, 2)),
                Is.EqualTo(new[] { new NearestDriver(DriverAt(winnerId, 2, 2), 0) }));
        }
    }

    private static SetLocationResult TakeCell(DriverStorage storage, Barrier start, int id)
    {
        start.SignalAndWait(Timeout);
        return storage.SetLocation(DriverAt(id, 2, 2));
    }
}
