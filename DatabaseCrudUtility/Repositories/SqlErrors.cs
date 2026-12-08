using Microsoft.Data.SqlClient;

namespace DatabaseCrudUtility.Repositories;

/// <summary>
/// Распознает ошибки SQL Server и создает исключения.
/// </summary>
internal static class SqlErrors
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;
    private const int ForeignKeyViolation = 547;

    /// <summary>
    /// Проверяет, что нарушена уникальность.
    /// </summary>
    /// <param name="exception">Исключение.</param>
    /// <returns>True, если значение повторяется.</returns>
    public static bool IsDuplicate(Exception? exception)
    {
        if (exception is not SqlException error)
        {
            return false;
        }

        return (error.Number == UniqueIndexViolation)
            || (error.Number == UniqueConstraintViolation);
    }

    /// <summary>
    /// Проверяет, что нарушен внешний ключ.
    /// </summary>
    /// <param name="exception">Исключение.</param>
    /// <returns>True, если на строку есть ссылки.</returns>
    public static bool IsForeignKey(Exception? exception)
    {
        return (exception is SqlException error)
            && (error.Number == ForeignKeyViolation);
    }

    /// <summary>
    /// Создает исключение о повторной почте.
    /// </summary>
    /// <param name="inner">Исходное исключение.</param>
    /// <returns>Исключение с понятным текстом.</returns>
    public static InvalidOperationException DuplicateEmail(
        Exception inner)
    {
        return new InvalidOperationException(
            "Игрок с такой почтой уже существует.",
            inner);
    }

    /// <summary>
    /// Создает исключение об удалении связанного игрока.
    /// </summary>
    /// <param name="inner">Исходное исключение.</param>
    /// <returns>Исключение с понятным текстом.</returns>
    public static InvalidOperationException PlayerInUse(
        Exception inner)
    {
        return new InvalidOperationException(
            "Нельзя удалить игрока: у него есть покупки.",
            inner);
    }

    /// <summary>
    /// Создает исключение о сбое сохранения.
    /// </summary>
    /// <param name="inner">Исходное исключение.</param>
    /// <returns>Исключение с понятным текстом.</returns>
    public static InvalidOperationException SaveFailed(
        Exception inner)
    {
        return new InvalidOperationException(
            "Не удалось сохранить изменения.",
            inner);
    }
}