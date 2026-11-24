# Architecture
WPF MainWindow owns native hotkey registration, keyboard input and shell launch. SearchViewModel exposes query, results and status through property change notifications. Catalog enumerates user and common Start Menu shortcuts on a background task. Spotlight.Core contains platform-independent deterministic ranking. Tests exercise ranking independently of WPF. No persistent index or network service is used.

Data flow: Start Menu → Catalog → ViewModel → Search.Rank → WPF results → explicit user launch. Search never executes query text. Native hotkey is released on close. Catalog skips reparse points and inaccessible directories.

The Exit button retains its keyboard action when focused. Search results use name and path as tie-breakers after relevance.
