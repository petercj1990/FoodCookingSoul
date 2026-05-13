namespace FoodCookingSoul.Domain.Entities;

public class RecipeTechnique
{
    public Guid RecipeId { get; set; }
    public Guid TechniqueId { get; set; }

    public Recipe Recipe { get; set; } = null!;
    public Technique Technique { get; set; } = null!;
}
