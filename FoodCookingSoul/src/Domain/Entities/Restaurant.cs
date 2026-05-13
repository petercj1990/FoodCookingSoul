namespace FoodCookingSoul.Domain.Entities;

public class Restaurant
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public bool IsPersonal { get; init; }
    public int ConversationQuestionCap { get; set; } = 8;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public ICollection<RestaurantMembership> Memberships { get; set; } = new List<RestaurantMembership>();
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public ICollection<Proposal> Proposals { get; set; } = new List<Proposal>();
}
