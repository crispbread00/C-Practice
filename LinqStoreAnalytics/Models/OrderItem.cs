namespace LinqStoreAnalytics.Models;

/// <summary>
/// Строка заказа.
/// </summary>
internal sealed record OrderItem(
    int ProductId,
    int Quantity,
    decimal UnitPrice);