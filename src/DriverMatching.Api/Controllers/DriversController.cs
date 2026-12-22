using DriverMatching.Api.Contracts;
using DriverMatching.Api.Services;
using DriverMatching.Core;
using Microsoft.AspNetCore.Mvc;

namespace DriverMatching.Api.Controllers;

[ApiController]
[Route("drivers")]
public sealed class DriversController : ControllerBase
{
    private readonly IDriverStorage _storage;
    private readonly ILogger<DriversController> _logger;

    public DriversController(IDriverStorage storage, ILogger<DriversController> logger)
    {
        _storage = storage;
        _logger = logger;
    }

    /// <summary>Добавляет водителя на карту или меняет его координаты.</summary>
    [HttpPost("location")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult SetLocation(LocationRequest request)
    {
        var driver = new Driver(request.Id!.Value, new Location(request.X!.Value, request.Y!.Value));

        return _storage.SetLocation(driver) switch
        {
            SetLocationResult.Added => Ok(new MessageResponse(Messages.LocationAdded)),
            SetLocationResult.Changed => Ok(new MessageResponse(Messages.LocationChanged)),
            SetLocationResult.Occupied => RejectOccupied(driver),
            _ => RejectOutsideMap(driver),
        };
    }

    private ObjectResult RejectOccupied(Driver driver)
    {
        _logger.LocationOccupied(driver.Id, driver.Location.X, driver.Location.Y);
        return Problem(Messages.OccupiedLocation, statusCode: StatusCodes.Status409Conflict);
    }

    private ObjectResult RejectOutsideMap(Driver driver)
    {
        _logger.DriverOutsideMap(driver.Id, driver.Location.X, driver.Location.Y);
        return Problem(Messages.InvalidLocation, statusCode: StatusCodes.Status400BadRequest);
    }
}
