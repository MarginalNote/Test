using DriverMatching.Core;

namespace DriverMatching.Api.Contracts;

public sealed record AssignmentResponse(int DriverId, Location Location, int RouteLength, IReadOnlyList<Location> Route);
