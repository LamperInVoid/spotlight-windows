# Validation

Reproduced on Windows with .NET SDK 10.0.400 on 24 November 2026.

| Command or check | Result |
|---|---|
| `dotnet restore tests/Spotlight.Tests/Spotlight.Tests.csproj --source https://api.nuget.org/v3/index.json` | Exit 0. |
| `dotnet test tests/Spotlight.Tests/Spotlight.Tests.csproj --no-restore` | Exit 0, 3 baseline tests passed. |
| `dotnet test tests/Spotlight.Tests/Spotlight.Tests.csproj --no-restore --logger "trx;LogFileName=spotlight.trx"` | Exit 0, 4 tests passed. Local evidence in `tests/Spotlight.Tests/TestResults/spotlight.trx`. |
| `dotnet build src/Spotlight/Spotlight.csproj -c Release --source <empty-local-source>` | Exit 0, zero warnings or errors. |
| `dotnet publish src/Spotlight/Spotlight.csproj -c Release -r win-x64 --self-contained false -o artifacts/publish --source <empty-local-source>` | Exit 0. |
| Start published `Spotlight.exe`, then call `WaitForInputIdle(5000)` | Process reached input idle and stayed alive at the check. Main window handle was zero at sampling. |

## Interactive Windows checks pending

- Verify indexing, keyboard navigation, Enter launch, Enter on Exit, Escape and clean shutdown.
- Verify Ctrl+Space toggle, registration conflict fallback and hotkey release on exit.
- Verify focus restoration, keyboard-only flow, multiple DPI settings and deleted shortcut handling.

Desktop automation attempted to open the published executable, but Windows exposed no targetable Spotlight window in this session. The interactive checklist above remains for a foreground Windows desktop.

## Interactive results — 24 November 2026

Started a second published instance while the original process was running. Observed the Ctrl+Space conflict dialog and dismissed it with Enter. In the fallback window, the search box had focus and a Start Menu search returned the expected 7-Zip shortcuts. Down and Up moved selection between both results. Enter opened 7-Zip. Escape allowed the window to be restored, and Shift+Tab followed by Enter on the focused Exit button closed Spotlight. Normal global Ctrl+Space activation did not reproduce with injected keystrokes. Mixed-DPI behavior and missing shortcut handling remain open.

### Foreground steps still needed

1. Run one published instance. With another app focused, press Ctrl+Space. Check that Spotlight appears with the query selected. Press Escape and check that focus returns to the previous app. Toggle twice and retry after Exit to check registration release.
2. Repeat on 100% and 150% scaling, or on two displays with different scaling. Check focus, text, clipping and result selection.
3. If convenient, use a deliberately broken temporary Start Menu shortcut and verify the launch error stays in the launcher.
