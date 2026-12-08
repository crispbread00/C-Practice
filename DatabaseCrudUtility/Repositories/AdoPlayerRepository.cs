using System.Data;
using DatabaseCrudUtility.Models;
using Microsoft.Data.SqlClient;

namespace DatabaseCrudUtility.Repositories;

/// <summary>
/// Доступ к игрокам через ADO.NET.
/// </summary>
internal sealed class AdoPlayerRepository : IPlayerRepository
{
    private const string InsertSql = """
        INSERT INTO Players
            (Nickname, Email, RegisteredAt, IsActive)
        OUTPUT INSERTED.PlayerId
        VALUES
            (@Nickname, @Email, @RegisteredAt, @IsActive);
        """;

    private const string SelectAllSql = """
        SELECT PlayerId, Nickname, Email, RegisteredAt, IsActive
        FROM Players
        ORDER BY PlayerId;
        """;

    private const string SelectByIdSql = """
        SELECT PlayerId, Nickname, Email, RegisteredAt, IsActive
        FROM Players
        WHERE PlayerId = @PlayerId;
        """;

    private const string UpdateSql = """
        UPDATE Players
        SET Nickname = @Nickname,
            Email = @Email,
            RegisteredAt = @RegisteredAt,
            IsActive = @IsActive
        WHERE PlayerId = @PlayerId;
        """;

    private const string DeleteSql = """
        DELETE FROM Players
        WHERE PlayerId = @PlayerId;
        """;

    private readonly string _connectionString;

    /// <summary>
    /// Создает репозиторий.
    /// </summary>
    /// <param name="connectionString">Подключение к БД.</param>
    public AdoPlayerRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <inheritdoc />
    public async Task<int> CreateAsync(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        try
        {
            await using SqlConnection connection = Connect();
            await using SqlCommand command =
                new(InsertSql, connection);

            AddPlayerParameters(command, player);

            await connection.OpenAsync();

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }
        catch (SqlException ex) when (SqlErrors.IsDuplicate(ex))
        {
            throw SqlErrors.DuplicateEmail(ex);
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Player>> GetAllAsync()
    {
        var players = new List<Player>();

        await using SqlConnection connection = Connect();
        await using SqlCommand command =
            new(SelectAllSql, connection);

        await connection.OpenAsync();

        await using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            players.Add(ReadPlayer(reader));
        }

        return players;
    }

    /// <inheritdoc />
    public async Task<Player?> GetByIdAsync(int playerId)
    {
        await using SqlConnection connection = Connect();
        await using SqlCommand command =
            new(SelectByIdSql, connection);

        command.Parameters.Add(
            "@PlayerId",
            SqlDbType.Int).Value = playerId;

        await connection.OpenAsync();

        await using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadPlayer(reader);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        try
        {
            await using SqlConnection connection = Connect();
            await using SqlCommand command =
                new(UpdateSql, connection);

            AddPlayerParameters(command, player);
            command.Parameters.Add(
                "@PlayerId",
                SqlDbType.Int).Value = player.PlayerId;

            await connection.OpenAsync();

            int affected = await command.ExecuteNonQueryAsync();

            return affected > 0;
        }
        catch (SqlException ex) when (SqlErrors.IsDuplicate(ex))
        {
            throw SqlErrors.DuplicateEmail(ex);
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int playerId)
    {
        try
        {
            await using SqlConnection connection = Connect();
            await using SqlCommand command =
                new(DeleteSql, connection);

            command.Parameters.Add(
                "@PlayerId",
                SqlDbType.Int).Value = playerId;

            await connection.OpenAsync();

            int affected = await command.ExecuteNonQueryAsync();

            return affected > 0;
        }
        catch (SqlException ex) when (SqlErrors.IsForeignKey(ex))
        {
            throw SqlErrors.PlayerInUse(ex);
        }
    }

    private static void AddPlayerParameters(
        SqlCommand command,
        Player player)
    {
        // Parameters protect from SQL injection.
        command.Parameters.Add(
            "@Nickname",
            SqlDbType.NVarChar,
            Player.NicknameMaxLength).Value = player.Nickname;
        command.Parameters.Add(
            "@Email",
            SqlDbType.NVarChar,
            Player.EmailMaxLength).Value = player.Email;
        command.Parameters.Add(
            "@RegisteredAt",
            SqlDbType.DateTime2).Value = player.RegisteredAt;
        command.Parameters.Add(
            "@IsActive",
            SqlDbType.Bit).Value = player.IsActive;
    }

    private static Player ReadPlayer(SqlDataReader reader)
    {
        return new Player
        {
            PlayerId = reader.GetInt32(0),
            Nickname = reader.GetString(1),
            Email = reader.GetString(2),
            RegisteredAt = reader.GetDateTime(3),
            IsActive = reader.GetBoolean(4),
        };
    }

    private SqlConnection Connect()
    {
        return new SqlConnection(_connectionString);
    }
}