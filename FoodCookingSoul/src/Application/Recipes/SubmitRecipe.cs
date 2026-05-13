using FoodCookingSoul.Application.Common;
using FoodCookingSoul.Domain.Entities;
using MediatR;

namespace FoodCookingSoul.Application.Recipes;

public record RecipeIngredientInput(string IngredientName, float Quantity, string Unit);
public record SubmitRecipeCommand(
    Guid AuthorChefId,
    Guid RestaurantId,
    string Name,
    List<RecipeIngredientInput> Ingredients,
    List<string> TechniqueNames,
    string? CuisineType,
    int? Serves,
    string? Notes
) : IRequest<Guid>;

public class SubmitRecipeHandler(IAppDbContext db) : IRequestHandler<SubmitRecipeCommand, Guid>
{
    public async Task<Guid> Handle(SubmitRecipeCommand request, CancellationToken ct)
    {
        var recipe = new Recipe
        {
            AuthorChefId = request.AuthorChefId,
            RestaurantId = request.RestaurantId,
            Name = request.Name,
            CuisineType = request.CuisineType,
            Serves = request.Serves,
            Notes = request.Notes
        };

        db.Recipes.Add(recipe);
        await db.SaveChangesAsync(ct);
        return recipe.Id;
    }
}
