# Spotlight Search for Windows

A fresh WPF reconstruction of a keyboard-driven application launcher. This is an unreleased development build, not recovered original source.

## Requirements
Windows 10/11 compatible with .NET 10, .NET 10 SDK. No external runtime packages beyond WPF.

## Run
```powershell
dotnet run --project src/Spotlight/Spotlight.csproj
```
Search Start Menu shortcuts by name. Ctrl+Space toggles the launcher, arrows select, Enter launches, Escape hides. Exit closes the process. If the shortcut is occupied, the window remains on the taskbar. Restart to refresh the catalog.

## Test and publish
```powershell
dotnet test tests/Spotlight.Tests/Spotlight.Tests.csproj
dotnet publish src/Spotlight/Spotlight.csproj -c Release -r win-x64 --self-contained false -o artifacts/publish
```
Published binaries require the .NET 10 Desktop Runtime. See [validation](docs/VALIDATION.md) and [architecture](docs/ARCHITECTURE.md).

## Limitations
Only Start Menu .lnk shortcuts are indexed; file content, Store-only apps without shortcuts, fuzzy search, plugins and history are not implemented. No telemetry or network requests are implemented. Shortcut targets are trusted as local user/system configuration; launching them can execute programs.

## License
Project code is licensed under MIT. See LICENSE.
