using System.ComponentModel.DataAnnotations;
namespace MaterialCalculator.Api.Models;

public class MaterialRequest
{
    /// <summary>Суммарная площадь одного материала, м². В комнате до трёх участков по 10 000 м².</summary>
    [Range(0.01, 30000)]
    public decimal RoomArea { get; set; }
    /// <summary>Код материала из GET /api/v1/materials/norms.</summary>
    [Range(1, int.MaxValue)]
    public int MaterialId { get; set; }
    /// <summary>Запас от 0 до 30 %, по умолчанию 10.</summary>
    [Range(0, 30)]
    public int ReservePercent { get; set; } = 10;
    /// <summary>Округлять покупку до целых упаковок, по умолчанию true.</summary>
    public bool RoundToPack { get; set; } = true;
    /// <summary>Добавить ориентировочную стоимость по локальному справочнику. По умолчанию false.</summary>
    public bool IncludeCost { get; set; }
}
