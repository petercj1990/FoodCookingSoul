using FoodCookingSoul.Domain.Enums;

namespace FoodCookingSoul.Domain.Entities;

public class Proposal
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid RecipeId { get; set; }
    public Guid RestaurantId { get; set; }
    public Guid ProposingChefId { get; set; }
    public ProposalStatus Status { get; set; } = ProposalStatus.Pending;
    public string? ReviewNote { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    public Recipe Recipe { get; set; } = null!;
    public Restaurant Restaurant { get; set; } = null!;
    public Chef ProposingChef { get; set; } = null!;
}
