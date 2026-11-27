## 1.0.3

- Settings changed while the game is running, for example in REPOConfig's in-game Mods menu, now take effect at once. Turning `Fix Minimap` off or on applies to the Backrooms level you are in. `Apply On Newer Backrooms` applies from the next level load.

## 1.0.2

- Fixes the minimap on Backrooms: valuables you look at are marked on it again. Backrooms 1.1.9 leaves invisible editor boxes ("Valuable Visualizer") around every valuable, and they made the game think something always blocked the view. The mod switches their colliders off when the level loads. Turn it off with `FixMinimap = false`.

## 1.0.1

- Added a link to the source code on GitHub. The fix itself is unchanged.

## 1.0.0

- First release. Fixes the Backrooms level failing to load ("level loading failed on this machine... Object reference not set to an instance of an object") by substituting a truck level point when the level doesn't register one.
- Acts only on the Backrooms level, and only for Backrooms 1.1.9 and older. On a newer Backrooms it stays off unless `ApplyOnNewerBackrooms = true` is set in `BepInEx/config/repo.backroomsloadfix.cfg`.
