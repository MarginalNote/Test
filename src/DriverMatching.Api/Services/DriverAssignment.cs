using DriverMatching.Core;

namespace DriverMatching.Api.Services;

public sealed class DriverAssignment : IDriverAssignment
{
    private readonly IDriverStorage _storage;
    private readonly IRandomNumberSource _randomNumbers;

    public DriverAssignment(IDriverStorage storage, IRandomNumberSource randomNumbers)
    {
        _storage = storage;
        _randomNumbers = randomNumbers;
    }

    public async Task<Assignment?> AssignAsync(Order order, CancellationToken cancellationToken)
    {
        var nearest = _storage.FindNearest(order.Location);
        if (nearest.Count == 0)
        {
            return null;
        }

        var number = await _randomNumbers.GetNumberAsync(nearest.Count, cancellationToken);
        var selected = nearest[number - 1];

        return new Assignment(selected, DriverRoute.Build(selected.Driver.Location, order.Location));
    }
}
