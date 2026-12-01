using System.Globalization;

namespace OopProducts;

/// <summary>
/// Читает значения с консоли и проверяет формат ввода.
/// </summary>
public static class ConsoleReader
{
    /// <summary>
    /// Запрашивает строку.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введенная строка.</returns>
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);

        return Console.ReadLine() ?? string.Empty;
    }

    /// <summary>
    /// Запрашивает число с дробной частью.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введенное число.</returns>
    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal value))
            {
                return value;
            }

            Console.WriteLine("Введите число, например 99,90.");
        }
    }

    /// <summary>
    /// Запрашивает целое число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введенное целое число.</returns>
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
            {
                return value;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    /// <summary>
    /// Запрашивает дату в формате дд.ММ.гггг.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введенная дата.</returns>
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (DateTime.TryParseExact(
                input,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime value))
            {
                return value;
            }

            Console.WriteLine("Введите дату как 31.12.2026.");
        }
    }
}