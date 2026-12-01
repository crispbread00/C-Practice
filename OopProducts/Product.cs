namespace OopProducts;

/// <summary>
/// Описывает товар.
/// </summary>
public class Product
{
    private string _name = string.Empty;
    private string _manufacturer = string.Empty;
    private decimal _price;
    private int _shelfLifeDays;
    private DateTime _productionDate;

    /// <summary>
    /// Создает товар с проверкой всех значений.
    /// </summary>
    /// <param name="name">Наименование.</param>
    /// <param name="manufacturer">Производитель.</param>
    /// <param name="price">Цена.</param>
    /// <param name="shelfLifeDays">Срок годности в днях.</param>
    /// <param name="productionDate">Дата производства.</param>
    public Product(
        string name,
        string manufacturer,
        decimal price,
        int shelfLifeDays,
        DateTime productionDate)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
        ShelfLifeDays = shelfLifeDays;
        ProductionDate = productionDate;
    }

    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Наименование не может быть пустым.",
                    nameof(value));
            }

            _name = value.Trim();
        }
    }

    /// <summary>
    /// Производитель товара.
    /// </summary>
    public string Manufacturer
    {
        get => _manufacturer;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Производитель не может быть пустым.",
                    nameof(value));
            }

            _manufacturer = value.Trim();
        }
    }

    /// <summary>
    /// Цена товара.
    /// </summary>
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Цена не может быть отрицательной.");
            }

            _price = value;
        }
    }

    /// <summary>
    /// Срок годности в днях.
    /// </summary>
    public int ShelfLifeDays
    {
        get => _shelfLifeDays;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Срок годности должен быть больше 0 дней.");
            }

            _shelfLifeDays = value;
        }
    }

    /// <summary>
    /// Дата производства.
    /// </summary>
    public DateTime ProductionDate
    {
        get => _productionDate;
        set
        {
            if (value.Date > DateTime.Today)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Дата производства в будущем недопустима.");
            }

            _productionDate = value.Date;
        }
    }

    /// <summary>
    /// Дата окончания срока годности.
    /// </summary>
    public DateTime ExpirationDate =>
        ProductionDate.AddDays(ShelfLifeDays);

    /// <summary>
    /// Показывает, истек ли срок годности.
    /// </summary>
    public bool IsExpired => DateTime.Today > ExpirationDate;

    /// <summary>
    /// Возвращает полную информацию о товаре.
    /// </summary>
    /// <returns>Строка с описанием товара.</returns>
    public override string ToString()
    {
        return $"""
            Наименование: {Name}
            Производитель: {Manufacturer}
            Цена: {Price:F2} руб.
            Срок годности: {ShelfLifeDays} дн.
            Дата производства: {ProductionDate:dd.MM.yyyy}
            Годен до: {ExpirationDate:dd.MM.yyyy}
            Статус: {(IsExpired ? "просрочен" : "годен")}
            """;
    }
}