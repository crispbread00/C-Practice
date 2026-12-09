using System.ComponentModel.DataAnnotations;

namespace WebApiTrainingTracker.Rules;

/// <summary>
/// Разрешает только однострочный текст.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SingleLineAttribute
    : RegularExpressionAttribute
{
    /// <summary>
    /// Создает атрибут с сообщением об ошибке.
    /// </summary>
    public SingleLineAttribute()
        : base("""^[^\r\n]*$""")
    {
        ErrorMessage = "Допустима только одна строка.";
    }
}