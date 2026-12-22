using DriverMatching.Core;

namespace DriverMatching.Api.Services;

public interface IDriverAssignment
{
    /// <summary>Возвращает null, если на карте нет водителей.</summary>
    Task<Assignment?> AssignAsync(Order order, CancellationToken cancellationToken);
}
