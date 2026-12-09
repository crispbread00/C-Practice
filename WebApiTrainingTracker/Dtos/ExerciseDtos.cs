using System.ComponentModel.DataAnnotations;
using WebApiTrainingTracker.Rules;

namespace WebApiTrainingTracker.Dtos;

/// <summary>
/// Данные для создания или изменения упражнения.
/// </summary>
public sealed class ExerciseRequest
{
    /// <summary>
    /// Название упражнения.
    /// </summary>
    [Required]
    [StringLength(TextRules.NameMaxLength)]
    [SingleLine]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор программы.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int ProgramId { get; set; }

    /// <summary>
    /// Используется ли упражнение сейчас.
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Упражнение.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Название.</param>
/// <param name="ProgramId">Идентификатор программы.</param>
/// <param name="ProgramName">Название программы.</param>
/// <param name="IsActive">Признак активности.</param>
public sealed record ExerciseResponse(
    int Id,
    string Name,
    int ProgramId,
    string ProgramName,
    bool IsActive);