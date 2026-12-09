namespace WebApiTrainingTracker.Models;

/// <summary>
/// Выполненная активность (факт тренировки).
/// </summary>
public sealed class TrainingActivity
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Дата активности (без времени).
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Количество минут.
    /// </summary>
    public int Minutes { get; set; }

    /// <summary>
    /// Примечания.
    /// </summary>
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор упражнения.
    /// </summary>
    public int ExerciseId { get; set; }

    /// <summary>
    /// Упражнение.
    /// </summary>
    public Exercise? Exercise { get; set; }
}