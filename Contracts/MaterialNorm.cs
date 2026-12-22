namespace MaterialCalculator.Api.Models;

public class MaterialNorm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    /// <summary>Расход на м².</summary>
    public decimal Consumption { get; set; }
    /// <summary>Количество в упаковке.</summary>
    public decimal PackSize { get; set; }
}
