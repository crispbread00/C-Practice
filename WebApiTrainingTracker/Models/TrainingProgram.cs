namespace WebApiTrainingTracker.Models;

/// <summary>
/// Тренировочная программа.
/// </summary>
public sealed class TrainingProgram
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название программы.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Тип программы (например, Силовая).
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Используется ли программа сейчас.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Упражнения программы.
    /// </summary>
    public List<Exercise> Exercises { get; set; } = [];
}