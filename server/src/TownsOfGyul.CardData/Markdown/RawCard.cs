namespace TownsOfGyul.CardData.Markdown;

// One "##Name##" block split into its "Field: value," lines, before any meaning is applied.
public sealed record RawCard(string Name, IReadOnlyDictionary<string, string> Fields)
{
    public string? Find(string field)
    {
        if (Fields.TryGetValue(field, out string? value))
        {
            return value;
        }

        return null;
    }
}
