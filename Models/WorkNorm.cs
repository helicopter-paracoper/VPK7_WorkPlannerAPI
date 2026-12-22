namespace WorkPlanner.Api.Models;

public class WorkNorm
{
    public string Surface { get; set; } = "";
    /// <summary>Код работы из справочника норм.</summary>
    public string WorkType { get; set; } = "";
    /// <summary>Код материала для выбранной поверхности и работы.</summary>
    public string Material { get; set; } = "";
    /// <summary>Учебная норма, минут на м².</summary>
    public int MinutesPerM2 { get; set; }
}
