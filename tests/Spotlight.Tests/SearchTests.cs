using Spotlight.Core;
using Xunit;
public class SearchTests
{
    private readonly AppEntry[] apps = [new("Notepad Plus", "a"), new("My Notepad", "b"), new("Notepad", "c"), new("Paint", "d")];
    [Fact] public void ExactThenPrefixThenSubstring() => Assert.Equal(new[] { "c", "a", "b" }, Search.Rank(apps, " NOTEPAD ").Select(x => x.Path));
    [Fact] public void NoMatch() => Assert.Empty(Search.Rank(apps, "missing"));
    [Fact] public void EmptyQuerySortedAndLimited() => Assert.Equal("b", Assert.Single(Search.Rank(apps, "", 1)).Path);

    [Fact]
    public void SameNameResultsUsePathToBreakTies()
    {
        AppEntry[] duplicates = [new("Notepad", "z"), new("NOTEPAD", "a")];
        Assert.Equal("a", Assert.Single(Search.Rank(duplicates, "notepad", 1)).Path);
    }
}
