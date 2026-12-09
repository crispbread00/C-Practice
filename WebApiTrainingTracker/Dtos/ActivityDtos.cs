using System.ComponentModel.DataAnnotations;
using WebApiTrainingTracker.Rules;

namespace WebApiTrainingTracker.Dtos;

/// <summary>
/// Данные для создания или изменения активности.
/// </summary>
public sealed class ActivityRequest
{
    /// <summary>
    /// Дата активности (гггг-мм-дд).
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Количество минут (от 1 до 1440).
    /// </summary>
    [Range(1, ActivityRules.MaxMinutesPerDay)]
    public int Minutes { get; set; }

    /// <summary>
    /// Примечания (одна строка).
    /// </summary>
    [StringLength(TextRules.NotesMaxLength)]
    [SingleLine]
    public string? Notes { get; set; }

    /// <summary>
    /// Идентификатор упражнения.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int ExerciseId { get; set; }
}

/// <summary>
/// Выполненная активность.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Date">Дата.</param>
/// <param name="Minutes">Минуты.</param>
/// <param name="Notes">Примечания.</param>
/// <param name="ExerciseId">Идентификатор упражнения.</param>
/// <param name="ExerciseName">Название упражнения.</param>
public sealed record ActivityResponse(
    int Id,
    DateOnly Date,
    int Minutes,
    string Notes,
    int ExerciseId,
    string ExerciseName);

/// <summary>
/// Итог за день со стикером.
/// </summary>
/// <param name="Date">Дата.</param>
/// <param name="TotalMinutes">Сумма минут за день.</param>
/// <param name="Sticker">Цвет стикера.</param>
/// <param name="Description">Пояснение к стикеру.</param>
public sealed record DaySummaryResponse(
    DateOnly Date,
    int TotalMinutes,
    StickerColor Sticker,
    string Description);