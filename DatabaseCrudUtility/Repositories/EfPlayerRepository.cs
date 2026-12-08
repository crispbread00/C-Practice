using DatabaseCrudUtility.Data;
using DatabaseCrudUtility.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseCrudUtility.Repositories;

/// <summary>
/// Доступ к игрокам через Entity Framework.
/// </summary>
internal sealed class EfPlayerRepository : IPlayerRepository
{
    private readonly DbContextOptions<LibraryContext> _options;

    /// <summary>
    /// Создает репозиторий.
    /// </summary>
    /// <param name="connectionString">Подключение к БД.</param>
    public EfPlayerRepository(string connectionString)
    {
        _options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlServer(connectionString)
            .Options;
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        try
        {
            await using LibraryContext context = CreateContext();

            context.Players.Add(player);
            await context.SaveChangesAsync();

            return player.PlayerId;
        }
        catch (DbUpdateException ex)
            when (SqlErrors.IsDuplicate(ex.InnerException))
        {
            throw SqlErrors.DuplicateEmail(ex);
        }
        catch (DbUpdateException ex)
        {
            throw SqlErrors.SaveFailed(ex);
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Player>> GetAllAsync()
    {
        await using LibraryContext context = CreateContext();

        List<Player> players = await context.Players
            .AsNoTracking()
            .OrderBy(player => player.PlayerId)
            .ToListAsync();

        return players;
    }

    /// <inheritdoc />
    public async Task<Player?> GetByIdAsync(int playerId)
    {
        await using LibraryContext context = CreateContext();

        return await context.Players.FindAsync(playerId);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        try
        {
            await using LibraryContext context = CreateContext();

            Player? existing = await context.Players
                .FindAsync(player.PlayerId);

            if (existing is null)
            {
                return false;
            }

            existing.Nickname = player.Nickname;
            existing.Email = player.Email;
            existing.RegisteredAt = player.RegisteredAt;
            existing.IsActive = player.IsActive;

            await context.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException ex)
            when (SqlErrors.IsDuplicate(ex.InnerException))
        {
            throw SqlErrors.DuplicateEmail(ex);
        }
        catch (DbUpdateException ex)
        {
            throw SqlErrors.SaveFailed(ex);
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int playerId)
    {
        try
        {
            await using LibraryContext context = CreateContext();

            Player? player = await context.Players
                .FindAsync(playerId);

            if (player is null)
            {
                return false;
            }

            context.Players.Remove(player);
            await context.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException ex)
            when (SqlErrors.IsForeignKey(ex.InnerException))
        {
            throw SqlErrors.PlayerInUse(ex);
        }
        catch (DbUpdateException ex)
        {
            throw SqlErrors.SaveFailed(ex);
        }
    }

    private LibraryContext CreateContext()
    {
        return new LibraryContext(_options);
    }
}