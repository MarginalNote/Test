namespace DriverMatching.Api.Settings;

public sealed class RandomNumberApiSettings
{
    public string BaseAddress { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; }
}
