using DriverMatching.Api.Services;
using DriverMatching.Api.Settings;
using DriverMatching.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<MapSettings>()
    .BindConfiguration("MapSettings")
    .Validate(settings => settings.N > 0, "MapSettings:N: ожидается число больше нуля")
    .Validate(settings => settings.M > 0, "MapSettings:M: ожидается число больше нуля")
    .ValidateOnStart();

builder.Services.AddSingleton<INearestDriversSearch, DiamondSearch>();
builder.Services.AddSingleton<IDriverStorage, DriverStorage>();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
