namespace LinqStoreAnalytics.Models;

/// <summary>
/// Строка каталога товаров.
/// </summary>
internal sealed record ProductCatalogItem(
    int Id,
    string Name,
    string CategoryName,
    string SupplierName,
    decimal Price,
    decimal PriceWithTax,
    string StockStatus,
    bool IsActive);

/// <summary>
/// Отчет по запасам категории.
/// </summary>
internal sealed record CategoryStockReport(
    string CategoryName,
    int ProductCount,
    int ActiveProductCount,
    int InStockProductCount,
    int TotalStockQuantity,
    decimal TotalStockValue,
    decimal? AveragePrice,
    decimal? MinPrice,
    decimal? MaxPrice);

/// <summary>
/// Отчет по продажам товара.
/// </summary>
internal sealed record ProductSalesReport(
    int ProductId,
    string ProductName,
    int TotalQuantity,
    int OrdersCount,
    decimal Revenue);

/// <summary>
/// Итоговый отчет аналитики магазина.
/// </summary>
internal sealed record StoreAnalyticsReport(
    int TotalProducts,
    int ActiveProducts,
    int OutOfStockProducts,
    decimal TotalStockValue,
    decimal? AverageActiveProductPrice,
    IReadOnlyList<ProductCatalogItem> CatalogPage,
    IReadOnlyList<CategoryStockReport> Categories,
    IReadOnlyList<ProductSalesReport> TopSellingProducts);

/// <summary>
/// Группа товаров категории в ценовом диапазоне.
/// </summary>
internal sealed record PriceRangeGroup(
    string CategoryName,
    decimal LowerBound,
    int ProductCount);

/// <summary>
/// Результаты проверок Any, All, FirstOrDefault, Single.
/// </summary>
internal sealed record StoreChecks(
    bool HasOutOfStockProducts,
    bool AllPricesNonNegative,
    string? FirstExpensiveProductName,
    string CategoryName);