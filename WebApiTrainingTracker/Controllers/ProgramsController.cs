using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiTrainingTracker.Data;
using WebApiTrainingTracker.Dtos;
using WebApiTrainingTracker.Models;

namespace WebApiTrainingTracker.Controllers;

/// <summary>
/// Управление тренировочными программами.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ProgramsController : ApiControllerBase
{
    private readonly TrainingContext _context;

    /// <summary>
    /// Создает контроллер.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public ProgramsController(TrainingContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список программ.
    /// </summary>
    /// <returns>Программы, отсортированные по названию.</returns>
    /// <response code="200">Список программ.</response>
    [HttpGet]
    public async Task<ActionResult<List<ProgramResponse>>>
        GetAll()
    {
        List<TrainingProgram> programs = await _context.Programs
            .AsNoTracking()
            .OrderBy(program => program.Name)
            .ThenBy(program => program.Id)
            .ToListAsync();

        return Ok(programs.Select(ToResponse).ToList());
    }

    /// <summary>
    /// Возвращает программу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <returns>Программа.</returns>
    /// <response code="200">Программа найдена.</response>
    /// <response code="404">Программа не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProgramResponse>> GetById(
        int id)
    {
        TrainingProgram? program = await _context.Programs
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (program is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(program));
    }

    /// <summary>
    /// Создает программу.
    /// </summary>
    /// <param name="request">Данные программы.</param>
    /// <returns>Созданная программа.</returns>
    /// <response code="201">Программа создана.</response>
    /// <response code="400">Неверные данные.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ProgramResponse>> Create(
        ProgramRequest request)
    {
        var program = new TrainingProgram
        {
            Name = request.Name.Trim(),
            Type = request.Type.Trim(),
            IsActive = request.IsActive,
        };

        _context.Programs.Add(program);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = program.Id },
            ToResponse(program));
    }

    /// <summary>
    /// Изменяет программу.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <param name="request">Новые данные.</param>
    /// <returns>Измененная программа.</returns>
    /// <response code="200">Программа изменена.</response>
    /// <response code="404">Программа не найдена.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProgramResponse>> Update(
        int id,
        ProgramRequest request)
    {
        TrainingProgram? program = await _context.Programs
            .FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        program.Name = request.Name.Trim();
        program.Type = request.Type.Trim();
        program.IsActive = request.IsActive;

        await _context.SaveChangesAsync();

        return Ok(ToResponse(program));
    }

    /// <summary>
    /// Удаляет программу без упражнений.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <returns>Пустой ответ.</returns>
    /// <response code="204">Программа удалена.</response>
    /// <response code="404">Программа не найдена.</response>
    /// <response code="409">У программы есть упражнения.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        TrainingProgram? program = await _context.Programs
            .FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        bool hasExercises = await _context.Exercises
            .AnyAsync(item => item.ProgramId == id);

        if (hasExercises)
        {
            return ConflictProblem("У программы есть упражнения.");
        }

        _context.Programs.Remove(program);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ProgramResponse ToResponse(
        TrainingProgram program)
    {
        return new ProgramResponse(
            program.Id,
            program.Name,
            program.Type,
            program.IsActive);
    }
}