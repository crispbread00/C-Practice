namespace DelegatesOrderProcessing;

/// <summary>
/// Данные события завершения обработки заказа.
/// </summary>
internal sealed class OrderProcessedEventArgs : EventArgs
{
    /// <summary>
    /// Создает данные события.
    /// </summary>
    /// <param name="orderId">Номер заказа.</param>
    /// <param name="total">Итоговая сумма.</param>
    /// <param name="processedItemsCount">Число позиций.</param>
    /// <param name="processedAt">Время обработки.</param>
    public OrderProcessedEventArgs(
        int orderId,
        decimal total,
        int processedItemsCount,
        DateTimeOffset processedAt)
    {
        OrderId = orderId;
        Total = total;
        ProcessedItemsCount = processedItemsCount;
        ProcessedAt = processedAt;
    }

    /// <summary>
    /// Номер заказа.
    /// </summary>
    public int OrderId { get; }

    /// <summary>
    /// Итоговая сумма заказа.
    /// </summary>
    public decimal Total { get; }

    /// <summary>
    /// Количество учтенных позиций.
    /// </summary>
    public int ProcessedItemsCount { get; }

    /// <summary>
    /// Время завершения обработки.
    /// </summary>
    public DateTimeOffset ProcessedAt { get; }
}