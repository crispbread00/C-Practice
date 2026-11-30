namespace DataTypesTask02;

/// <summary>
/// Выводит ромб из символов X.
/// </summary>
public static class DiamondPrinter
{
    /// <summary>
    /// Выводит на экран ромб с пустым центром.
    /// </summary>
    /// <param name="size">Длина диагонали (нечетное).</param>
    public static void PrintDiamond(int size)
    {
        if ((size <= 0) || ((size % 2) == 0))
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                "Размер должен быть нечетным и больше 0.");
        }

        int center = size / 2;

        for (var row = 0; row < size; row++)
        {
            int offset = Math.Abs(row - center);
            var line = new char[size];

            Array.Fill(line, ' ');
            line[offset] = 'X';
            line[size - 1 - offset] = 'X';

            Console.WriteLine(new string(line));
        }
    }
}