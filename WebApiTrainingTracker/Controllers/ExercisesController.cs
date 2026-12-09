using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiTrainingTracker.Data;
using WebApiTrainingTracker.Dtos;
using WebApiTrainingTracker.Models;

namespace WebApiTrainingTracker.Controllers;

/// <summary>
/// Управление упражнениями.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ExercisesController : ApiControllerBase
{
    private readonly TrainingContext _context;

    /// <summary>
    /// Создает контроллер.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public ExercisesController(TrainingContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список упражнений с фильтрами.
    /// </summary>
    /// <param name="programId">Только упражнения программы.</param>
    /// <param name="isActive">Только активные или неактивные.</param>
    /// <returns>Список упражнений.</returns>
    /// <response code="200">Список упражнений.</response>
    [HttpGet]
    public async Task<ActionResult<List<ExerciseResponse>>>
        GetAll(int? programId, bool? isActive)
    {
        IQueryable<Exercise> query = _context.Exercises
            .AsNoTracking()
            .Include(item => item.TrainingProgram);

        if (programId.HasValue)
        {
            query = query.Where(
                item => item.ProgramId == programId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(
                item => item.IsActive == isActive.Value);
        }

        List<Exercise> exercises = await query
            .OrderBy(item => item.Name)
            .ThenBy(item => item.Id)
            .ToListAsync();

        return Ok(exercises.Select(ToResponse).ToList());
    }

    /// <summary>
    /// Возвращает упражнение по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <returns>Упражнение.</returns>
    /// <response code="200">Упражнение найдено.</response>
    /// <response code="404">Упражнение не найдено.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExerciseResponse>> GetById(
        int id)
    {
        Exercise? exercise = await _context.Exercises
            .AsNoTracking()
            .Include(item => item.TrainingProgram)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (exercise is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(exercise));
    }

    /// <summary>
    /// Создает упражнение.
    /// </summary>
    /// <param name="request">Данные упражнения.</param>
    /// <returns>Созданное упражнение.</returns>
    /// <response code="201">Упражнение создано.</response>
    /// <response code="400">Неверные данные.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExerciseResponse>> Create(
        ExerciseRequest request)
    {
        TrainingProgram? program = await _context.Programs
            .FindAsync(request.ProgramId);

        if (program is null)
        {
            return BadRequestProblem("Программа не найдена.");
        }

        var exercise = new Exercise
        {
            Name = request.Name.Trim(),
            ProgramId = program.Id,
            TrainingProgram = program,
            IsActive = request.IsActive,
        };

        _context.Exercises.Add(exercise);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = exercise.Id },
            ToResponse(exercise));
    }

    /// <summary>
    /// Изменяет упражнение.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <param name="request">Новые данные.</param>
    /// <returns>Измененное упражнение.</returns>
    /// <response code="200">Упражнение изменено.</response>
    /// <response code="400">Неверные данные.</response>
    /// <response code="404">Упражнение не найдено.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExerciseResponse>> Update(
        int id,
        ExerciseRequest request)
    {
        Exercise? exercise = await _context.Exercises
            .Include(item => item.TrainingProgram)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (exercise is null)
        {
            return NotFound();
        }

        TrainingProgram? program = await _context.Programs
            .FindAsync(request.ProgramId);

        if (program is null)
        {
            return BadRequestProblem("Программа не найдена.");
        }

        exercise.Name = request.Name.Trim();
        exercise.ProgramId = program.Id;
        exercise.TrainingProgram = program;
        exercise.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return Ok(ToResponse(exercise));
    }

    /// <summary>
    /// Удаляет упражнение без активностей.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <returns>Пустой ответ.</returns>
    /// <response code="204">Упражнение удалено.</response>
    /// <response code="404">Упражнение не найдено.</response>
    /// <response code="409">У упражнения есть активности.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        Exercise? exercise = await _context.Exercises
            .FindAsync(id);

        if (exercise is null)
        {
            return NotFound();
        }

        bool hasActivities = await _context.Activities
            .AnyAsync(item => item.ExerciseId == id);

        if (hasActivities)
        {
            return ConflictProblem(
                "У упражнения есть активности.");
        }

        _context.Exercises.Remove(exercise);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ExerciseResponse ToResponse(Exercise exercise)
    {
        return new ExerciseResponse(
            exercise.Id,
            exercise.Name,
            exercise.ProgramId,
            exercise.TrainingProgram?.Name ?? string.Empty,
            exercise.IsActive);
    }
}