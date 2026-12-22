using WorkPlanner.Api.Models;

namespace WorkPlanner.Api.Services;

public class WorkService
{
    // Условное время на 1 м² подготовленной поверхности.
    private readonly List<WorkNorm> norms = new List<WorkNorm>
    {
        new WorkNorm { Surface = "ceiling", WorkType = "painting",
            Material = "waterBased", MinutesPerM2 = 18 },
        new WorkNorm { Surface = "ceiling", WorkType = "painting",
            Material = "acrylic", MinutesPerM2 = 21 },
        new WorkNorm { Surface = "walls", WorkType = "painting",
            Material = "waterBased", MinutesPerM2 = 15 },
        new WorkNorm { Surface = "walls", WorkType = "painting",
            Material = "acrylic", MinutesPerM2 = 17 },
        new WorkNorm { Surface = "walls", WorkType = "wallpapering",
            Material = "nonwoven", MinutesPerM2 = 20 },
        new WorkNorm { Surface = "walls", WorkType = "wallpapering",
            Material = "vinyl", MinutesPerM2 = 25 },
        new WorkNorm { Surface = "walls", WorkType = "tiling",
            Material = "ceramic", MinutesPerM2 = 40 },
        new WorkNorm { Surface = "floor", WorkType = "tiling",
            Material = "ceramic", MinutesPerM2 = 36 },
        new WorkNorm { Surface = "floor", WorkType = "tiling",
            Material = "porcelain", MinutesPerM2 = 45 },
        new WorkNorm { Surface = "floor", WorkType = "flooring",
            Material = "laminate", MinutesPerM2 = 24 }
    };

    // Локальные расценки из Estimate Calculator в рублях за м².
    private readonly Dictionary<string, decimal> prices = new Dictionary<string, decimal>
    {
        { "painting", 350m }, { "tiling", 600m }, { "flooring", 500m }
    };

    public List<WorkNorm> GetAll()
    {
        return norms;
    }

    public List<WorkNorm> GetBySurface(string surface)
    {
        return norms.FindAll(n => n.Surface == surface);
    }

    public WorkResponse Calculate(WorkRequest request)
    {
        var result = new WorkResponse();
        if (request.IncludeCost)
        {
            result.PriceAvailable = true;
            result.EstimatedLaborCost = 0m;
        }

        AddSurface(result, "ceiling", request.Ceiling, request.IncludeCost);
        AddSurface(result, "walls", request.Walls, request.IncludeCost);
        AddSurface(result, "floor", request.Floor, request.IncludeCost);
        if (result.Items.Count == 0)
            throw new ArgumentException("Выберите хотя бы одну поверхность.");

        result.BufferMinutes = (int)Math.Ceiling(
            result.BaseMinutes * request.BufferPercent / 100m);
        result.TotalMinutes = result.BaseMinutes + result.BufferMinutes;
        result.TotalHours = Math.Round(result.TotalMinutes / 60m, 2);
        result.WorkingDays = (int)Math.Ceiling(result.TotalMinutes / 480m);
        return result;
    }

    private void AddSurface(WorkResponse result, string surface,
        SurfaceInput? input, bool includeCost)
    {
        if (input == null) return;

        var norm = norms.Find(n => n.Surface == surface
            && n.WorkType == input.WorkType && n.Material == input.Material);
        if (norm == null)
            throw new ArgumentException("Недопустимая работа или материал для " + surface);

        var item = new SurfaceResult
        {
            Surface = surface, Area = input.Area,
            WorkType = input.WorkType, Material = input.Material,
            MinutesPerM2 = norm.MinutesPerM2,
            Minutes = (int)Math.Ceiling(input.Area * norm.MinutesPerM2)
        };

        if (includeCost)
        {
            if (prices.TryGetValue(input.WorkType, out decimal price))
            {
                item.LaborCost = Math.Round(input.Area * price, 2);
                if (result.PriceAvailable == true)
                    result.EstimatedLaborCost += item.LaborCost;
            }
            else
            {
                result.PriceAvailable = false;
                result.EstimatedLaborCost = null;
            }
        }
        result.Items.Add(item);
        result.BaseMinutes += item.Minutes;
    }
}
