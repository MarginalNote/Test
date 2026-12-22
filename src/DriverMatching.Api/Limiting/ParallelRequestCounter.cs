using DriverMatching.Api.Settings;
using Microsoft.Extensions.Options;

namespace DriverMatching.Api.Limiting;

/// <summary>Потокобезопасно: счётчик меняется только атомарными операциями и не превышает лимит.</summary>
public sealed class ParallelRequestCounter
{
    private readonly int _limit;
    private int _current;

    public ParallelRequestCounter(IOptions<ServiceSettings> settings)
    {
        _limit = settings.Value.ParallelLimit;
    }

    public int Current => Volatile.Read(ref _current);

    /// <summary>Занимает место для запроса; если лимит исчерпан, сразу возвращает false.</summary>
    public bool TryEnter()
    {
        var current = Volatile.Read(ref _current);
        while (current < _limit)
        {
            var actual = Interlocked.CompareExchange(ref _current, current + 1, current);
            if (actual == current)
            {
                return true;
            }

            current = actual;
        }

        return false;
    }

    public void Exit()
    {
        Interlocked.Decrement(ref _current);
    }
}
