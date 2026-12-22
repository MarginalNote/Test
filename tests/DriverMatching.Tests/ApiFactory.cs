using System.Net.Http.Json;
using DriverMatching.Api.Services;
using DriverMatching.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DriverMatching.Tests;

/// <summary>Запускает сервис в памяти с картой 5×4.</summary>
internal sealed class ApiFactory : WebApplicationFactory<Program>
{
    private const int Width = 5;
    private const int Height = 4;

    private readonly Dictionary<string, string> _settings = new()
    {
        ["MapSettings:N"] = $"{Width}",
        ["MapSettings:M"] = $"{Height}",
    };

    private HttpMessageHandler _randomNumberApi = StubRandomNumberApi.Returns("[1]");

    public ApiFactory WithRandomNumberApi(HttpMessageHandler handler)
    {
        _randomNumberApi = handler;
        return this;
    }

    public ApiFactory WithSetting(string key, string value)
    {
        _settings[key] = value;
        return this;
    }

    public ApiFactory WithDrivers(IEnumerable<Driver> drivers)
    {
        var storage = Services.GetRequiredService<IDriverStorage>();
        foreach (var driver in drivers)
        {
            storage.SetLocation(driver);
        }

        return this;
    }

    /// <summary>Поиск возвращает не больше пяти водителей, поэтому карта осматривается из двух противоположных углов.</summary>
    public Driver[] GetDrivers()
    {
        var storage = Services.GetRequiredService<IDriverStorage>();

        return storage.FindNearest(new Location(0, 0))
            .Concat(storage.FindNearest(new Location(Width - 1, Height - 1)))
            .Select(found => found.Driver)
            .Distinct()
            .OrderBy(driver => driver.Id)
            .ToArray();
    }

    public Task<HttpResponseMessage> SendDriverAsync(Driver driver)
    {
        return CreateClient().PostAsJsonAsync("/drivers/location", new { driver.Id, driver.Location.X, driver.Location.Y });
    }

    public Task<HttpResponseMessage> SendOrderAsync(Location location)
    {
        return CreateClient().PostAsJsonAsync("/orders/assign", new { Id = 7, location.X, location.Y });
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(configuration => configuration.AddInMemoryCollection(_settings));
        builder.ConfigureTestServices(services => services
            .AddHttpClient<IRandomNumberSource, RandomNumberApiClient>()
            .ConfigurePrimaryHttpMessageHandler(() => _randomNumberApi));
    }
}
