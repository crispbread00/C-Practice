using LinqStoreAnalytics.Models;

namespace LinqStoreAnalytics.Data;

/// <summary>
/// Создает фиксированные тестовые данные.
/// </summary>
internal static class TestDataFactory
{
    /// <summary>
    /// Создает категории (последняя без товаров).
    /// </summary>
    /// <returns>Список категорий.</returns>
    public static IReadOnlyList<Category> CreateCategories()
    {
        return
        [
            new Category(1, "Электроника"),
            new Category(2, "Книги"),
            new Category(3, "Одежда"),
            new Category(4, "Спорт"),
            new Category(5, "Игрушки"),
        ];
    }

    /// <summary>
    /// Создает поставщиков (последний без товаров).
    /// </summary>
    /// <returns>Список поставщиков.</returns>
    public static IReadOnlyList<Supplier> CreateSuppliers()
    {
        return
        [
            new Supplier(1, "ТехноМир", 4.8m),
            new Supplier(2, "КнижныйДом", 4.5m),
            new Supplier(3, "ТекстильПлюс", 4.2m),
            new Supplier(4, "СпортЛайн", 4.6m),
            new Supplier(5, "ГлобалТрейд", 3.9m),
            new Supplier(6, "СтарыйСклад", 3.5m),
        ];
    }

    /// <summary>
    /// Создает товары.
    /// </summary>
    /// <returns>Список товаров.</returns>
    public static IReadOnlyList<Product> CreateProducts()
    {
        return
        [
            CreateProduct(1, "Ноутбук Pro", 1, 1, 120000m, 5),
            CreateProduct(2, "Смартфон X", 1, 1, 60000m, 12),
            CreateProduct(3, "Планшет Mini", 1, 1, 25000m, 0),
            CreateProduct(4, "Наушники Air", 1, 5, 7000m, 30),
            CreateProduct(5, "Умные часы", 1, 5, 7000m, 8),
            CreateProduct(6, "Зарядка", 1, null, 1500m, 3),
            CreateProduct(
                7, "Старая камера", 1, 1, 15000m, 4, false),
            CreateProduct(8, "Справочник C#", 2, 2, 1200m, 20),
            CreateProduct(9, "Роман Дюна", 2, 2, 800m, 15),
            CreateProduct(10, "Сборник задач", 2, 2, 800m, 2),
            CreateProduct(11, "Энциклопедия", 2, 2, 3500m, 0),
            CreateProduct(12, "Словарь", 2, 2, 800m, 40),
            CreateProduct(13, "Куртка зимняя", 3, 3, 8500m, 7),
            CreateProduct(14, "Футболка", 3, 3, 1200m, 50),
            CreateProduct(15, "Джинсы", 3, 3, 4500m, 4),
            CreateProduct(16, "Шапка", 3, 3, 1200m, 25),
            CreateProduct(17, "Шарф", 3, 3, 1200m, 5),
            CreateProduct(18, "Мяч", 4, 4, 2500m, 18),
            CreateProduct(19, "Гантели", 4, 4, 5000m, 6),
            CreateProduct(20, "Йога-коврик", 4, 4, 1800m, 9),
            CreateProduct(21, "Велосипед", 4, 4, 45000m, 2),
            CreateProduct(22, "Скакалка", 4, 4, 600m, 0),
            CreateProduct(23, "Загадка", 99, 5, 999m, 1),
        ];
    }

    /// <summary>
    /// Создает заказы со строками.
    /// </summary>
    /// <returns>Список заказов.</returns>
    public static IReadOnlyList<Order> CreateOrders()
    {
        return
        [
            new Order(
                1,
                101,
                new DateTime(2026, 1, 10),
                [
                    new OrderItem(1, 1, 120000m),
                    new OrderItem(8, 2, 1200m),
                    new OrderItem(4, 1, 7000m),
                ]),
            new Order(
                2,
                102,
                new DateTime(2026, 1, 12),
                [
                    new OrderItem(2, 1, 60000m),
                    new OrderItem(4, 2, 7000m),
                    new OrderItem(14, 3, 1200m),
                ]),
            new Order(
                3,
                101,
                new DateTime(2026, 1, 15),
                [
                    new OrderItem(8, 1, 1200m),
                    new OrderItem(9, 4, 800m),
                    new OrderItem(18, 2, 2500m),
                    new OrderItem(8, 1, 1200m),
                ]),
            new Order(
                4,
                103,
                new DateTime(2026, 1, 18),
                [
                    new OrderItem(13, 1, 8500m),
                    new OrderItem(15, 1, 4500m),
                    new OrderItem(4, 1, 6500m),
                ]),
            new Order(
                5,
                104,
                new DateTime(2026, 1, 20),
                [
                    new OrderItem(21, 1, 45000m),
                    new OrderItem(19, 2, 5000m),
                    new OrderItem(20, 1, 1800m),
                ]),
            new Order(
                6,
                102,
                new DateTime(2026, 1, 22),
                [
                    new OrderItem(5, 3, 7000m),
                    new OrderItem(8, 1, 1200m),
                    new OrderItem(16, 2, 1200m),
                ]),
            new Order(
                7,
                105,
                new DateTime(2026, 1, 25),
                [
                    new OrderItem(2, 2, 58000m),
                    new OrderItem(10, 1, 800m),
                    new OrderItem(6, 5, 1500m),
                ]),
            new Order(
                8,
                103,
                new DateTime(2026, 1, 27),
                [
                    new OrderItem(1, 1, 120000m),
                    new OrderItem(12, 3, 800m),
                    new OrderItem(18, 1, 2500m),
                ]),
            new Order(
                9,
                104,
                new DateTime(2026, 1, 28),
                [
                    new OrderItem(3, 1, 25000m),
                    new OrderItem(14, 2, 1200m),
                ]),
        ];
    }

    private static Product CreateProduct(
        int id,
        string name,
        int categoryId,
        int? supplierId,
        decimal price,
        int stockQuantity,
        bool isActive = true)
    {
        // Fixed dates keep the results reproducible.
        return new Product(
            id,
            name,
            categoryId,
            supplierId,
            price,
            stockQuantity,
            isActive,
            new DateTime(2025, 12, 1).AddDays(id));
    }
}