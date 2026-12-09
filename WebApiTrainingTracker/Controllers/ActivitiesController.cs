using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiTrainingTracker.Data;
using WebApiTrainingTracker.Dtos;
using WebApiTrainingTracker.Models;
using WebApiTrainingTracker.Rules;

namespace WebApiTrainingTracker.Controllers;

/// <summary>
/// Управление выполненными активностями.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ActivitiesController : ApiControllerBase
{
    private readonly TrainingContext _context;

    /// <summary>
    /// Создает контроллер.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public ActivitiesController(TrainingContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает активности за все время, день или месяц.
    /// </summary>
    /// <param name="date">День (гггг-мм-дд).</param>
    /// <param name="year">Год (вместе с месяцем).</param>
    /// <param name="month">Месяц 1-12 (с годом).</param>
    /// <returns>Список активностей.</returns>
    /// <response code="200">Список активностей.</response>
    /// <response code="400">Неверные параметры отбора.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<ActivityResponse>>>
        GetAll(
            [FromQuery] DateOnly? date,
            [FromQuery] int? year,
            [FromQuery] int? month)
    {
        string? error = GetFilterError(date, year, month);

        if (error is not null)
        {
            return BadRequestProblem(error);
        }

        IQueryable<TrainingActivity> query = _context.Activities
            .AsNoTracking()
            .Include(item => item.Exercise);

        if (date.HasValue)
        {
            query = query.Where(
                item => item.Date == date.Value);
        }
        else if (year.HasValue && month.HasValue)
        {
            DateOnly start = new(year.Value, month.Value, 1);
            DateOnly end = start.AddMonths(1);

            query = query.Where(item =>
                (item.Date >= start) && (item.Date < end));
        }

        List<TrainingActivity> activities = await query
            .OrderBy(item => item.Date)
            .ThenBy(item => item.Id)
            .ToListAsync();

        return Ok(activities.Select(ToResponse).ToList());
    }

    /// <summary>
    /// Возвращает активность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <returns>Активность.</returns>
    /// <response code="200">Активность найдена.</response>
    /// <response code="404">Активность не найдена.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActivityResponse>> GetById(
        int id)
    {
        TrainingActivity? activity = await _context.Activities
            .AsNoTracking()
            .Include(item => item.Exercise)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (activity is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(activity));
    }

    /// <summary>
    /// Возвращает сумму минут за день и цвет стикера.
    /// </summary>
    /// <param name="date">День (гггг-мм-дд).</param>
    /// <returns>Итог за день.</returns>
    /// <response code="200">Итог за день.</response>
    /// <response code="400">Дата не указана.</response>
    [HttpGet("summary")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DaySummaryResponse>>
        GetSummary([FromQuery] DateOnly? date)
    {
        if (!date.HasValue)
        {
            return BadRequestProblem("Укажите параметр date.");
        }

        int total = await GetDayTotalAsync(date.Value, 0);
        StickerColor sticker = DaySticker.GetColor(total);

        return Ok(new DaySummaryResponse(
            date.Value,
            total,
            sticker,
            DaySticker.GetDescription(sticker)));
    }

    /// <summary>
    /// Создает активность.
    /// </summary>
    /// <param name="request">Данные активности.</param>
    /// <returns>Созданная активность.</returns>
    /// <response code="201">Активность создана.</response>
    /// <response code="400">Неверные данные.</response>
    /// <response code="409">Лимит минут за день превышен.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ActivityResponse>> Create(
        ActivityRequest request)
    {
        ObjectResult? dateError = CheckDate(request.Date);

        if (dateError is not null)
        {
            return dateError;
        }

        Exercise? exercise = await _context.Exercises
            .FindAsync(request.ExerciseId);

        if (exercise is null)
        {
            return BadRequestProblem("Упражнение не найдено.");
        }

        if (!exercise.IsActive)
        {
            return BadRequestProblem(
                "Неактивное упражнение выбрать нельзя.");
        }

        ObjectResult? limitError = await CheckDayLimitAsync(
            request.Date,
            request.Minutes,
            0);

        if (limitError is not null)
        {
            return limitError;
        }

        var activity = new TrainingActivity
        {
            Date = request.Date,
            Minutes = request.Minutes,
            Notes = (request.Notes ?? string.Empty).Trim(),
            ExerciseId = exercise.Id,
            Exercise = exercise,
        };

        _context.Activities.Add(activity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = activity.Id },
            ToResponse(activity));
    }

    /// <summary>
    /// Изменяет активность.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <param name="request">Новые данные.</param>
    /// <returns>Измененная активность.</returns>
    /// <response code="200">Активность изменена.</response>
    /// <response code="400">Неверные данные.</response>
    /// <response code="404">Активность не найдена.</response>
    /// <response code="409">Лимит дня или смена упражнения.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ActivityResponse>> Update(
        int id,
        ActivityRequest request)
    {
        ObjectResult? dateError = CheckDate(request.Date);

        if (dateError is not null)
        {
            return dateError;
        }

        TrainingActivity? activity = await _context.Activities
            .Include(item => item.Exercise)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (activity is null)
        {
            return NotFound();
        }

        Exercise exercise = activity.Exercise!;

        if (request.ExerciseId != activity.ExerciseId)
        {
            // The exercise of an old activity is locked
            // once the exercise becomes inactive.
            if (!exercise.IsActive)
            {
                return ConflictProblem(
                    "Нельзя сменить упражнение: "
                    + "текущее неактивно.");
            }

            Exercise? newExercise = await _context.Exercises
                .FindAsync(request.ExerciseId);

            if (newExercise is null)
            {
                return BadRequestProblem(
                    "Упражнение не найдено.");
            }

            if (!newExercise.IsActive)
            {
                return BadRequestProblem(
                    "Неактивное упражнение выбрать нельзя.");
            }

            exercise = newExercise;
        }

        ObjectResult? limitError = await CheckDayLimitAsync(
            request.Date,
            request.Minutes,
            id);

        if (limitError is not null)
        {
            return limitError;
        }

        activity.Date = request.Date;
        activity.Minutes = request.Minutes;
        activity.Notes = (request.Notes ?? string.Empty).Trim();
        activity.ExerciseId = exercise.Id;
        activity.Exercise = exercise;

        await _context.SaveChangesAsync();

        return Ok(ToResponse(activity));
    }

    /// <summary>
    /// Удаляет активность.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <returns>Пустой ответ.</returns>
    /// <response code="204">Активность удалена.</response>
    /// <response code="404">Активность не найдена.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        TrainingActivity? activity = await _context.Activities
            .FindAsync(id);

        if (activity is null)
        {
            return NotFound();
        }

        _context.Activities.Remove(activity);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static string? GetFilterError(
        DateOnly? date,
        int? year,
        int? month)
    {
        bool hasMonth = year.HasValue || month.HasValue;

        if (date.HasValue && hasMonth)
        {
            return "Укажите либо date, либо year и month.";
        }

        if (!hasMonth)
        {
            return null;
        }

        if (!year.HasValue || !month.HasValue)
        {
            return "Параметры year и month задаются вместе.";
        }

        bool isYearValid =
            (year.Value >= ActivityRules.MinYear)
            && (year.Value <= ActivityRules.MaxYear);
        bool isMonthValid =
            (month.Value >= 1) && (month.Value <= 12);

        return (isYearValid && isMonthValid)
            ? null
            : "Неверное значение year или month.";
    }

    private static ActivityResponse ToResponse(
        TrainingActivity activity)
    {
        return new ActivityResponse(
            activity.Id,
            activity.Date,
            activity.Minutes,
            activity.Notes,
            activity.ExerciseId,
            activity.Exercise?.Name ?? string.Empty);
    }

    private ObjectResult? CheckDate(DateOnly date)
    {
        if ((date.Year >= ActivityRules.MinYear)
            && (date.Year <= ActivityRules.MaxYear))
        {
            return null;
        }

        return BadRequestProblem(
            $"Год даты: от {ActivityRules.MinYear} "
            + $"до {ActivityRules.MaxYear}.");
    }

    private async Task<ObjectResult?> CheckDayLimitAsync(
        DateOnly date,
        int minutes,
        int excludedId)
    {
        int total = await GetDayTotalAsync(date, excludedId);

        if ((total + minutes) <= ActivityRules.MaxMinutesPerDay)
        {
            return null;
        }

        int left = Math.Max(
            0,
            ActivityRules.MaxMinutesPerDay - total);

        return ConflictProblem(
            "Превышен лимит минут за день. "
            + $"Можно добавить: {left}.");
    }

    private async Task<int> GetDayTotalAsync(
        DateOnly date,
        int excludedId)
    {
        return await _context.Activities
            .Where(item => (item.Date == date)
                && (item.Id != excludedId))
            .SumAsync(item => item.Minutes);
    }
}