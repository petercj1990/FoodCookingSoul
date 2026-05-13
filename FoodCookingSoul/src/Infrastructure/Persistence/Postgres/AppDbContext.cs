using FoodCookingSoul.Application.Common;
using FoodCookingSoul.Domain.Entities;
using FoodCookingSoul.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FoodCookingSoul.Infrastructure.Persistence.Postgres;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Chef> Chefs => Set<Chef>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<RestaurantMembership> RestaurantMemberships => Set<RestaurantMembership>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Technique> Techniques => Set<Technique>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();
    public DbSet<RecipeTechnique> RecipeTechniques => Set<RecipeTechnique>();
    public DbSet<Proposal> Proposals => Set<Proposal>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<RestaurantMembership>().HasKey(m => new { m.ChefId, m.RestaurantId });
        model.Entity<RecipeTechnique>().HasKey(rt => new { rt.RecipeId, rt.TechniqueId });

        var sfahConverter = new ValueConverter<SfahScore, string>(
            v => $"{v.Salt},{v.Fat},{v.Acid},{v.Heat}",
            s => ParseSfahScore(s));

        model.Entity<Ingredient>().Property(i => i.SfahProfile).HasConversion(sfahConverter);
        model.Entity<Technique>().Property(t => t.SfahProfile).HasConversion(sfahConverter);
        model.Entity<Recipe>().Property(r => r.InitialScore).HasConversion(sfahConverter!);
        model.Entity<Recipe>().Property(r => r.RefinedScore).HasConversion(sfahConverter!);
    }

    private static SfahScore ParseSfahScore(string s)
    {
        var parts = s.Split(',');
        return new SfahScore(float.Parse(parts[0]), float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3]));
    }
}
