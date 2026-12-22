using System.ComponentModel.DataAnnotations;

namespace WorkPlanner.Api.Models;

public class WorkRequest
{
    /// <summary>Отделка потолка.</summary>
    public SurfaceInput? Ceiling { get; set; }
    /// <summary>Отделка стен без окон и дверей.</summary>
    public SurfaceInput? Walls { get; set; }
    /// <summary>Отделка пола.</summary>
    public SurfaceInput? Floor { get; set; }
    /// <summary>Резерв времени в процентах, по умолчанию 0.</summary>
    [Range(0, 50)]
    public int BufferPercent { get; set; }
    /// <summary>Добавить ориентировочную стоимость по локальному справочнику. По умолчанию false.</summary>
    public bool IncludeCost { get; set; }
}
