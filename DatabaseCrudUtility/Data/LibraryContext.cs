using DatabaseCrudUtility.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DatabaseCrudUtility.Data;

/// <summary>
/// Контекст Entity Framework для базы GameLibrary.
/// </summary>
internal sealed class LibraryContext : DbContext
{
    /// <summary>
    /// Создает контекст с настройками подключения.
    /// </summary>
    /// <param name="options">Настройки контекста.</param>
    public LibraryContext(
        DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Таблица игроков.
    /// </summary>
    public DbSet<Player> Players => Set<Player>();

    /// <inheritdoc />
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>(entity =>
        {
            entity.ToTable("Players");
            entity.HasKey(player => player.PlayerId);
            entity.Property(player => player.Nickname)
                .HasMaxLength(Player.NicknameMaxLength);
            entity.Property(player => player.Email)
                .HasMaxLength(Player.EmailMaxLength);
            entity.Property(player => player.RegisteredAt)
                .HasColumnType("datetime2(0)");
            entity.HasIndex(player => player.Email)
                .IsUnique()
                .HasDatabaseName("UX_Players_Email");
        });
    }
}