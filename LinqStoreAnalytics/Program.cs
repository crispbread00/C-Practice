using System.Text;
using LinqStoreAnalytics.Data;
using LinqStoreAnalytics.Models;
using LinqStoreAnalytics.Services;

Console.OutputEncoding = Encoding.UTF8;

IReadOnlyList<Category> categories =
    TestDataFactory.CreateCategories();
IReadOnlyList<Supplier> suppliers =
    TestDataFactory.CreateSuppliers();
IReadOnlyList<Product> products =
    TestDataFactory.CreateProducts();
IReadOnlyList<Order> orders = TestDataFactory.CreateOrders();

StoreAnalyticsReport defaultReport =
    StoreAnalyticsService.BuildReport(
        categories,
        suppliers,
        products,
        orders,
        minPrice: null,
        maxPrice: null,
        categoryId: null,
        searchText: null,
        pageNumber: 1,
        pageSize: 5);

PrintReport("Отчет: страница 1 по 5", defaultReport);

StoreAnalyticsReport filteredReport =
    StoreAnalyticsService.BuildReport(
        categories,
        suppliers,
        products,
        orders,
        minPrice: 5000m,
        maxPrice: null,
        categoryId: 1,
        searchText: "а",
        pageNumber: 1,
        pageSize: 3);

PrintCatalog(
    "Каталог: электроника от 5000, поиск 'а'",
    filteredReport);

Console.WriteLine();
Console.WriteLine("=== Ценовые диапазоны (шаг 500) ===");

List<PriceRangeGroup> ranges =
    StoreAnalyticsService.GroupByPriceRange(
        categories,
        products);

foreach (PriceRangeGroup range in ranges)
{
    Console.WriteLine(
        $"  {range.CategoryName}: от {range.LowerBound:N0}, "
        + $"товаров {range.ProductCount}");
}

Console.WriteLine();
Console.WriteLine("=== Проверки Any/All/First/Single ===");

StoreChecks checks = StoreAnalyticsService.RunChecks(
    categories,
    products,
    1);

Console.WriteLine(
    "Есть товары с остатком 0: "
    + $"{checks.HasOutOfStockProducts}");
Console.WriteLine(
    "Все цены неотрицательны: "
    + $"{checks.AllPricesNonNegative}");
Console.WriteLine(
    "Первый дороже 100000: "
    + $"{checks.FirstExpensiveProductName ?? "нет"}");
Console.WriteLine(
    $"Категория с Id = 1: {checks.CategoryName}");

Console.WriteLine();
Console.WriteLine("=== Отложенное выполнение ===");
LinqDemonstrations.ShowDeferredExecution();

Console.WriteLine();
Console.WriteLine("=== AsQueryable и AsEnumerable ===");
LinqDemonstrations.ShowQueryableAndEnumerable(products);

Console.WriteLine();
Console.WriteLine("=== Некорректные аргументы ===");

try
{
    StoreAnalyticsService.BuildReport(
        categories,
        suppliers,
        products,
        orders,
        minPrice: null,
        maxPrice: null,
        categoryId: null,
        searchText: null,
        pageNumber: 0,
        pageSize: 5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Ошибка: {ex.ParamName}");
}

static void PrintReport(
    string title,
    StoreAnalyticsReport report)
{
    Console.WriteLine($"=== {title} ===");
    Console.WriteLine(
        $"Товаров всего: {report.TotalProducts}");
    Console.WriteLine($"Активных: {report.ActiveProducts}");
    Console.WriteLine(
        $"Нет в наличии: {report.OutOfStockProducts}");
    Console.WriteLine(
        $"Стоимость запасов: {report.TotalStockValue:N2}");
    Console.WriteLine(
        "Средняя цена активных: "
        + FormatPrice(report.AverageActiveProductPrice));

    PrintCatalog("Страница каталога", report);

    Console.WriteLine("Категории:");

    foreach (CategoryStockReport row in report.Categories)
    {
        Console.WriteLine(
            $"  {row.CategoryName}: "
            + $"товаров {row.ProductCount}, "
            + $"активных {row.ActiveProductCount}, "
            + $"остаток {row.TotalStockQuantity}, "
            + $"запасы {row.TotalStockValue:N2}, "
            + $"цены {FormatPrice(row.MinPrice)}.."
            + $"{FormatPrice(row.MaxPrice)}, "
            + $"средняя {FormatPrice(row.AveragePrice)}");
    }

    Console.WriteLine("Топ продаж:");

    foreach (ProductSalesReport sale
        in report.TopSellingProducts)
    {
        Console.WriteLine(
            $"  {sale.ProductName}: "
            + $"выручка {sale.Revenue:N2}, "
            + $"штук {sale.TotalQuantity}, "
            + $"заказов {sale.OrdersCount}");
    }
}

static void PrintCatalog(
    string title,
    StoreAnalyticsReport report)
{
    Console.WriteLine($"--- {title} ---");

    foreach (ProductCatalogItem item in report.CatalogPage)
    {
        Console.WriteLine(
            $"  #{item.Id} {item.Name} | "
            + $"{item.CategoryName} | {item.SupplierName}");
        Console.WriteLine(
            $"     {item.Price:N2} -> "
            + $"{item.PriceWithTax:N2} | {item.StockStatus}");
    }
}

static string FormatPrice(decimal? price)
{
    return price?.ToString("N2") ?? "нет";
}