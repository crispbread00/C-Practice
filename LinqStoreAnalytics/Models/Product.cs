namespace LinqStoreAnalytics.Models;

/// <summary>
/// Товар каталога.
/// </summary>
internal sealed record Product(
    int Id,
    string Name,
    int CategoryId,
    int? SupplierId,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt);