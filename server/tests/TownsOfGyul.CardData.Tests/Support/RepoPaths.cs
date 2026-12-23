namespace TownsOfGyul.CardData.Tests.Support;

// Finds the repository from the test output folder, so tests can read Cards/ directly.
public static class RepoPaths
{
    public static string Root()
    {
        DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            bool hasCards = Directory.Exists(Path.Combine(current.FullName, "Cards"));
            bool hasServer = Directory.Exists(Path.Combine(current.FullName, "server"));
            if (hasCards && hasServer)
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("The tests are not running inside the repository.");
    }

    public static string Cards()
    {
        return Path.Combine(Root(), "Cards");
    }
}
