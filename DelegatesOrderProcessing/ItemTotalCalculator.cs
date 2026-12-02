namespace DelegatesOrderProcessing;

/// <summary>
/// Рассчитывает итоговую стоимость одной позиции.
/// </summary>
/// <param name="item">Исходная позиция.</param>
/// <param name="transformedUnitPrice">Новая цена.</param>
/// <returns>Стоимость позиции.</returns>
internal delegate decimal ItemTotalCalculator(
    OrderItem item,
    decimal transformedUnitPrice);