using System.ComponentModel.DataAnnotations;
using WebApiTrainingTracker.Rules;

namespace WebApiTrainingTracker.Dtos;

/// <summary>
/// Данные для создания или изменения программы.
/// </summary>
public sealed class ProgramRequest
{
    /// <summary>
    /// Название программы.
    /// </summary>
    [Required]
    [StringLength(TextRules.NameMaxLength)]
    [SingleLine]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Тип программы (например, Силовая).
    /// </summary>
    [Required]
    [StringLength(TextRules.TypeMaxLength)]
    [SingleLine]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Используется ли программа сейчас.
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Тренировочная программа.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Название.</param>
/// <param name="Type">Тип.</param>
/// <param name="IsActive">Признак активности.</param>
public sealed record ProgramResponse(
    int Id,
    string Name,
    string Type,
    bool IsActive);