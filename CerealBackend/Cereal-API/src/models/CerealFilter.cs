
namespace Cereal_API.src.models;

public class CerealFilter
{
    public string? Type { get; set; }
    public string? Mfr { get; set; }

    public int? Fat { get; set; }
    public int? Calories { get; set; }
    public int? Protein { get; set; }
    public int? Sodium { get; set; }
    public int? Sugars { get; set; }

    public decimal? MinRating { get; set; }
    public decimal? MaxRating { get; set; }

    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }
}