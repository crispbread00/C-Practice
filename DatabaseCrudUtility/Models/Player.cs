namespace DatabaseCrudUtility.Models;

/// <summary>
/// Игрок (строка таблицы Players).
/// </summary>
internal sealed class Player
{
    /// <summary>
    /// Максимальная длина ника.
    /// </summary>
    public const int NicknameMaxLength = 50;

    /// <summary>
    /// Максимальная длина почты.
    /// </summary>
    public const int EmailMaxLength = 200;

    /// <summary>
    /// Идентификатор игрока.
    /// </summary>
    public int PlayerId { get; set; }

    /// <summary>
    /// Ник игрока.
    /// </summary>
    public required string Nickname { get; set; }

    /// <summary>
    /// Почта игрока (уникальная).
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Дата и время регистрации.
    /// </summary>
    public DateTime RegisteredAt { get; set; }

    /// <summary>
    /// Признак активного игрока.
    /// </summary>
    public bool IsActive { get; set; }
}