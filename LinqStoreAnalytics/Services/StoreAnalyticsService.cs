using LinqStoreAnalytics.Models;

namespace LinqStoreAnalytics.Services;

/// <summary>
/// Формирует аналитику интернет-магазина средствами LINQ.
/// </summary>
internal static class StoreAnalyticsService
{
    private const decimal TaxRate = 1.2m;
    private const decimal RangeStep = 500m;
    private const int LowStockLimit = 5;
    private const int TopSalesCount = 5;
    private const string NoSupplier = "Не указан";
    private const string UnknownCategory =
        "Неизвестная категория";

    /// <summary>
    /// Строит итоговый отчет магазина.
    /// </summary>
    /// <param name="categories">Категории.</param>
    /// <param name="suppliers">Поставщики.</param>
    /// <param name="products">Товары.</param>
    /// <param name="orders">Заказы.</param>
    /// <param name="minPrice">Минимальная цена.</param>
    /// <param name="maxPrice">Максимальная цена.</param>
    /// <param name="categoryId">Категория каталога.</param>
    /// <param name="searchText">Текст поиска.</param>
    /// <param name="pageNumber">Номер страницы (с 1).</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <returns>Отчет аналитики.</returns>
    public static StoreAnalyticsReport BuildReport(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        IEnumerable<Order> orders,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText,
        int pageNumber,
        int pageSize)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(orders);

        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber),
                "Номер страницы должен быть не меньше 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize),
                "Размер страницы должен быть не меньше 1.");
        }

        if (minPrice > maxPrice)
        {
            throw new ArgumentException(
                "Минимальная цена больше максимальной.",
                nameof(minPrice));
        }

        // Источники перечисляются много раз, поэтому один
        // раз фиксируем их в массивах (снимок данных).
        Category[] categoryArray = categories.ToArray();
        Supplier[] supplierArray = suppliers.ToArray();
        Product[] productArray = products.ToArray();
        Order[] orderArray = orders.ToArray();

        ValidateProducts(productArray);
        ValidateOrders(orderArray);

        IEnumerable<Product> filteredProducts = productArray;

        // Динамическая фильтрация: запрос только собирается.
        filteredProducts = filteredProducts.Where(
            product => product.IsActive);

        if (minPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(
                product => product.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filteredProducts = filteredProducts.Where(
                product => product.Price <= maxPrice.Value);
        }

        if (categoryId.HasValue)
        {
            filteredProducts = filteredProducts.Where(
                product =>
                    product.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string search = searchText.Trim();

            filteredProducts = filteredProducts.Where(
                product => product.Name.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase));
        }

        filteredProducts = filteredProducts.Where(
            product => product.StockQuantity > 0);

        // Query syntax: два левых соединения (категории и
        // поставщики) через join ... into и DefaultIfEmpty.
        IEnumerable<ProductCatalogItem> catalogQuery =
            from product in filteredProducts
            join category in categoryArray
                on product.CategoryId equals category.Id
                into categoryGroup
            from category in categoryGroup.DefaultIfEmpty()
            join supplier in supplierArray
                on product.SupplierId equals (int?)supplier.Id
                into supplierGroup
            from supplier in supplierGroup.DefaultIfEmpty()
            select new ProductCatalogItem(
                product.Id,
                product.Name,
                category?.Name ?? UnknownCategory,
                supplier?.Name ?? NoSupplier,
                product.Price,
                CalculatePriceWithTax(product.Price),
                GetStockStatus(product.StockQuantity),
                product.IsActive);

        // Смещение считаем в long, чтобы избежать переполнения.
        long offset = (long)(pageNumber - 1) * pageSize;
        int skip = (int)Math.Min(offset, int.MaxValue);

        // OrderBy обязателен перед Skip и Take: без явного
        // порядка понятия "страница N" не существует, и
        // товары могут повторяться или теряться.
        // ThenBy по Id нужен при равных ценах и названиях:
        // он делает порядок однозначным.
        // ToList() до фильтров, сортировки и пагинации
        // создал бы лишнюю копию всех данных, а запрос
        // ниже материализует только одну страницу.
        List<ProductCatalogItem> catalogPage = catalogQuery
            .OrderBy(item => item.Price)
            .ThenBy(item => item.Name)
            .ThenBy(item => item.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToList();

        // GroupJoin оставляет в результате пустые категории.
        List<CategoryStockReport> categoryReports =
            categoryArray
                .GroupJoin(
                    productArray,
                    category => category.Id,
                    product => product.CategoryId,
                    (category, categoryProducts) =>
                        BuildCategoryReport(
                            category,
                            categoryProducts))
                .OrderBy(report => report.CategoryName)
                .ToList();

        List<ProductSalesReport> topSelling = BuildTopSelling(
            orderArray,
            productArray);

        // Any: есть ли товары с остатком 0.
        // Результат на тестовых данных: true (id 3, 11, 22).
        bool hasOutOfStock = productArray.Any(
            product => product.StockQuantity == 0);

        int outOfStock = hasOutOfStock
            ? productArray.Count(
                product => product.StockQuantity == 0)
            : 0;

        decimal stockValue = productArray.Sum(
            product => product.Price * product.StockQuantity);

        // Средняя цена активных: null, если активных нет.
        decimal? averageActive = productArray
            .Where(product => product.IsActive)
            .Select(product => (decimal?)product.Price)
            .Average();

        return new StoreAnalyticsReport(
            productArray.Length,
            productArray.Count(product => product.IsActive),
            outOfStock,
            stockValue,
            averageActive,
            catalogPage,
            categoryReports,
            topSelling);
    }

    /// <summary>
    /// Группирует товары по категории и ценовому диапазону.
    /// </summary>
    /// <param name="categories">Категории.</param>
    /// <param name="products">Товары.</param>
    /// <returns>Группы по составному ключу.</returns>
    public static List<PriceRangeGroup> GroupByPriceRange(
        IEnumerable<Category> categories,
        IEnumerable<Product> products)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(products);

        // Внутренний Join: товары с неизвестной категорией
        // в эту группировку не попадают.
        return products
            .Join(
                categories,
                product => product.CategoryId,
                category => category.Id,
                (product, category) => new
                {
                    CategoryName = category.Name,
                    product.Price,
                })
            .GroupBy(item => new
            {
                item.CategoryName,
                LowerBound = GetRangeLowerBound(item.Price),
            })
            .OrderBy(group => group.Key.CategoryName)
            .ThenBy(group => group.Key.LowerBound)
            .Select(group => new PriceRangeGroup(
                group.Key.CategoryName,
                group.Key.LowerBound,
                group.Count()))
            .ToList();
    }

    /// <summary>
    /// Выполняет проверки Any, All, FirstOrDefault и Single.
    /// </summary>
    /// <param name="categories">Категории.</param>
    /// <param name="products">Товары.</param>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <returns>Результаты проверок.</returns>
    public static StoreChecks RunChecks(
        IEnumerable<Category> categories,
        IEnumerable<Product> products,
        int categoryId)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(products);

        Product[] productArray = products.ToArray();

        // Any: есть ли товары с нулевым остатком.
        // Результат на тестовых данных: true.
        bool hasOutOfStock = productArray.Any(
            product => product.StockQuantity == 0);

        // All: цены всех товаров неотрицательны.
        // Результат на тестовых данных: true.
        bool allPricesValid = productArray.All(
            product => product.Price >= 0);

        // FirstOrDefault: первый товар дороже 100000.
        // Результат: "Ноутбук Pro"; null, если такого нет.
        Product? expensive = productArray.FirstOrDefault(
            product => product.Price > 100_000m);

        // Single: категория по уникальному Id (для Id = 1).
        // Результат: "Электроника". Если Id нет или он
        // не уникален, будет InvalidOperationException.
        Category category = categories.Single(
            item => item.Id == categoryId);

        return new StoreChecks(
            hasOutOfStock,
            allPricesValid,
            expensive?.Name,
            category.Name);
    }

    private static CategoryStockReport BuildCategoryReport(
        Category category,
        IEnumerable<Product> categoryProducts)
    {
        // Для пустой категории Count и Sum дают 0, а
        // Average, Min и Max над decimal? дают null.
        return new CategoryStockReport(
            category.Name,
            categoryProducts.Count(),
            categoryProducts.Count(
                product => product.IsActive),
            categoryProducts.Count(
                product => product.StockQuantity > 0),
            categoryProducts.Sum(
                product => product.StockQuantity),
            categoryProducts.Sum(
                product => product.Price
                    * product.StockQuantity),
            categoryProducts
                .Select(product => (decimal?)product.Price)
                .Average(),
            categoryProducts
                .Select(product => (decimal?)product.Price)
                .Min(),
            categoryProducts
                .Select(product => (decimal?)product.Price)
                .Max());
    }

    private static List<ProductSalesReport> BuildTopSelling(
        Order[] orders,
        Product[] products)
    {
        // SelectMany вместо Select: Select вернул бы набор
        // списков строк (по одному на заказ), а SelectMany
        // разворачивает их в одну плоскую последовательность.
        var salesLines = orders.SelectMany(
            order => order.Items,
            (order, item) => new
            {
                OrderId = order.Id,
                OrderDate = order.CreatedAt,
                item.ProductId,
                item.Quantity,
                item.UnitPrice,
                LineTotal = item.Quantity * item.UnitPrice,
            });

        // Обычный Join внутренний: товар без строк заказов
        // не имеет пары и не попадает в рейтинг.
        // Distinct нужен, потому что товар может быть в
        // заказе несколькими строками: без него считались
        // бы строки, а не уникальные заказы.
        return salesLines
            .Join(
                products,
                line => line.ProductId,
                product => product.Id,
                (line, product) => new
                {
                    product.Id,
                    product.Name,
                    line.OrderId,
                    line.Quantity,
                    line.LineTotal,
                })
            .GroupBy(sale => new { sale.Id, sale.Name })
            .Select(group => new ProductSalesReport(
                group.Key.Id,
                group.Key.Name,
                group.Sum(sale => sale.Quantity),
                group
                    .Select(sale => sale.OrderId)
                    .Distinct()
                    .Count(),
                group.Sum(sale => sale.LineTotal)))
            .OrderByDescending(report => report.Revenue)
            .ThenByDescending(report => report.TotalQuantity)
            .ThenBy(report => report.ProductName)
            .ThenBy(report => report.ProductId)
            .Take(TopSalesCount)
            .ToList();
    }

    private static void ValidateProducts(Product[] products)
    {
        Product? invalid = products.FirstOrDefault(
            product => (product.Price < 0)
                || (product.StockQuantity < 0));

        if (invalid is not null)
        {
            throw new ArgumentException(
                $"Товар {invalid.Id} '{invalid.Name}' имеет "
                + "отрицательную цену или остаток.",
                nameof(products));
        }
    }

    private static void ValidateOrders(Order[] orders)
    {
        Order? invalid = orders.FirstOrDefault(
            order => order.Items.Any(IsInvalidItem));

        if (invalid is not null)
        {
            throw new ArgumentException(
                $"Заказ {invalid.Id} содержит строку с "
                + "неверным количеством или ценой.",
                nameof(orders));
        }
    }

    private static bool IsInvalidItem(OrderItem item)
    {
        return (item.Quantity <= 0) || (item.UnitPrice < 0);
    }

    private static decimal CalculatePriceWithTax(decimal price)
    {
        return decimal.Round(
            price * TaxRate,
            2,
            MidpointRounding.AwayFromZero);
    }

    private static decimal GetRangeLowerBound(decimal price)
    {
        return decimal.Floor(price / RangeStep) * RangeStep;
    }

    private static string GetStockStatus(int stockQuantity)
    {
        if (stockQuantity == 0)
        {
            return "Нет в наличии";
        }

        return (stockQuantity <= LowStockLimit)
            ? "Мало осталось"
            : "В наличии";
    }
}