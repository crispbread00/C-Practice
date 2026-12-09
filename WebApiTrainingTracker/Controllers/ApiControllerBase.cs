using Microsoft.AspNetCore.Mvc;

namespace WebApiTrainingTracker.Controllers;

/// <summary>
/// Базовый контроллер с типовыми ответами об ошибках.
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// Создает ответ 400 с описанием ошибки.
    /// </summary>
    /// <param name="detail">Описание ошибки.</param>
    /// <returns>Ответ 400.</returns>
    protected ObjectResult BadRequestProblem(string detail)
    {
        return Problem(
            detail: detail,
            statusCode: StatusCodes.Status400BadRequest);
    }

    /// <summary>
    /// Создает ответ 409 с описанием конфликта.
    /// </summary>
    /// <param name="detail">Описание конфликта.</param>
    /// <returns>Ответ 409.</returns>
    protected ObjectResult ConflictProblem(string detail)
    {
        return Problem(
            detail: detail,
            statusCode: StatusCodes.Status409Conflict);
    }
}