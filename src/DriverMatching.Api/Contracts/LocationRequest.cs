using System.ComponentModel.DataAnnotations;

namespace DriverMatching.Api.Contracts;

public sealed class LocationRequest
{
    [Required]
    public int? Id { get; set; }

    [Required]
    public int? X { get; set; }

    [Required]
    public int? Y { get; set; }
}
