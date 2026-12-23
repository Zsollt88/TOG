namespace TownsOfGyul.Domain.Cards;

// One physical copy in a game; its state changes through "with", its identity never does.
public sealed record CardInstance(
    Guid InstanceId,
    string DefinitionId,
    Zone Zone,
    bool IsFaceUp,
    bool IsUsed,
    StatusFlags Status)
{
    public Guid InstanceId { get; } = EnsureNotEmpty(InstanceId);

    public string DefinitionId { get; } = EnsureNotBlank(DefinitionId);

    private static Guid EnsureNotEmpty(Guid instanceId)
    {
        if (instanceId == Guid.Empty)
        {
            throw new ArgumentException("A card instance needs a real id.", nameof(InstanceId));
        }

        return instanceId;
    }

    private static string EnsureNotBlank(string definitionId)
    {
        if (string.IsNullOrWhiteSpace(definitionId))
        {
            throw new ArgumentException("A card instance needs a definition id.", nameof(DefinitionId));
        }

        return definitionId;
    }
}
