namespace LinqStoreAnalytics.Models;

/// <summary>
/// Поставщик товаров.
/// </summary>
internal sealed record Supplier(
    int Id,
    string Name,
    decimal Rating);