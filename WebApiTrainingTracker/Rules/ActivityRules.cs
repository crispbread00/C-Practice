namespace WebApiTrainingTracker.Rules;

/// <summary>
/// Числовые правила для активностей.
/// </summary>
public static class ActivityRules
{
    /// <summary>
    /// Максимум минут за один день (24 часа).
    /// </summary>
    public const int MaxMinutesPerDay = 1440;

    /// <summary>
    /// Ниже этого значения активность низкая.
    /// </summary>
    public const int LowMinutes = 30;

    /// <summary>
    /// Выше этого значения активность высокая.
    /// </summary>
    public const int HighMinutes = 90;

    /// <summary>
    /// Минимальный допустимый год даты.
    /// </summary>
    public const int MinYear = 1900;

    /// <summary>
    /// Максимальный допустимый год даты.
    /// </summary>
    public const int MaxYear = 2100;
}