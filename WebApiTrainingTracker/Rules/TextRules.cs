namespace WebApiTrainingTracker.Rules;

/// <summary>
/// Ограничения длины текстовых полей.
/// </summary>
public static class TextRules
{
    /// <summary>
    /// Максимальная длина названия.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// Максимальная длина типа программы.
    /// </summary>
    public const int TypeMaxLength = 50;

    /// <summary>
    /// Максимальная длина примечаний.
    /// </summary>
    public const int NotesMaxLength = 300;
}