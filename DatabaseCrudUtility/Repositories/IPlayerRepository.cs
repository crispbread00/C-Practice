using DatabaseCrudUtility.Models;

namespace DatabaseCrudUtility.Repositories;

/// <summary>
/// Операции CRUD над игроками.
/// </summary>
internal interface IPlayerRepository
{
    /// <summary>
    /// Добавляет игрока.
    /// </summary>
    /// <param name="player">Новый игрок.</param>
    /// <returns>Идентификатор созданного игрока.</returns>
    Task<int> CreateAsync(Player player);

    /// <summary>
    /// Возвращает всех игроков.
    /// </summary>
    /// <returns>Список игроков.</returns>
    Task<IReadOnlyList<Player>> GetAllAsync();

    /// <summary>
    /// Ищет игрока по идентификатору.
    /// </summary>
    /// <param name="playerId">Идентификатор.</param>
    /// <returns>Игрок или null.</returns>
    Task<Player?> GetByIdAsync(int playerId);

    /// <summary>
    /// Обновляет игрока.
    /// </summary>
    /// <param name="player">Игрок с новыми данными.</param>
    /// <returns>True, если игрок найден.</returns>
    Task<bool> UpdateAsync(Player player);

    /// <summary>
    /// Удаляет игрока.
    /// </summary>
    /// <param name="playerId">Идентификатор.</param>
    /// <returns>True, если игрок найден.</returns>
    Task<bool> DeleteAsync(int playerId);
}