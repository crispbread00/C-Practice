namespace DelegatesOrderProcessing;

/// <summary>
/// Обрабатывает заказы и уведомляет обработчики события.
/// </summary>
internal sealed class OrderProcessor
{
    /// <summary>
    /// Возникает после успешной обработки заказа.
    /// </summary>
    public event EventHandler<OrderProcessedEventArgs>?
        OrderProcessed;

    /// <summary>
    /// Обрабатывает заказ и возвращает итоговую сумму.
    /// </summary>
    /// <param name="orderId">Номер заказа.</param>
    /// <param name="items">Позиции заказа.</param>
    /// <param name="shouldProcess">Допуск позиции.</param>
    /// <param name="transformPrice">Изменение цены.</param>
    /// <param name="calculateItemTotal">Расчет позиции.</param>
    /// <param name="log">Журнал (необязательно).</param>
    /// <returns>Итоговая стоимость заказа.</returns>
    public decimal Process(
        int orderId,
        IEnumerable<OrderItem> items,
        Predicate<OrderItem> shouldProcess,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal,
        Action<string>? log = null)
    {
        if (orderId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(orderId),
                "Номер заказа должен быть положительным.");
        }

        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(shouldProcess);
        ArgumentNullException.ThrowIfNull(transformPrice);
        ArgumentNullException.ThrowIfNull(calculateItemTotal);

        log?.Invoke($"Заказ {orderId}: обработка начата.");

        decimal total = 0m;
        int processedCount = 0;

        foreach (OrderItem item in items)
        {
            ValidateItem(item);

            if (!shouldProcess(item))
            {
                log?.Invoke(
                    $"Позиция '{item.Name}' исключена.");

                continue;
            }

            decimal price = transformPrice(item.Price);

            log?.Invoke(
                $"'{item.Name}': цена {item.Price:F2} "
                + $"-> {price:F2}.");

            decimal itemTotal = calculateItemTotal(item, price);

            log?.Invoke(
                $"'{item.Name}': стоимость {itemTotal:F2}.");

            total += itemTotal;
            processedCount++;
        }

        log?.Invoke(
            $"Заказ {orderId}: обработка завершена, "
            + $"итого {total:F2}.");

        OnOrderProcessed(
            new OrderProcessedEventArgs(
                orderId,
                total,
                processedCount,
                DateTimeOffset.Now));

        return total;
    }

    private static void ValidateItem(OrderItem item)
    {
        if (item is null)
        {
            throw new ArgumentException(
                "Заказ содержит пустую позицию.",
                nameof(item));
        }

        if (item.Price < 0)
        {
            throw new ArgumentException(
                $"Цена товара '{item.Name}' отрицательна.",
                nameof(item));
        }

        if (item.Quantity <= 0)
        {
            throw new ArgumentException(
                $"Количество '{item.Name}' должно быть > 0.",
                nameof(item));
        }
    }

    private void OnOrderProcessed(OrderProcessedEventArgs e)
    {
        EventHandler<OrderProcessedEventArgs>? handlers =
            OrderProcessed;

        if (handlers is null)
        {
            return;
        }

        var errors = new List<Exception>();

        foreach (EventHandler<OrderProcessedEventArgs> handler
            in handlers.GetInvocationList())
        {
            try
            {
                handler(this, e);
            }
            catch (Exception ex)
                when (ex is not OutOfMemoryException)
            {
                errors.Add(ex);
            }
        }

        if (errors.Count > 0)
        {
            throw new AggregateException(
                "Ошибки в обработчиках события.",
                errors);
        }
    }
}