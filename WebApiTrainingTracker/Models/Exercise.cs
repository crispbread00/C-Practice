namespace WebApiTrainingTracker.Models;

/// <summary>
/// Упражнение тренировочной программы.
/// </summary>
public sealed class Exercise
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название упражнения.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор программы.
    /// </summary>
    public int ProgramId { get; set; }

    /// <summary>
    /// Программа упражнения.
    /// </summary>
    public TrainingProgram? TrainingProgram { get; set; }

    /// <summary>
    /// Используется ли упражнение сейчас.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Выполненные активности.
    /// </summary>
    public List<TrainingActivity> Activities { get; set; } = [];
}