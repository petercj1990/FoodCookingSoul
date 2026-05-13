using FoodCookingSoul.Application.Common;
using FoodCookingSoul.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodCookingSoul.Application.Analysis;

public record AnalyzeRecipeCommand(Guid RecipeId) : IRequest<SfahScore>;

public class AnalyzeRecipeHandler(IAppDbContext db, IAnalysisService analysisService)
    : IRequestHandler<AnalyzeRecipeCommand, SfahScore>
{
    public async Task<SfahScore> Handle(AnalyzeRecipeCommand request, CancellationToken ct)
    {
        var recipe = await db.Recipes
            .Include(r => r.RecipeIngredients).ThenInclude(ri => ri.Ingredient)
            .Include(r => r.RecipeTechniques).ThenInclude(rt => rt.Technique)
            .FirstOrDefaultAsync(r => r.Id == request.RecipeId, ct)
            ?? throw new InvalidOperationException("Recipe not found");

        var score = SfahScore.Zero;

        foreach (var ri in recipe.RecipeIngredients)
        {
            var ingredient = ri.Ingredient;
            if (ingredient.SfahProfile == SfahScore.Zero && !ingredient.IsLlmGenerated)
            {
                var profile = await analysisService.ScoreIngredientAsync(ingredient.Name, ct);
                ingredient.SfahProfile = profile.Score;
                ingredient.LlmReasoning = profile.Reasoning;
                ingredient.IsLlmGenerated = true;
            }
            score = score.Add(ingredient.SfahProfile);
        }

        foreach (var rt in recipe.RecipeTechniques)
        {
            var technique = rt.Technique;
            if (technique.SfahProfile == SfahScore.Zero && !technique.IsLlmGenerated)
            {
                var profile = await analysisService.ScoreTechniqueAsync(technique.Name, ct);
                technique.SfahProfile = profile.Score;
                technique.LlmReasoning = profile.Reasoning;
                technique.IsLlmGenerated = true;
            }
            score = score.Add(technique.SfahProfile);
        }

        recipe.InitialScore = score;
        await db.SaveChangesAsync(ct);
        return score;
    }
}
