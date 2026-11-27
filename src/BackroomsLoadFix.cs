// Backrooms Load Fix — temporary, unofficial fixes for Rogue's Backrooms level on R.E.P.O.
//
// 1. Loading. Cause: while a level loads, the host places the first enemies as far as possible from the truck and reads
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
//
// 2. Minimap: valuables are never marked on it, because editor helper colliders block the game's line-of-sight check
// (see ValuableVisualizers.cs). Fix: when the Backrooms level has finished generating, switch those colliders off.
// This part does not depend on the Backrooms version: where there are no such colliders it finds nothing.
using System;
using System.Collections.Generic;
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
        public const string Version = "1.0.3";

        private const string BackroomsLevelName = "Level - Backrooms";
        private const string BackroomsDllName = "Backrooms.dll";

        private static ManualLogSource log;
        private static FieldInfo fieldInStartRoom;
        private static ConfigEntry<bool> applyOnNewerBackrooms;
        private static ConfigEntry<bool> fixMinimap;
        private static bool? armed;
        private static readonly List<Collider> switchedOffColliders = new List<Collider>();

        private void Awake()
        {
            log = Logger;
            applyOnNewerBackrooms = Config.Bind("General", "ApplyOnNewerBackrooms", false,
                "The fix is armed only for Backrooms " + BackroomsVersion.LastBroken + " and older. On a newer Backrooms it " +
                "assumes the author fixed the level and stays off. Set this to true if a newer Backrooms still drops you to " +
                "the main menu while loading.");
            fixMinimap = Config.Bind("Minimap", "FixMinimap", true,
                "Switch off the invisible editor boxes (\"Valuable Visualizer\") that Backrooms leaves around every valuable. " +
                "They stop the game from marking valuables you look at on the minimap. Works on any Backrooms version.");
            // In-game config menus (REPOConfig) set values while the game runs: apply them without a restart.
            applyOnNewerBackrooms.SettingChanged += (sender, args) => { armed = null; IsArmed(); };
            fixMinimap.SettingChanged += (sender, args) => OnFixMinimapChanged();
            fieldInStartRoom = AccessTools.Field(typeof(LevelPoint), "inStartRoom");
            var harmony = new Harmony(Guid);
            MethodInfo target = AccessTools.Method(typeof(EnemyDirector), "FirstSpawnPointAdd");
            if (target == null)
                log.LogWarning("EnemyDirector.FirstSpawnPointAdd not found in this game version; the load fix is inactive.");
            else
                harmony.Patch(target, prefix: new HarmonyMethod(typeof(Plugin), nameof(FirstSpawnPointAddPrefix)));
            MethodInfo levelReady = AccessTools.Method(typeof(SemiFunc), nameof(SemiFunc.OnLevelGenDone));
            if (levelReady == null)
                log.LogWarning("SemiFunc.OnLevelGenDone not found in this game version; the minimap fix is inactive.");
            else
                harmony.Patch(levelReady, postfix: new HarmonyMethod(typeof(Plugin), nameof(LevelReadyPostfix)));
        }

        private static string CurrentLevelName() =>
            RunManager.instance != null && RunManager.instance.levelCurrent != null ? RunManager.instance.levelCurrent.name : null;

        // Runs on every machine when a level has finished generating; discovery is checked by each player's own game.
        // An exception here would surface in the game's level load and abort it, so none may escape.
        private static void LevelReadyPostfix()
        {
            try { SwitchOffVisualizers(); }
            catch (Exception e) { log.LogError("Minimap fix failed, the level is unaffected: " + e); }
        }

        // FixMinimap changed in game: act on the Backrooms level that is loaded now, if any.
        private static void OnFixMinimapChanged()
        {
            try
            {
                if (CurrentLevelName() != BackroomsLevelName || !LevelGenerator.Instance || !LevelGenerator.Instance.Generated)
                    return;
                if (fixMinimap.Value) SwitchOffVisualizers();
                else SwitchVisualizersBackOn();
            }
            catch (Exception e) { log.LogError("Minimap fix failed to apply the new setting: " + e); }
        }

        private static void SwitchVisualizersBackOn()
        {
            int back = 0;
            foreach (Collider c in switchedOffColliders)
            {
                if (!c) continue;
                c.enabled = true;
                back++;
            }
            switchedOffColliders.Clear();
            log.LogInfo("Minimap: FixMinimap turned off; switched " + back + " editor colliders back on.");
        }

        private static void SwitchOffVisualizers()
        {
            if (!fixMinimap.Value || CurrentLevelName() != BackroomsLevelName) return;
            switchedOffColliders.RemoveAll(c => !c);   // the previous level's are destroyed with it
            int switchedOff = 0, otherEditorOnly = 0;
            foreach (Collider c in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (ValuableVisualizers.IsVisualizer(c.name, c.tag, c.isTrigger))
                {
                    if (!c.enabled) continue;
                    c.enabled = false;
                    switchedOffColliders.Add(c);
                    switchedOff++;
                }
                else if (c.CompareTag(ValuableVisualizers.EditorOnlyTag))
                    otherEditorOnly++;
            }
            log.LogInfo("Minimap: switched off " + switchedOff + " '" + ValuableVisualizers.NamePrefix + "' editor colliders on Backrooms" +
                        (otherEditorOnly > 0 ? "; left " + otherEditorOnly + " other EditorOnly colliders alone" : "") + ".");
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
            string level = CurrentLevelName();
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
