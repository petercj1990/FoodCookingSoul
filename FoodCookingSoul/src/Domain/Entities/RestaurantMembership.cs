using FoodCookingSoul.Domain.Enums;

namespace FoodCookingSoul.Domain.Entities;

public class RestaurantMembership
{
    public Guid ChefId { get; set; }
    public Guid RestaurantId { get; set; }
    public RestaurantRole Role { get; set; }
    public DateTime JoinedAt { get; init; } = DateTime.UtcNow;

    public Chef Chef { get; set; } = null!;
    public Restaurant Restaurant { get; set; } = null!;
}
