namespace DriverMatching.Api;

internal static partial class LogMessages
{
    [LoggerMessage(1, LogLevel.Warning, "Водитель {DriverId}: координаты ({X}, {Y}) вне карты")]
    public static partial void DriverOutsideMap(this ILogger logger, int driverId, int x, int y);

    [LoggerMessage(2, LogLevel.Warning, "Водитель {DriverId}: координаты ({X}, {Y}) заняты другим водителем")]
    public static partial void LocationOccupied(this ILogger logger, int driverId, int x, int y);

    [LoggerMessage(3, LogLevel.Warning, "Заказ {OrderId}: координаты ({X}, {Y}) вне карты")]
    public static partial void OrderOutsideMap(this ILogger logger, int orderId, int x, int y);

    [LoggerMessage(4, LogLevel.Warning, "Запрос к внешнему API случайных чисел завершился сбоем")]
    public static partial void RandomNumberApiFailed(this ILogger logger, Exception exception);

    [LoggerMessage(5, LogLevel.Warning, "Внешний API не вернул число от 1 до {Max}, номер создан средствами .NET")]
    public static partial void RandomNumberCreatedLocally(this ILogger logger, int max);
}
