using System.Text.Json.Serialization;

namespace WebApiTrainingTracker.Rules;

/// <summary>
/// Цвет стикера дня.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StickerColor
{
    /// <summary>
    /// Желтый: активность низкая.
    /// </summary>
    Yellow,

    /// <summary>
    /// Зеленый: активность в норме.
    /// </summary>
    Green,

    /// <summary>
    /// Красный: активность высокая.
    /// </summary>
    Red,
}

/// <summary>
/// Определяет стикер дня по сумме минут.
/// </summary>
public static class DaySticker
{
    /// <summary>
    /// Возвращает цвет стикера.
    /// </summary>
    /// <param name="totalMinutes">Сумма минут за день.</param>
    /// <returns>Цвет стикера.</returns>
    public static StickerColor GetColor(int totalMinutes)
    {
        if (totalMinutes < ActivityRules.LowMinutes)
        {
            return StickerColor.Yellow;
        }

        if (totalMinutes > ActivityRules.HighMinutes)
        {
            return StickerColor.Red;
        }

        return StickerColor.Green;
    }

    /// <summary>
    /// Возвращает текстовое пояснение к стикеру.
    /// </summary>
    /// <param name="color">Цвет стикера.</param>
    /// <returns>Пояснение.</returns>
    public static string GetDescription(StickerColor color)
    {
        return color switch
        {
            StickerColor.Yellow => "Активность низкая.",
            StickerColor.Green => "Активность в норме.",
            _ => "Активность высокая, возможно переутомление.",
        };
    }
}