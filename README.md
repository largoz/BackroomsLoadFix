# Backrooms Load Fix

Unofficial, temporary fix for Rogue's [Backrooms](https://thunderstore.io/c/repo/p/Rogue/Backrooms/) level on R.E.P.O.: on the current game version Backrooms 1.1.9 fails to load and drops you to the main menu. This BepInEx plugin makes it load.

Download: [Thunderstore](https://thunderstore.io/c/repo/p/Largo/Backrooms_Load_Fix/). What it does and how it turns itself off on a newer Backrooms is in [package/README.md](package/README.md).

## Layout

| Path | What it is |
|---|---|
| `src/` | The plugin. `BackroomsLoadFix.cs` holds the Harmony prefix, `BackroomsVersion.cs` the version check |
| `tests/` | Tests for the version check (no game needed) |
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

The DLL lands in `build/`, the zip in `dist/`. `pack.py --check` refuses a package whose manifest version differs from `Plugin.Version` in the code.

## Credits

Backrooms and the original icon artwork are by Rogue. This fix isn't affiliated with Rogue.
