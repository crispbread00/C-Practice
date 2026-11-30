using System.Globalization;
using System.Text;

namespace DataTypesTask01;

/// <summary>
/// Выполняет расчет сложных процентов.
/// </summary>
public static class CompoundInterestCalculator
{
    /// <summary>
    /// Формирует строку с накоплениями по каждому году.
    /// </summary>
    /// <param name="initialDeposit">Начальный вклад.</param>
    /// <param name="years">Количество лет.</param>
    /// <param name="interestRate">Годовая процентная ставка.</param>
    /// <returns>Строка с суммой накоплений по годам.</returns>
    public static string CalculateCompoundInterest(
        decimal initialDeposit,
        int years,
        decimal interestRate)
    {
        if (initialDeposit <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(initialDeposit),
                "Начальный вклад должен быть положительным.");
        }

        if (years <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(years),
                "Количество лет должно быть положительным.");
        }

        if (interestRate <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(interestRate),
                "Процентная ставка должна быть положительной.");
        }

        var result = new StringBuilder();
        var balance = initialDeposit;
        var growthFactor = 1 + (interestRate / 100m);

        for (var year = 1; year <= years; year++)
        {
            balance *= growthFactor;

            if (year > 1)
            {
                result.AppendLine();
            }

            var roundedBalance = Math.Round(balance, 2);
            var formattedBalance = roundedBalance.ToString(
                "F2",
                CultureInfo.InvariantCulture);

            result.Append($"Год {year}: {formattedBalance} руб.");
        }

        return result.ToString();
    }
}