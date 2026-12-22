using System.ComponentModel.DataAnnotations;
using MaterialCalculator.Api.Models;
using WorkPlanner.Api.Models;

namespace Room;

public class RoomRequest
{
    /// <summary>Потолок. Пропустите, если работа не нужна.</summary>
    public SurfaceInput? Ceiling { get; set; }
    /// <summary>Суммарная площадь стен без окон и дверей и выбранная отделка.</summary>
    public SurfaceInput? Walls { get; set; }
    /// <summary>Пол. Заполните хотя бы одну поверхность в комнате.</summary>
    public SurfaceInput? Floor { get; set; }
    /// <summary>Резерв времени в процентах. По умолчанию 0.</summary>
    [Range(0, 50)]
    public int BufferPercent { get; set; }
    /// <summary>Запас материала в процентах. По умолчанию 10.</summary>
    [Range(0, 30)]
    public int ReservePercent { get; set; } = 10;
    /// <summary>Покупать целые упаковки. По умолчанию true.</summary>
    public bool RoundToPack { get; set; } = true;
    /// <summary>Вызвать Estimate Calculator, если он настроен.</summary>
    public bool IncludeEstimate { get; set; }
}

public class Catalog
{
    public List<WorkNorm> Work { get; set; } = new();
    public List<MaterialNorm> Materials { get; set; } = new();
    public bool EstimateConfigured { get; set; }
}

public class RoomResult
{
    public WorkResponse Plan { get; set; } = new();
    public List<Purchase> Purchases { get; set; } = new();
    /// <summary>notRequested, disabled, incomplete или complete.</summary>
    public string EstimateStatus { get; set; } = "notRequested";
    /// <summary>Полная сумма по всем строкам в рублях. Иначе null.</summary>
    public decimal? TotalRub { get; set; }
}

public class Purchase
{
    public string Material { get; set; } = "";
    public string WorkType { get; set; } = "";
    public decimal Area { get; set; }
    public MaterialResponse Supply { get; set; } = new();
    public decimal? EstimateRub { get; set; }
    public string? Note { get; set; }
}

public class Quote
{
    public decimal? Total { get; set; }
    public string? Currency { get; set; }
}

public class ApiError
{
    public string Message { get; set; } = "";
}
