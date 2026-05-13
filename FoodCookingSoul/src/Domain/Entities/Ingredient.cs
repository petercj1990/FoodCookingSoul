using FoodCookingSoul.Domain.ValueObjects;

namespace FoodCookingSoul.Domain.Entities;

public class Ingredient
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public SfahScore SfahProfile { get; set; } = SfahScore.Zero;
    public bool IsLlmGenerated { get; set; }
    public string? LlmReasoning { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
