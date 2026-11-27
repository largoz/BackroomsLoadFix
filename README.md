# Backrooms Load Fix

Unofficial, temporary fixes for Rogue's [Backrooms](https://thunderstore.io/c/repo/p/Rogue/Backrooms/) level on R.E.P.O.: on the current game version Backrooms 1.1.9 fails to load and drops you to the main menu, and valuables you look at never get marked on the minimap. This BepInEx plugin fixes both.

Download: [Thunderstore](https://thunderstore.io/c/repo/p/Largo/Backrooms_Load_Fix/). What it does and how the load fix turns itself off on a newer Backrooms is in [package/README.md](package/README.md).

## Layout

| Path | What it is |
|---|---|
| `src/` | The plugin. `BackroomsLoadFix.cs` holds the Harmony patches, `BackroomsVersion.cs` the version check, `ValuableVisualizers.cs` which colliders the minimap fix switches off |
| `tests/` | Tests for the version check and the minimap collider match (no game needed) |
| `package/` | Thunderstore files: manifest, icon, README, changelog |
| `tools/pack.py` | Checks the package and builds the Thunderstore zip |
| `tools/make_icon.py` | Makes the icon from Backrooms' original |

## Building

Needs the .NET SDK (8 or newer), a R.E.P.O. install and BepInEx 5 (an r2modman profile is fine).

```sh
dotnet build src -c Release \
  -p:GameManaged=<REPO>/REPO_Data/Managed \
  -p:BepCore=<profile>/BepInEx/core
dotnet run --project tests
python3 tools/pack.py --check && python3 tools/pack.py
```

The DLL lands in `build/`, the zip in `dist/`. `pack.py --check` refuses a package whose manifest version differs from `Plugin.Version` in the code or `<Version>` in the project.

## Credits

Backrooms and the original icon artwork are by Rogue. This fix isn't affiliated with Rogue.
