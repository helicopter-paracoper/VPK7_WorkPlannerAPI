namespace WorkPlanner.Api.Models;

public class SurfaceResult
{
    public string Surface { get; set; } = "";
    /// <summary>Площадь поверхности в м². Для стен исключите все проёмы.</summary>
    public decimal Area { get; set; }
    /// <summary>Код работы из справочника норм.</summary>
    public string WorkType { get; set; } = "";
    /// <summary>Код материала для выбранной поверхности и работы.</summary>
    public string Material { get; set; } = "";
    /// <summary>Учебная норма, минут на м².</summary>
    public int MinutesPerM2 { get; set; }
    public int Minutes { get; set; }
    public decimal? LaborCost { get; set; }
}
