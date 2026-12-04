namespace LinqStoreAnalytics.Models;

/// <summary>
/// Заказ покупателя.
/// </summary>
internal sealed record Order(
    int Id,
    int CustomerId,
    DateTime CreatedAt,
    IReadOnlyList<OrderItem> Items);