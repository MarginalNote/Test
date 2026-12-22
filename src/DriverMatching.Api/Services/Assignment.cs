using DriverMatching.Core;

namespace DriverMatching.Api.Services;

public sealed record Assignment(NearestDriver Nearest, IReadOnlyList<Location> Route);
