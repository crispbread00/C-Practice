using System.Text;
using OopProducts;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Product? product = null;

while (product is null)
{
    try
    {
        string name = ConsoleReader.ReadString(
            "Наименование: ");
        string manufacturer = ConsoleReader.ReadString(
            "Производитель: ");
        decimal price = ConsoleReader.ReadDecimal(
            "Цена (руб.): ");
        int shelfLifeDays = ConsoleReader.ReadInt(
            "Срок годности (дней): ");
        DateTime productionDate = ConsoleReader.ReadDate(
            "Дата производства (дд.мм.гггг): ");

        product = new Product(
            name,
            manufacturer,
            price,
            shelfLifeDays,
            productionDate);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
        Console.WriteLine("Введите данные заново.");
        Console.WriteLine();
    }
}

Console.WriteLine();
Console.WriteLine(product);