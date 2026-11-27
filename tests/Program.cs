// Checks the Backrooms version gate on planted manifests and on the real installed one (path as argument),
// and which colliders the minimap fix switches off.
using System;
using System.IO;
using BackroomsLoadFix;

static class Program
{
    static int failures;

    static void Expect(string label, string json, string version, bool? broken)
    {
        Version got = BackroomsVersion.FromManifest(json);
        string gotText = got == null ? "null" : got.ToString();
        bool? gotBroken = got == null ? (bool?)null : BackroomsVersion.IsKnownBroken(got);
        bool ok = gotText == (version ?? "null") && gotBroken == broken;
        if (!ok) failures++;
        Console.WriteLine((ok ? "ok   " : "FAIL ") + label + ": version=" + gotText + " broken=" + (gotBroken?.ToString() ?? "-"));
    }

    static void Visualizer(string label, string name, string tag, bool trigger, bool expected)
    {
        bool got = ValuableVisualizers.IsVisualizer(name, tag, trigger);
        bool ok = got == expected;
        if (!ok) failures++;
        Console.WriteLine((ok ? "ok   " : "FAIL ") + label + ": switched off=" + got);
    }

    static string Manifest(string name, string version) =>
        "{\n    \"name\": \"" + name + "\",\n    \"version_number\": \"" + version + "\",\n    \"dependencies\": []\n}";

    static int Main(string[] args)
    {
        Expect("1.1.9 (last broken)", Manifest("Backrooms", "1.1.9"), "1.1.9", true);
        Expect("1.1.8 (older)", Manifest("Backrooms", "1.1.8"), "1.1.8", true);
        Expect("1.2.0 (newer)", Manifest("Backrooms", "1.2.0"), "1.2.0", false);
        Expect("1.1.10 (newer, string-compare trap)", Manifest("Backrooms", "1.1.10"), "1.1.10", false);
        Expect("2.0.0 (newer)", Manifest("Backrooms", "2.0.0"), "2.0.0", false);
        Expect("other package", Manifest("Backrooms_Load_Fix", "1.0.0"), null, null);
        Expect("no version field", "{\"name\": \"Backrooms\"}", null, null);
        Expect("compact json", "{\"name\":\"Backrooms\",\"version_number\":\"1.1.9\"}", "1.1.9", true);
        Expect("null text", null, null, null);
        // The names and tag measured in the game on 2026-11-27.
        Visualizer("Small visualizer", "Valuable Visualizer - Small", "EditorOnly", true, true);
        Visualizer("Medium visualizer", "Valuable Visualizer - Medium", "EditorOnly", true, true);
        Visualizer("same name, normal tag", "Valuable Visualizer - Small", "Untagged", true, false);
        Visualizer("same name, solid collider", "Valuable Visualizer - Small", "EditorOnly", false, false);
        Visualizer("other EditorOnly trigger", "Room Volume", "EditorOnly", true, false);
        Visualizer("a valuable", "Valuable Pizza Box", "Phys Grab Object", false, false);
        Visualizer("lower-case name", "valuable visualizer - small", "EditorOnly", true, false);
        Visualizer("null name", null, "EditorOnly", true, false);
        if (args.Length > 0)
            Expect("installed " + args[0], File.ReadAllText(args[0]), "1.1.9", true);
        Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " FAILED");
        return failures == 0 ? 0 : 1;
    }
}
