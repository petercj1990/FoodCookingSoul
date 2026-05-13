using FoodCookingSoul.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodCookingSoul.Application.Common;

public interface IAppDbContext
{
    DbSet<Chef> Chefs { get; }
    DbSet<Restaurant> Restaurants { get; }
    DbSet<RestaurantMembership> RestaurantMemberships { get; }
    DbSet<Ingredient> Ingredients { get; }
    DbSet<Technique> Techniques { get; }
    DbSet<Recipe> Recipes { get; }
    DbSet<RecipeIngredient> RecipeIngredients { get; }
    DbSet<RecipeTechnique> RecipeTechniques { get; }
    DbSet<Proposal> Proposals { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
