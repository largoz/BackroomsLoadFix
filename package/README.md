# Backrooms Load Fix

Unofficial, temporary fix for [Backrooms](https://thunderstore.io/c/repo/p/Rogue/Backrooms/) by Rogue.

On the current R.E.P.O. version the Backrooms level fails to load and drops you back to the main menu. With this mod it loads and plays normally.

It's only here until Rogue updates Backrooms: it works with Backrooms 1.1.9 and switches itself off on any newer version.

## The error

`BepInEx/LogOutput.log` shows:

```
level loading failed on this machine... Object reference not set to an instance of an object
```

On the current game version Backrooms 1.1.9 has no truck level point. The game needs one to place the first enemies, so `EnemyDirector.FirstSpawnPointAdd` throws and the level load is aborted.

## What it does

On the Backrooms level only, when the truck point is missing, it uses the level point nearest to the truck. Nothing else changes.

## Newer Backrooms

The mod reads the Backrooms version from its `manifest.json`. On 1.1.9 or older it's active. On a newer version it stays off and says so in the log. If a newer Backrooms still fails to load, set `ApplyOnNewerBackrooms = true` in `BepInEx/config/repo.backroomsloadfix.cfg`.

## Install

Only the host needs it. Tested with Backrooms 1.1.9 and BepInExPack 5.4.2305 on the R.E.P.O. build of 27 November 2026.

## Credits

Backrooms and its icon are by Rogue. The icon here is Rogue's original with a "FIX" mark. This mod isn't affiliated with Rogue.
