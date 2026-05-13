using FoodCookingSoul.Domain.ValueObjects;

namespace FoodCookingSoul.Domain.Entities;

public class Recipe
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid RestaurantId { get; set; }
    public Guid AuthorChefId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CuisineType { get; set; }
    public int? Serves { get; set; }
    public string? Notes { get; set; }
    public SfahScore? InitialScore { get; set; }
    public SfahScore? RefinedScore { get; set; }
    public string? Method { get; set; }
    public bool InSharedLibrary { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public Restaurant Restaurant { get; set; } = null!;
    public Chef AuthorChef { get; set; } = null!;
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    public ICollection<RecipeTechnique> RecipeTechniques { get; set; } = new List<RecipeTechnique>();
}
