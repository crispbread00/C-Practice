namespace DelegatesOrderProcessing;

/// <summary>
/// Товарная позиция заказа.
/// </summary>
internal sealed class OrderItem
{
    /// <summary>
    /// Создает товарную позицию.
    /// </summary>
    /// <param name="name">Наименование.</param>
    /// <param name="price">Цена за единицу.</param>
    /// <param name="quantity">Количество.</param>
    public OrderItem(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Цена за единицу.
    /// </summary>
    public decimal Price { get; }

    /// <summary>
    /// Количество единиц.
    /// </summary>
    public int Quantity { get; }
}