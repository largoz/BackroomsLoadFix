## 1.0.1

- Added a link to the source code on GitHub. The fix itself is unchanged.

## 1.0.0

- First release. Fixes the Backrooms level failing to load ("level loading failed on this machine... Object reference not set to an instance of an object") by substituting a truck level point when the level doesn't register one.
- Acts only on the Backrooms level, and only for Backrooms 1.1.9 and older. On a newer Backrooms it stays off unless `ApplyOnNewerBackrooms = true` is set in `BepInEx/config/repo.backroomsloadfix.cfg`.
