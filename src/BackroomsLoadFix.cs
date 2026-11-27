// Backrooms Load Fix — temporary, unofficial fix for Rogue's Backrooms level on R.E.P.O.
//
// Cause: while a level loads, the host places the first enemies as far as possible from the truck and reads
// LevelGenerator.LevelPathTruck for that. Backrooms 1.1.9 registers no LevelPoint with Truck = true on the
// current game version, so EnemyDirector.FirstSpawnPointAdd throws a NullReferenceException and the game
// aborts the level load to the main menu ("level loading failed on this machine...").
//
// Fix: on the Backrooms level only, when LevelPathTruck is null, set it to the level point nearest the truck's
// safety spawn point. LevelPathTruck is read nowhere else in the game, so nothing else changes.
//
// The fix exists until Rogue fixes Backrooms: it is armed only for Backrooms versions up to
// BackroomsVersion.LastBroken. The version comes from the package's manifest.json next to Backrooms.dll, because
// the DLL's own BepInPlugin version is not kept in step (Backrooms 1.1.9 reports itself as 1.1.6).
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace BackroomsLoadFix
{
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "repo.backroomsloadfix";
        public const string Name = "Backrooms Load Fix";
        public const string Version = "1.0.1";

        private const string BackroomsLevelName = "Level - Backrooms";
        private const string BackroomsDllName = "Backrooms.dll";

        private static ManualLogSource log;
        private static FieldInfo fieldInStartRoom;
        private static ConfigEntry<bool> applyOnNewerBackrooms;
        private static bool? armed;

        private void Awake()
        {
            log = Logger;
            applyOnNewerBackrooms = Config.Bind("General", "ApplyOnNewerBackrooms", false,
                "The fix is armed only for Backrooms " + BackroomsVersion.LastBroken + " and older. On a newer Backrooms it " +
                "assumes the author fixed the level and stays off. Set this to true if a newer Backrooms still drops you to " +
                "the main menu while loading.");
            fieldInStartRoom = AccessTools.Field(typeof(LevelPoint), "inStartRoom");
            MethodInfo target = AccessTools.Method(typeof(EnemyDirector), "FirstSpawnPointAdd");
            if (target == null)
            {
                log.LogWarning("EnemyDirector.FirstSpawnPointAdd not found in this game version; the fix is inactive.");
                return;
            }
            new Harmony(Guid).Patch(target, prefix: new HarmonyMethod(typeof(Plugin), nameof(FirstSpawnPointAddPrefix)));
        }

        // Start runs after every plugin's Awake, so the Backrooms plugin is known by now.
        private void Start() => IsArmed();

        private static bool IsArmed()
        {
            if (armed.HasValue) return armed.Value;
            System.Version installed = FindBackroomsVersion(out string source);
            if (installed == null)
            {
                armed = true;
                log.LogWarning("Could not read the Backrooms version (" + source + "); the fix is armed.");
            }
            else if (BackroomsVersion.IsKnownBroken(installed))
            {
                armed = true;
                log.LogInfo("Backrooms " + installed + " found (" + source + "); the fix is armed.");
            }
            else if (applyOnNewerBackrooms.Value)
            {
                armed = true;
                log.LogWarning("Backrooms " + installed + " is newer than " + BackroomsVersion.LastBroken +
                               ", but ApplyOnNewerBackrooms = true; the fix is armed.");
            }
            else
            {
                armed = false;
                log.LogWarning("Backrooms " + installed + " is newer than " + BackroomsVersion.LastBroken +
                               "; assuming the author fixed it, so this fix stays off. You can probably remove this mod. " +
                               "If Backrooms still fails to load, set ApplyOnNewerBackrooms = true in BepInEx/config/" + Guid + ".cfg.");
            }
            return armed.Value;
        }

        private static System.Version FindBackroomsVersion(out string source)
        {
            PluginInfo backrooms = Chainloader.PluginInfos.Values.FirstOrDefault(p =>
                p.Location != null && string.Equals(Path.GetFileName(p.Location), BackroomsDllName, StringComparison.OrdinalIgnoreCase));
            if (backrooms == null)
            {
                source = "Backrooms is not loaded";
                return null;
            }
            string dir = Path.GetDirectoryName(backrooms.Location);
            foreach (string candidate in new[] { dir, Path.GetDirectoryName(dir) })
            {
                if (string.IsNullOrEmpty(candidate)) continue;
                string manifestPath = Path.Combine(candidate, "manifest.json");
                if (!File.Exists(manifestPath)) continue;
                System.Version found = BackroomsVersion.FromManifest(File.ReadAllText(manifestPath));
                if (found != null)
                {
                    source = manifestPath;
                    return found;
                }
            }
            source = "no Backrooms manifest.json next to " + backrooms.Location;
            return null;
        }

        private static bool InStartRoom(LevelPoint point) =>
            fieldInStartRoom != null && (bool)fieldInStartRoom.GetValue(point);

        private static void FirstSpawnPointAddPrefix()
        {
            LevelGenerator generator = LevelGenerator.Instance;
            if (generator == null || generator.LevelPathTruck != null || generator.LevelPathPoints == null) return;
            string level = RunManager.instance != null && RunManager.instance.levelCurrent != null
                ? RunManager.instance.levelCurrent.name
                : null;
            if (level != BackroomsLevelName || !IsArmed()) return;

            Vector3? anchor = TruckSafetySpawnPoint.instance != null
                ? TruckSafetySpawnPoint.instance.transform.position
                : (Vector3?)null;
            LevelPoint chosen = null;
            float best = float.MaxValue;
            int startRoomPoints = 0;
            foreach (LevelPoint point in generator.LevelPathPoints)
            {
                if (point == null) continue;
                bool inStart = InStartRoom(point);
                if (inStart) startRoomPoints++;
                // Without a truck anchor, prefer any start-room point, then any point at all.
                float score = anchor.HasValue ? Vector3.Distance(point.transform.position, anchor.Value) : (inStart ? 0f : 1f);
                if (score < best)
                {
                    best = score;
                    chosen = point;
                }
            }
            if (chosen == null) return;

            generator.LevelPathTruck = chosen;
            log.LogWarning("Level '" + level + "' has no truck level point (" + generator.LevelPathPoints.Count + " points, " +
                           startRoomPoints + " in the start room, truck safety spawn " + (anchor.HasValue ? "found" : "missing") +
                           "). Using '" + chosen.name + "' at " + chosen.transform.position.ToString("F1") + " instead.");
        }
    }
}
