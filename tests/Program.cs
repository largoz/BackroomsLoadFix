// Checks the Backrooms version gate on planted manifests and on the real installed one (path as argument).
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
        if (args.Length > 0)
            Expect("installed " + args[0], File.ReadAllText(args[0]), "1.1.9", true);
        Console.WriteLine(failures == 0 ? "ALL PASSED" : failures + " FAILED");
        return failures == 0 ? 0 : 1;
    }
}
