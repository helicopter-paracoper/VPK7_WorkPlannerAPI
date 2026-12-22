using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using MaterialCalculator.Api.Models;
using WorkPlanner.Api.Models;
using WorkPlanner.Api.Services;
using Room;

namespace WorkPlanner.Api.Controllers;

[ApiController]
[Route("api/v1/room")]
public class RoomController : ControllerBase
{
    private readonly WorkService service;
    private readonly IHttpClientFactory clients;
    private readonly IConfiguration config;

    public RoomController(WorkService service, IHttpClientFactory clients, IConfiguration config)
    {
        this.service = service;
        this.clients = clients;
        this.config = config;
    }

    /// <summary>Получить варианты отделки и нормы закупки из двух API.</summary>
    /// <response code="200">Два справочника и признак настройки сметы.</response>
    /// <response code="503">Не удалось загрузить второй справочник.</response>
    [HttpGet("norms")]
    [ProducesResponseType(typeof(Catalog), 200)]
    [ProducesResponseType(typeof(ApiError), 503)]
    public async Task<IActionResult> Norms()
    {
        try
        {
            using var peer = clients.CreateClient("peer");
            var work = service.GetAll();
            var materials = await peer.GetFromJsonAsync<List<MaterialNorm>>("api/v1/materials/norms");
            if (work == null || materials == null || work.Count == 0 || materials.Count == 0)
                throw new JsonException();
            return Ok(new Catalog {
                Work = work, Materials = materials,
                EstimateConfigured = !string.IsNullOrWhiteSpace(config["EstimateUrl"])
            });
        }
        catch (Exception ex) when (IsRemoteError(ex))
        {
            return StatusCode(503, new ApiError { Message = "Нет связи с Material Calculator. Проверьте адрес PeerUrl и доступность API." });
        }
    }

    /// <summary>Рассчитать время и закупку одной комнаты. По запросу добавить внешнюю смету.</summary>
    /// <param name="request">От одной до трёх поверхностей. Резерв времени и запас материала задаются отдельно.</param>
    /// <response code="200">План, покупки и отдельный статус сметы.</response>
    /// <response code="400">Неверная площадь, работа, материал или процент.</response>
    /// <response code="503">Второй обязательный API недоступен либо вернул некорректные данные.</response>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(RoomResult), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(typeof(ApiError), 503)]
    public async Task<IActionResult> Calculate(RoomRequest request)
    {
        try
        {
            using var peer = clients.CreateClient("peer");
            var input = new WorkRequest {
                Ceiling = request.Ceiling, Walls = request.Walls,
                Floor = request.Floor, BufferPercent = request.BufferPercent
            };
            var plan = service.Calculate(input);
            if (plan == null || plan.Items == null || plan.Items.Count == 0 || plan.TotalMinutes <= 0)
                throw new JsonException();

            var result = new RoomResult { Plan = plan };
            // Одинаковый материал покупаем на всю комнату. Упаковки округляем один раз.
            foreach (var group in plan.Items.GroupBy(i => i.Material))
            {
                if (!Ids.TryGetValue(group.Key, out int id))
                    throw new ArgumentException("Нет соответствия для материала " + group.Key);
                var data = new MaterialRequest {
                    MaterialId = id, RoomArea = group.Sum(i => i.Area),
                    ReservePercent = request.ReservePercent, RoundToPack = request.RoundToPack
                };
                var supply = await Post<MaterialResponse>(peer, "api/v1/materials/calculate", data);
                if (supply == null || supply.MaterialId != id || supply.Quantity <= 0)
                    throw new JsonException();
                result.Purchases.Add(new Purchase {
                    Material = group.Key, WorkType = group.First().WorkType,
                    Area = data.RoomArea, Supply = supply
                });
            }
            if (request.IncludeEstimate)
                await AddEstimate(result);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiError { Message = ex.Message });
        }
        catch (Exception ex) when (IsRemoteError(ex))
        {
            return StatusCode(503, new ApiError { Message = "Расчёт недоступен. Проверьте Material Calculator и адрес PeerUrl." });
        }
    }

    private static readonly Dictionary<string, int> Ids = new()
    {
        { "ceramic", 1 }, { "waterBased", 2 }, { "laminate", 3 },
        { "nonwoven", 5 }, { "vinyl", 6 }, { "acrylic", 7 }, { "porcelain", 8 }
    };

    private static bool IsRemoteError(Exception ex)
    {
        return ex is HttpRequestException || ex is OperationCanceledException ||
               ex is JsonException || ex is NotSupportedException;
    }

    private async Task<T?> Post<T>(HttpClient client, string path, object input)
    {
        using var response = await client.PostAsJsonAsync(path, input, HttpContext.RequestAborted);
        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            throw new ArgumentException("Проверьте площадь, сочетание работы и материала и заполнение комнаты.");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    // Отказ необязательного API не отменяет готовый план.
    private async Task AddEstimate(RoomResult result)
    {
        if (string.IsNullOrWhiteSpace(config["EstimateUrl"]))
        {
            result.EstimateStatus = "disabled";
            return;
        }
        using var estimate = clients.CreateClient("estimate");
        decimal total = 0;
        bool complete = true;
        foreach (var row in result.Purchases)
        {
            int id = config.GetValue<int>("EstimateIds:" + row.Material);
            if (id <= 0)
            {
                row.Note = "Материал не сопоставлен со справочником смет.";
                complete = false;
                continue;
            }
            if (row.Area < 0.1m || row.Area > 10000m || row.Supply.Quantity < 0.1m ||
                row.Supply.Quantity > 100000m)
            {
                row.Note = "Значение вне диапазона Estimate Calculator.";
                complete = false;
                continue;
            }
            try
            {
                var quote = await Post<Quote>(estimate, "api/v1/Estimate/calculate", new {
                    roomArea = row.Area, workType = row.WorkType,
                    materialId = id, quantity = row.Supply.Quantity,
                    urgency = "low", includeDelivery = false, targetCurrency = "RUB"
                });
                if (quote == null || quote.Total == null || quote.Total <= 0 || quote.Currency != "RUB")
                    throw new JsonException();
                row.EstimateRub = quote.Total;
                total += quote.Total.Value;
            }
            catch (Exception ex) when (IsRemoteError(ex) || ex is ArgumentException)
            {
                row.Note = "Нет корректной сметы в RUB. Проверьте EstimateUrl и справочник.";
                complete = false;
            }
        }
        result.EstimateStatus = complete ? "complete" : "incomplete";
        if (complete) result.TotalRub = total;
    }
}
