using CsvHelper;

namespace Cereal_API.src.models;

[CsvRecord]
public partial class Cereal
{
    [CsvIgnore]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Mfr { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;

    public int Calories { get; set; }
    public int Protein { get; set; }
    public int Fat { get; set; }
    public int Sodium { get; set; }

    public decimal Fiber { get; set; }
    public decimal Carbo { get; set; }

    public int Sugars { get; set; }
    public int Potass { get; set; }
    public int Vitamins { get; set; }
    public int Shelf { get; set; }

    public decimal Weight { get; set; }
    public decimal Cups { get; set; }
    public decimal Rating { get; set; }
}