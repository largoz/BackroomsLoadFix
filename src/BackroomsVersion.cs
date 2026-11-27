// Pure version logic, kept free of Unity/BepInEx so tests/ can compile and check it on its own.
using System.Text.RegularExpressions;

namespace BackroomsLoadFix
{
    internal static class BackroomsVersion
    {
        internal const string PackageName = "Backrooms";
        internal static readonly System.Version LastBroken = new System.Version(1, 1, 9);

        private static readonly Regex NameField = new Regex("\"name\"\\s*:\\s*\"([^\"]*)\"");
        private static readonly Regex VersionField = new Regex("\"version_number\"\\s*:\\s*\"([0-9]+\\.[0-9]+\\.[0-9]+)\"");

        // The version from a Thunderstore manifest.json, or null when it is not the Backrooms package.
        internal static System.Version FromManifest(string json)
        {
            if (json == null) return null;
            Match name = NameField.Match(json);
            Match version = VersionField.Match(json);
            if (!name.Success || name.Groups[1].Value != PackageName || !version.Success) return null;
            return new System.Version(version.Groups[1].Value);
        }

        internal static bool IsKnownBroken(System.Version installed) => installed <= LastBroken;
    }
}
