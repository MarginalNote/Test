using DriverMatching.Api.Limiting;
using DriverMatching.Api.Services;
using DriverMatching.Api.Settings;
using DriverMatching.Core;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<MapSettings>()
    .BindConfiguration("MapSettings")
    .Validate(settings => settings.N > 0, "MapSettings:N: ожидается число больше нуля")
    .Validate(settings => settings.M > 0, "MapSettings:M: ожидается число больше нуля")
    .ValidateOnStart();

builder.Services.AddOptions<ServiceSettings>()
    .BindConfiguration("Settings")
    .Validate(settings => settings.ParallelLimit > 0, "Settings:ParallelLimit: ожидается число больше нуля")
    .ValidateOnStart();
builder.Services.AddOptions<RandomNumberApiSettings>()
    .BindConfiguration("RandomNumberApi")
    .Validate(settings => settings.TimeoutSeconds > 0, "RandomNumberApi:TimeoutSeconds: ожидается число больше нуля")
    .Validate(settings => settings.HasAbsoluteAddress(), "RandomNumberApi:BaseAddress: ожидается абсолютный адрес http или https")
    .ValidateOnStart();

builder.Services.AddSingleton<ParallelRequestCounter>();
builder.Services.AddSingleton<INearestDriversSearch, DiamondSearch>();
builder.Services.AddSingleton<IDriverStorage, DriverStorage>();
builder.Services.AddTransient<IDriverAssignment, DriverAssignment>();
builder.Services.AddHttpClient<IRandomNumberSource, RandomNumberApiClient>((services, client) =>
{
    var settings = services.GetRequiredService<IOptions<RandomNumberApiSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseAddress);
    client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
});
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ParallelLimitMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
