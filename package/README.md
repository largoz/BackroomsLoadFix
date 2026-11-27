# Backrooms Load Fix

Unofficial, temporary fixes for [Backrooms](https://thunderstore.io/c/repo/p/Rogue/Backrooms/) by Rogue.

On the current R.E.P.O. version the Backrooms level fails to load and drops you back to the main menu. With this mod it loads and plays normally.

It also fixes the minimap: on Backrooms, valuables you look at never get marked on it.

The load fix is only here until Rogue updates Backrooms: it works with Backrooms 1.1.9 and switches itself off on any newer version.

## The error

`BepInEx/LogOutput.log` shows:

```
level loading failed on this machine... Object reference not set to an instance of an object
```

On the current game version Backrooms 1.1.9 has no truck level point. The game needs one to place the first enemies, so `EnemyDirector.FirstSpawnPointAdd` throws and the level load is aborted.

## What it does

On the Backrooms level only, when the truck point is missing, it uses the level point nearest to the truck. Nothing else changes.

## Newer Backrooms

The mod reads the Backrooms version from its `manifest.json`. On 1.1.9 or older it's active. On a newer version the load fix stays off and says so in the log. If a newer Backrooms still fails to load, set `ApplyOnNewerBackrooms = true` in `BepInEx/config/repo.backroomsloadfix.cfg`.

## Minimap

The game marks a valuable on the minimap when you look at it and nothing stands between it and you. Backrooms 1.1.9 leaves invisible editor boxes ("Valuable Visualizer") around every valuable, so the game always thinks the view is blocked. When the Backrooms level loads, the mod switches these boxes' colliders off. The base game's levels have no such boxes, so nothing relies on them.

This part works on any Backrooms version. To turn it off, set `FixMinimap = false`.

## Settings

Both settings are in `BepInEx/config/repo.backroomsloadfix.cfg`. With [REPOConfig](https://thunderstore.io/c/repo/p/REPOModding/REPOConfig/) installed they are also in the game's Mods menu, and changes there apply without restarting the game.

## Install

Only the host needs it for loading. The minimap fix works for each player who has the mod. Tested in single player with Backrooms 1.1.9 and BepInExPack 5.4.2305 on the R.E.P.O. build of 27 November 2026.

## Credits

Backrooms and its icon are by Rogue. The icon here is Rogue's original with a "FIX" mark. This mod isn't affiliated with Rogue.
