using LinqStoreAnalytics.Models;

namespace LinqStoreAnalytics.Services;

/// <summary>
/// Демонстрирует отложенное выполнение и AsQueryable.
/// </summary>
internal static class LinqDemonstrations
{
    /// <summary>
    /// Показывает разницу между запросом и снимком.
    /// </summary>
    public static void ShowDeferredExecution()
    {
        var numbers = new List<int> { 1, 2, 3 };

        // Запрос только описан: элементы пока не обработаны.
        IEnumerable<int> deferred = numbers.Where(
            number => number > 1);

        // ToList() делает снимок: дальнейшие изменения
        // источника в него уже не попадут.
        List<int> snapshot = deferred.ToList();

        numbers.Add(4);

        // Count() запускает запрос заново и видит число 4.
        int deferredCount = deferred.Count();

        Console.WriteLine($"Отложенный запрос: {deferredCount}");
        Console.WriteLine($"Снимок (ToList): {snapshot.Count}");
    }

    /// <summary>
    /// Показывает, что AsQueryable не создает SQL.
    /// </summary>
    /// <param name="products">Товары в памяти.</param>
    public static void ShowQueryableAndEnumerable(
        IEnumerable<Product> products)
    {
        ArgumentNullException.ThrowIfNull(products);

        // AsQueryable() не создает SQL и не переносит
        // вычисления в базу: данные остаются в памяти, а
        // провайдер EnumerableQuery выполняет выражение
        // через LINQ to Objects. Нужен в редких случаях,
        // когда API принимает именно IQueryable.
        // Для IQueryable лямбда хранится как дерево
        // выражения, для IEnumerable как делегат Func.
        IQueryable<Product> queryable = products.AsQueryable();

        string providerName = queryable.Provider.GetType().Name;

        Console.WriteLine($"Провайдер: {providerName}");

        // AsEnumerable() - граница: операторы после него
        // выполняются в приложении, а не переводятся
        // провайдером. Ставить его нужно как можно позже,
        // после сокращения набора данных. Сам вызов данные
        // не загружает: работа начнется при перечислении.
        IEnumerable<Product> local = queryable
            .Where(product => product.Price > 10_000m)
            .AsEnumerable()
            .Where(product => product.Name.Length > 10);

        int localCount = local.Count();

        Console.WriteLine($"После AsEnumerable: {localCount}");
    }
}