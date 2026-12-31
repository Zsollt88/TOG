namespace TownsOfGyul.Domain.Effects;

// How many cards: exactly N, up to N, as many as the paid X, or every match.
public sealed record TargetCount(TargetCountKind Kind, int Number = 0)
{
    public static TargetCount All { get; } = new TargetCount(TargetCountKind.All);

    public static TargetCount EqualsX { get; } = new TargetCount(TargetCountKind.EqualsX);

    public int Number { get; } = EnsureNotNegative(Number);

    public static TargetCount Exactly(int number)
    {
        return new TargetCount(TargetCountKind.Exactly, number);
    }

    public static TargetCount UpTo(int number)
    {
        return new TargetCount(TargetCountKind.UpTo, number);
    }

    // The number of picks a payload must hold for this count, given the paid X.
    public int RequiredPicks(int x)
    {
        switch (Kind)
        {
            case TargetCountKind.Exactly:
                return Number;
            case TargetCountKind.EqualsX:
                return x;
            default:
                throw new InvalidOperationException($"An '{Kind}' count has no fixed number of picks.");
        }
    }

    private static int EnsureNotNegative(int number)
    {
        if (number < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Number), number, "A target count can not be negative.");
        }

        return number;
    }
}
