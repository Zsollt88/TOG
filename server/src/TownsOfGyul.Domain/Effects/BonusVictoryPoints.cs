namespace TownsOfGyul.Domain.Effects;

// Each targeted card gives this much extra VP in this round's Scoring (Chief Engineer, Enhanced furnace).
public sealed record BonusVictoryPoints(int PointsPerCard) : EffectAction
{
    public int PointsPerCard { get; } = EnsureNotNegative(PointsPerCard);

    private static int EnsureNotNegative(int points)
    {
        if (points < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PointsPerCard), points, "Bonus VP can not be negative.");
        }

        return points;
    }
}
