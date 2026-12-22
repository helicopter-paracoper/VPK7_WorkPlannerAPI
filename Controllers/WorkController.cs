using Microsoft.AspNetCore.Mvc;
using WorkPlanner.Api.Models;
using WorkPlanner.Api.Services;

namespace WorkPlanner.Api.Controllers;

[ApiController]
[Route("api/v1/workplan")]
public class WorkController : ControllerBase
{
    private readonly WorkService service;

    public WorkController(WorkService service)
    {
        this.service = service;
    }

    /// <summary>Получить все нормы.</summary>
    /// <response code="200">Справочник норм.</response>
    [ProducesResponseType(200)]
    [HttpGet("norms")]
    public ActionResult<List<WorkNorm>> GetAll()
    {
        return Ok(service.GetAll());
    }

    /// <summary>Найти нормы по поверхности.</summary>
    /// <param name="surface">ceiling, walls или floor.</param>
    /// <response code="200">Список вариантов отделки.</response>
    /// <response code="404">Запись не найдена.</response>
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [HttpGet("norms/{surface}")]
    public ActionResult<List<WorkNorm>> GetBySurface(string surface)
    {
        var list = service.GetBySurface(surface);
        if (list.Count == 0)
            return NotFound(new { message = "Поверхность не найдена." });
        return Ok(list);
    }

    /// <summary>Рассчитать время отделки одной комнаты.</summary>
    /// <param name="request">Параметры расчёта в формате JSON.</param>
    /// <response code="200">Минуты по участкам и итог в часах и днях.</response>
    /// <response code="400">Ошибка проверки входных данных.</response>
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [HttpPost("calculate")]
    public ActionResult<WorkResponse> Calculate([FromBody] WorkRequest request)
    {
        try
        {
            return Ok(service.Calculate(request));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
