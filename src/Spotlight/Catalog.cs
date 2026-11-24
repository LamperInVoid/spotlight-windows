using System.IO;
using Spotlight.Core;
namespace Spotlight;
internal static class Catalog
{
    public static AppEntry[] Load()
    {
        var entries = new List<AppEntry>();
        foreach (var folder in new[] { Environment.SpecialFolder.StartMenu, Environment.SpecialFolder.CommonStartMenu })
        {
            var root = Environment.GetFolderPath(folder);
            if (!Directory.Exists(root)) continue;
            var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
            try
            {
                foreach (var path in Directory.EnumerateFiles(root, "*.lnk", options))
                    entries.Add(new AppEntry(Path.GetFileNameWithoutExtension(path), path));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        return entries.DistinctBy(e => e.Path, StringComparer.OrdinalIgnoreCase).ToArray();
    }
}
