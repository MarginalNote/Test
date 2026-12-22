namespace DriverMatching.Api.Services;

public interface IRandomNumberSource
{
    /// <summary>Возвращает случайное число от 1 до <paramref name="max"/> включительно.</summary>
    Task<int> GetNumberAsync(int max, CancellationToken cancellationToken);
}
