# Audit report

24 November 2026. Scope covers launcher source and the restored test dependency graph.

- `dotnet nuget list source --format Short` exited 0. The only enabled source was NuGet.org. Restore used its HTTPS v3 endpoint explicitly.
- `dotnet list tests/Spotlight.Tests/Spotlight.Tests.csproj package --include-transitive --no-restore` exited 0. Direct packages resolved to Microsoft.NET.Test.Sdk 17.14.1, xUnit 2.9.3 and xunit.runner.visualstudio 3.1.1. The WPF app declares no external NuGet packages. Dependency license review remains open.
- Medium, local execution trust boundary. The catalog enumerates Start Menu shortcuts and skips reparse points. Shell execution requires selection and an explicit user action. Shortcut targets are trusted local configuration. Interactive validation remains open.
- Keyboard usability. Enter on a focused Exit button could invoke the selected result. The handler now closes the launcher when Exit has focus.
- The approved MIT license is included. Remote publication awaits authorization.
- `dotnet list tests/Spotlight.Tests/Spotlight.Tests.csproj package --vulnerable --include-transitive --no-restore` exited 0. NuGet.org reported no advisories for this resolved test graph. License review remains open.
- Added NuGet lock files for the test restore. Restoring with --use-lock-file and rerunning the four tests both exited 0.
- Test graph license examples from installed NuGet metadata: Microsoft.NET.Test.Sdk and Newtonsoft.Json MIT, xUnit and xunit.runner.visualstudio Apache-2.0. Locked Release restore and test both exited 0.
- The owner accepted the documented deferred checks for scheduling. Release limitations continue to apply.
