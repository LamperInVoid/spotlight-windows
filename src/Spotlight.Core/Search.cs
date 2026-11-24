namespace Spotlight.Core;
public sealed record AppEntry(string Name, string Path);
public static class Search
{
    public static IReadOnlyList<AppEntry> Rank(IEnumerable<AppEntry> entries, string query, int limit = 50)
    {
        query = query.Trim();
        return entries.Select(e => (Entry: e, Score: Score(e.Name, query)))
            .Where(x => x.Score >= 0).OrderByDescending(x => x.Score)
            .ThenBy(x => x.Entry.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Entry.Path, StringComparer.OrdinalIgnoreCase)
            .Take(limit).Select(x => x.Entry).ToArray();
    }
    private static int Score(string name, string query)
    {
        if (query.Length == 0) return 0;
        if (name.Equals(query, StringComparison.OrdinalIgnoreCase)) return 300;
        if (name.StartsWith(query, StringComparison.OrdinalIgnoreCase)) return 200;
        if (name.Contains(query, StringComparison.OrdinalIgnoreCase)) return 100;
        return -1;
    }
}
