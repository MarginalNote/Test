namespace DriverMatching.Api.Settings;

public sealed class RandomNumberApiSettings
{
    public string BaseAddress { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; }

    public bool HasAbsoluteAddress()
    {
        return Uri.TryCreate(BaseAddress, UriKind.Absolute, out var address)
            && (address.Scheme == Uri.UriSchemeHttp || address.Scheme == Uri.UriSchemeHttps);
    }
}
