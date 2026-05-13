using FoodCookingSoul.Domain.ValueObjects;

namespace FoodCookingSoul.Application.Common;

public record UnknownIngredientProfile(string Name, SfahScore Score, string Reasoning);
public record UnknownTechniqueProfile(string Name, SfahScore Score, string Reasoning);

public interface IAnalysisService
{
    Task<UnknownIngredientProfile> ScoreIngredientAsync(string name, CancellationToken ct = default);
    Task<UnknownTechniqueProfile> ScoreTechniqueAsync(string name, CancellationToken ct = default);
    Task<string> GetNextConversationMessageAsync(
        Guid recipeId,
        List<ConversationMessage> history,
        int questionCap,
        CancellationToken ct = default);
}
