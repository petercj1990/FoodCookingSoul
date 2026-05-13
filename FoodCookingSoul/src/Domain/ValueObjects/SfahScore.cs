namespace FoodCookingSoul.Domain.ValueObjects;

public record SfahScore(float Salt, float Fat, float Acid, float Heat)
{
    public static SfahScore Zero => new(0f, 0f, 0f, 0f);

    public SfahScore Add(SfahScore other, float weight = 1f) => new(
        Math.Clamp(Salt + other.Salt * weight, 0f, 1f),
        Math.Clamp(Fat + other.Fat * weight, 0f, 1f),
        Math.Clamp(Acid + other.Acid * weight, 0f, 1f),
        Math.Clamp(Heat + other.Heat * weight, 0f, 1f)
    );
}
