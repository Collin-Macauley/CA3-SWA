# CA3-SWA: Near-Earth Asteroid Tracker

A Blazor WebAssembly app (.NET 8) that uses NASA's **Near Earth Object Web Service (NeoWs)** to show asteroids passing close to Earth.

Planned features:

- **Close Approaches**: search a date range (up to 7 days) to see asteroids passing Earth, with charts and a sortable, paged table.
- **Asteroid Details**: look up an asteroid by ID to see its size, orbit and close-approach history, or browse NASA's catalogue.

Live app: _coming soon_

## Run it locally

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Get a free key at <https://api.nasa.gov>.
3. Copy `src/NeoTracker.Client/appsettings.Development.example.json` to `src/NeoTracker.Client/wwwroot/appsettings.Development.json` and paste in your key (this file is git-ignored).
4. Run:

   ```bash
   dotnet run --project src/NeoTracker.Client
   ```

   Then open <http://localhost:5209>.
