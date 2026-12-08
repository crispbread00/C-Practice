namespace DatabaseCrudUtility;

/// <summary>
/// Чтение и проверка ввода с консоли.
/// </summary>
internal static class ConsoleInput
{
    /// <summary>
    /// Запрашивает строку.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введенная строка без пробелов.</returns>
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);

        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    /// <summary>
    /// Запрашивает непустую строку ограниченной длины.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="maxLength">Максимальная длина.</param>
    /// <returns>Введенная строка.</returns>
    public static string ReadRequired(
    string prompt,
    int maxLength)
    {
        while (true)
        {
            string text = ReadLine(prompt);

            if ((text.Length > 0) && (text.Length <= maxLength))
            {
                return text;
            }

            Console.WriteLine(
                $"Введите значение до {maxLength} символов.");
        }
    }

    /// <summary>
    /// Запрашивает почту.
    /// </summary>
    /// <param name="maxLength">Максимальная длина.</param>
    /// <returns>Введенная почта.</returns>
    public static string ReadEmail(int maxLength)
    {
        while (true)
        {
            string text = ReadRequired("Почта: ", maxLength);

            if (text.Contains('@'))
            {
                return text;
            }

            Console.WriteLine("Нужен символ @ в почте.");
        }
    }

    /// <summary>
    /// Запрашивает целое число.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введенное число.</returns>
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);

            if (int.TryParse(text, out int value))
            {
                return value;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    /// <summary>
    /// Запрашивает ответ да или нет.
    /// </summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>True для ответа "д".</returns>
    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt).ToLowerInvariant();

            if (text == "д")
            {
                return true;
            }

            if (text == "н")
            {
                return false;
            }

            Console.WriteLine("Введите д или н.");
        }
    }
}