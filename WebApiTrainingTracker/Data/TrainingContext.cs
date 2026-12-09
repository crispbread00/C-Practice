using Microsoft.EntityFrameworkCore;
using WebApiTrainingTracker.Models;
using WebApiTrainingTracker.Rules;

namespace WebApiTrainingTracker.Data;

/// <summary>
/// Контекст Entity Framework базы TrainingTracker.
/// </summary>
public sealed class TrainingContext : DbContext
{
    /// <summary>
    /// Создает контекст с настройками подключения.
    /// </summary>
    /// <param name="options">Настройки контекста.</param>
    public TrainingContext(
        DbContextOptions<TrainingContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Тренировочные программы.
    /// </summary>
    public DbSet<TrainingProgram> Programs =>
        Set<TrainingProgram>();

    /// <summary>
    /// Упражнения.
    /// </summary>
    public DbSet<Exercise> Exercises => Set<Exercise>();

    /// <summary>
    /// Выполненные активности.
    /// </summary>
    public DbSet<TrainingActivity> Activities =>
        Set<TrainingActivity>();

    /// <inheritdoc />
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrainingProgram>(entity =>
        {
            entity.Property(program => program.Name)
                .HasMaxLength(TextRules.NameMaxLength);
            entity.Property(program => program.Type)
                .HasMaxLength(TextRules.TypeMaxLength);
        });

        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.Property(exercise => exercise.Name)
                .HasMaxLength(TextRules.NameMaxLength);
            entity.HasOne(exercise => exercise.TrainingProgram)
                .WithMany(program => program.Exercises)
                .HasForeignKey(exercise => exercise.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        string minutesRule = "[Minutes] BETWEEN 1 AND "
            + ActivityRules.MaxMinutesPerDay;

        modelBuilder.Entity<TrainingActivity>(entity =>
        {
            entity.Property(activity => activity.Notes)
                .HasMaxLength(TextRules.NotesMaxLength);
            entity.HasIndex(activity => activity.Date);
            entity.HasOne(activity => activity.Exercise)
                .WithMany(exercise => exercise.Activities)
                .HasForeignKey(activity => activity.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Activities_Minutes",
                minutesRule));
        });
    }
}