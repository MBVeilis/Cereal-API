
namespace Cereal_API.src.models;

public class CerealFilter
{
    // Category filters
    public string? Type { get; set; }
    public string? Mfr { get; set; }

    // Numeric filters
    public int? Calories { get; set; }
    public string? CaloriesOperator { get; set; }

    public int? Protein { get; set; }
    public string? ProteinOperator { get; set; }

    public int? Fat { get; set; }
    public string? FatOperator { get; set; }

    public int? Sodium { get; set; }
    public string? SodiumOperator { get; set; }

    public int? Sugars { get; set; }
    public string? SugarsOperator { get; set; }

    public int? Potass { get; set; }
    public string? PotassOperator { get; set; }

    public int? Vitamins { get; set; }
    public string? VitaminsOperator { get; set; }

    public int? Shelf { get; set; }
    public string? ShelfOperator { get; set; }

    public decimal? Fiber { get; set; }
    public string? FiberOperator { get; set; }

    public decimal? Carbo { get; set; }
    public string? CarboOperator { get; set; }

    public decimal? Weight { get; set; }
    public string? WeightOperator { get; set; }

    public decimal? Cups { get; set; }
    public string? CupsOperator { get; set; }

    public decimal? Rating { get; set; }
    public string? RatingOperator { get; set; }

    // Existing rating range filters
    public decimal? MinRating { get; set; }
    public decimal? MaxRating { get; set; }

    // Sorting
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }
}