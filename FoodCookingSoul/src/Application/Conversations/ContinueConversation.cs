using FoodCookingSoul.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FoodCookingSoul.Application.Conversations;

public record ContinueConversationCommand(Guid RecipeId, Guid ChefId, string? ChefMessage) : IRequest<ConversationResponse>;
public record ConversationResponse(string AssistantMessage, bool IsComplete);

public class ContinueConversationHandler(
    IAppDbContext db,
    IConversationRepository conversations,
    IAnalysisService analysisService)
    : IRequestHandler<ContinueConversationCommand, ConversationResponse>
{
    public async Task<ConversationResponse> Handle(ContinueConversationCommand request, CancellationToken ct)
    {
        var recipe = await db.Recipes
            .Include(r => r.Restaurant)
            .FirstOrDefaultAsync(r => r.Id == request.RecipeId, ct)
            ?? throw new InvalidOperationException("Recipe not found");

        var thread = await conversations.GetByRecipeIdAsync(request.RecipeId, ct)
            ?? await conversations.CreateAsync(request.RecipeId, request.ChefId, ct);

        if (request.ChefMessage is not null)
            thread.Messages.Add(new ConversationMessage("user", request.ChefMessage));

        var cap = recipe.Restaurant.ConversationQuestionCap;
        var assistantMessage = await analysisService.GetNextConversationMessageAsync(
            request.RecipeId, thread.Messages, cap, ct);

        var userTurns = thread.Messages.Count(m => m.Role == "user");
        var isComplete = assistantMessage.Contains("[DONE]") || userTurns >= cap;
        var cleanedMessage = assistantMessage.Replace("[DONE]", "").Trim();

        thread.Messages.Add(new ConversationMessage("assistant", cleanedMessage));
        var updatedThread = thread with { IsComplete = isComplete, UpdatedAt = DateTime.UtcNow };
        await conversations.UpdateAsync(updatedThread, ct);

        return new ConversationResponse(cleanedMessage, isComplete);
    }
}
