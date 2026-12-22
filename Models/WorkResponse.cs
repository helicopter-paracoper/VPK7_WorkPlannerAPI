namespace WorkPlanner.Api.Models;

public class WorkResponse
{
    public List<SurfaceResult> Items { get; set; } = new List<SurfaceResult>();
    public int BaseMinutes { get; set; }
    public int BufferMinutes { get; set; }
    /// <summary>Общее время с резервом в минутах.</summary>
    public int TotalMinutes { get; set; }
    public decimal TotalHours { get; set; }
    /// <summary>Количество восьмичасовых дней с округлением вверх.</summary>
    public int WorkingDays { get; set; }
    public decimal? EstimatedLaborCost { get; set; }
    /// <summary>Наличие цены для всего расчёта. null, если не запрашивали стоимость.</summary>
    public bool? PriceAvailable { get; set; }
}
