using FoodCookingSoul.Application.Common;
using MongoDB.Driver;

namespace FoodCookingSoul.Infrastructure.Persistence.Mongo;

public class MongoConversationRepository(IMongoDatabase database) : IConversationRepository
{
    private readonly IMongoCollection<ConversationThread> _collection =
        database.GetCollection<ConversationThread>("conversations");

    public async Task<ConversationThread?> GetByRecipeIdAsync(Guid recipeId, CancellationToken ct = default)
    {
        var result = await _collection.Find(t => t.RecipeId == recipeId).FirstOrDefaultAsync(ct);
        return result;
    }

    public async Task<ConversationThread> CreateAsync(Guid recipeId, Guid chefId, CancellationToken ct = default)
    {
        var thread = new ConversationThread(
            Id: Guid.NewGuid().ToString(),
            RecipeId: recipeId,
            ChefId: chefId,
            Messages: new List<ConversationMessage>(),
            IsComplete: false,
            UpdatedAt: DateTime.UtcNow
        );
        await _collection.InsertOneAsync(thread, cancellationToken: ct);
        return thread;
    }

    public async Task UpdateAsync(ConversationThread thread, CancellationToken ct = default)
    {
        await _collection.ReplaceOneAsync(t => t.Id == thread.Id, thread, cancellationToken: ct);
    }
}
