using DriverMatching.Api.Contracts;
using DriverMatching.Api.Services;
using DriverMatching.Core;
using Microsoft.AspNetCore.Mvc;

namespace DriverMatching.Api.Controllers;

[ApiController]
[Route("orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IDriverStorage _storage;
    private readonly IDriverAssignment _assignment;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IDriverStorage storage, IDriverAssignment assignment, ILogger<OrdersController> logger)
    {
        _storage = storage;
        _assignment = assignment;
        _logger = logger;
    }

    /// <summary>Подбирает водителя на заказ и строит маршрут от водителя до заказа.</summary>
    [HttpPost("assign")]
    [ProducesResponseType(typeof(AssignmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Assign(LocationRequest request, CancellationToken cancellationToken)
    {
        var order = new Order(request.Id!.Value, new Location(request.X!.Value, request.Y!.Value));
        if (!_storage.IsOnMap(order.Location))
        {
            _logger.OrderOutsideMap(order.Id, order.Location.X, order.Location.Y);
            return Problem(Messages.InvalidLocation, statusCode: StatusCodes.Status400BadRequest);
        }

        var assignment = await _assignment.AssignAsync(order, cancellationToken);
        if (assignment is null)
        {
            return Problem(Messages.NoDrivers, statusCode: StatusCodes.Status404NotFound);
        }

        var (driver, distance) = assignment.Nearest;
        return Ok(new AssignmentResponse(driver.Id, driver.Location, distance, assignment.Route));
    }
}
