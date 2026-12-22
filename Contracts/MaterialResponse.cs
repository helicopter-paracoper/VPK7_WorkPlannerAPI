namespace MaterialCalculator.Api.Models;

public class MaterialResponse
{
    /// <summary>Код материала из GET /api/v1/materials/norms.</summary>
    public int MaterialId { get; set; }
    public string Unit { get; set; } = "";
    public decimal BaseQuantity { get; set; }
    public decimal QuantityWithReserve { get; set; }
    /// <summary>Число упаковок. При отключённом округлении возвращается null.</summary>
    public int? PackageCount { get; set; }
    /// <summary>Количество для закупки в единицах Unit.</summary>
    public decimal Quantity { get; set; }
    public decimal? EstimatedCost { get; set; }
    /// <summary>Наличие цены для всего расчёта. null, если не запрашивали стоимость.</summary>
    public bool? PriceAvailable { get; set; }
}
