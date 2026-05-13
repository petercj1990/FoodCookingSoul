namespace FoodCookingSoul.Domain.Entities;

public class RecipeIngredient
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid RecipeId { get; set; }
    public Guid IngredientId { get; set; }
    public float Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;

    public Recipe Recipe { get; set; } = null!;
    public Ingredient Ingredient { get; set; } = null!;
}
