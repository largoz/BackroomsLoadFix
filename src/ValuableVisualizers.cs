// Pure matching logic for the minimap fix, kept free of Unity/BepInEx so tests/ can compile and check it on its own.
//
// Why: a valuable is marked on the minimap when the player looks at it and a thin cast from the valuable to the camera
// hits nothing but the valuable and players (PhysGrabber.DiscoverLogic, triggers included). Backrooms 1.1.9's modules
// keep their editor helper boxes, "Valuable Visualizer - Small/Medium/...", as trigger colliders on the Default layer
// with the EditorOnly tag. Unity strips EditorOnly objects from the game's own build, but not from a mod's asset
// bundle, so in Backrooms every valuable sits inside one and is never discovered. Measured 2026-11-27: 220-239 of them
// per level; with them 0 of 8 valuables were discovered, with their colliders off 6 of 6, each marked on the map.
using System;

namespace BackroomsLoadFix
{
    internal static class ValuableVisualizers
    {
        internal const string EditorOnlyTag = "EditorOnly";
        internal const string NamePrefix = "Valuable Visualizer";

        // True for a collider that is one of those editor helper boxes.
        internal static bool IsVisualizer(string objectName, string tag, bool isTrigger) =>
            isTrigger && tag == EditorOnlyTag && objectName != null &&
            objectName.StartsWith(NamePrefix, StringComparison.Ordinal);
    }
}
