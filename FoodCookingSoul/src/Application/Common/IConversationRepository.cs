namespace FoodCookingSoul.Application.Common;

public record ConversationMessage(string Role, string Content);

public record ConversationThread(
    string Id,
    Guid RecipeId,
    Guid ChefId,
    List<ConversationMessage> Messages,
    bool IsComplete,
    DateTime UpdatedAt
);

public interface IConversationRepository
{
    Task<ConversationThread?> GetByRecipeIdAsync(Guid recipeId, CancellationToken ct = default);
    Task<ConversationThread> CreateAsync(Guid recipeId, Guid chefId, CancellationToken ct = default);
    Task UpdateAsync(ConversationThread thread, CancellationToken ct = default);
}
