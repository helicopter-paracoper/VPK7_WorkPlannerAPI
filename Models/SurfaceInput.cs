using System.ComponentModel.DataAnnotations;

namespace WorkPlanner.Api.Models;

public class SurfaceInput
{
    /// <summary>Площадь поверхности в м². Для стен исключите все проёмы.</summary>
    [Range(0.01, 10000)]
    public decimal Area { get; set; }
    /// <summary>Код работы из справочника норм.</summary>
    [Required]
    public string WorkType { get; set; } = "";
    /// <summary>Код материала для выбранной поверхности и работы.</summary>
    [Required]
    public string Material { get; set; } = "";
}
