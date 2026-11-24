using System.ComponentModel;
using Spotlight.Core;
namespace Spotlight;
internal sealed class SearchViewModel : INotifyPropertyChanged
{
    private AppEntry[] entries = [];
    private string query = "", status = "Loading applications…";
    public event PropertyChangedEventHandler? PropertyChanged;
    public string Query { get => query; set { if (query == value) return; query = value; Notify(nameof(Query)); Refresh(); } }
    public string Status { get => status; set { status = value; Notify(nameof(Status)); } }
    public IReadOnlyList<AppEntry> Results { get; private set; } = [];
    public void SetEntries(AppEntry[] value) { entries = value; Refresh(); }
    private void Refresh() { Results = Search.Rank(entries, query); Notify(nameof(Results)); Status = $"{Results.Count} results · {entries.Length} indexed shortcuts"; }
    private void Notify(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
