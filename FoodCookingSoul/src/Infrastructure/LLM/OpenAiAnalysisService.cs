using System.Text.Json;
using FoodCookingSoul.Application.Common;
using FoodCookingSoul.Domain.ValueObjects;
using OpenAI.Chat;

namespace FoodCookingSoul.Infrastructure.LLM;

public class OpenAiAnalysisService(ChatClient chatClient) : IAnalysisService
{
    private const string SfahSystemPrompt = """
        You are a culinary analyst specializing in the Salt, Fat, Acid, Heat framework.
        When asked to score an ingredient or technique, respond with valid JSON only:
        { "salt": 0.0, "fat": 0.0, "acid": 0.0, "heat": 0.0, "reasoning": "..." }
        Each value is a float between 0 and 1. Be precise and consistent.
        """;

    private const string ConversationSystemPrompt = """
        You are a culinary interviewer helping to understand how a recipe is prepared.
        Ask one focused question at a time about techniques, quantities, or order of operations
        that would help refine the recipe's Salt, Fat, Acid, Heat profile.
        When you have enough information, end your message with [DONE].
        Never ask more than the allowed number of questions.
        """;

    public async Task<UnknownIngredientProfile> ScoreIngredientAsync(string name, CancellationToken ct = default)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(SfahSystemPrompt),
            new UserChatMessage($"Score this ingredient: {name}")
        };

        var response = await chatClient.CompleteChatAsync(messages, cancellationToken: ct);
        return ParseSfahResponse<UnknownIngredientProfile>(response.Value.Content[0].Text, name, isIngredient: true);
    }

    public async Task<UnknownTechniqueProfile> ScoreTechniqueAsync(string name, CancellationToken ct = default)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(SfahSystemPrompt),
            new UserChatMessage($"Score this cooking technique: {name}")
        };

        var response = await chatClient.CompleteChatAsync(messages, cancellationToken: ct);
        return ParseSfahResponse<UnknownTechniqueProfile>(response.Value.Content[0].Text, name, isIngredient: false);
    }

    public async Task<string> GetNextConversationMessageAsync(
        Guid recipeId,
        List<ConversationMessage> history,
        int questionCap,
        CancellationToken ct = default)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(ConversationSystemPrompt + $"\nMaximum questions: {questionCap}.")
        };

        foreach (var msg in history)
            messages.Add(msg.Role == "user"
                ? new UserChatMessage(msg.Content)
                : new AssistantChatMessage(msg.Content));

        var response = await chatClient.CompleteChatAsync(messages, cancellationToken: ct);
        return response.Value.Content[0].Text;
    }

    private static T ParseSfahResponse<T>(string json, string name, bool isIngredient)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var score = new SfahScore(
            root.GetProperty("salt").GetSingle(),
            root.GetProperty("fat").GetSingle(),
            root.GetProperty("acid").GetSingle(),
            root.GetProperty("heat").GetSingle()
        );
        var reasoning = root.GetProperty("reasoning").GetString() ?? string.Empty;

        return isIngredient
            ? (T)(object)new UnknownIngredientProfile(name, score, reasoning)
            : (T)(object)new UnknownTechniqueProfile(name, score, reasoning);
    }
}
