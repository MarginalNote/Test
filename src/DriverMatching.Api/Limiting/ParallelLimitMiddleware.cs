namespace DriverMatching.Api.Limiting;

/// <summary>Отвечает 503, если сервис уже обрабатывает наибольшее разрешённое число запросов.</summary>
public sealed class ParallelLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ParallelRequestCounter _counter;

    public ParallelLimitMiddleware(RequestDelegate next, ParallelRequestCounter counter)
    {
        _next = next;
        _counter = counter;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!_counter.TryEnter())
        {
            await Results.Problem(title: "Service Unavailable", statusCode: StatusCodes.Status503ServiceUnavailable)
                .ExecuteAsync(context);
            return;
        }

        try
        {
            await _next(context);
        }
        finally
        {
            _counter.Exit();
        }
    }
}
