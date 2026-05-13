namespace FoodCookingSoul.Domain.Entities;

public class Chef
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string OAuthProvider { get; set; } = string.Empty;
    public string OAuthSubject { get; set; } = string.Empty;
    public Guid PersonalRestaurantId { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public Restaurant PersonalRestaurant { get; set; } = null!;
    public ICollection<RestaurantMembership> Memberships { get; set; } = new List<RestaurantMembership>();
}
