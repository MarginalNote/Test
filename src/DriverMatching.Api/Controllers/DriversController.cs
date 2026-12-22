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

    public DriversController(IDriverStorage storage)
    {
        _storage = storage;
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
            SetLocationResult.Occupied => Problem(Messages.OccupiedLocation, statusCode: StatusCodes.Status409Conflict),
            _ => Problem(Messages.InvalidLocation, statusCode: StatusCodes.Status400BadRequest),
        };
    }
}
