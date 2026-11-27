"""Validates the Thunderstore package files and builds the upload zip.

Usage:
  python3 tools/pack.py --check     validate only
  python3 tools/pack.py             validate, then write dist/<name>-<version>.zip
Run `dotnet build -c Release` in src/ first; the DLL is taken from build/.
"""
import json
import re
import struct
import sys
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PACKAGE = ROOT / "package"
DLL = ROOT / "build" / "BackroomsLoadFix.dll"
DLL_IN_ZIP = "BepInEx/plugins/BackroomsLoadFix/BackroomsLoadFix.dll"
SOURCE = ROOT / "src" / "BackroomsLoadFix.cs"
PROJECT = ROOT / "src" / "BackroomsLoadFix.csproj"
MAX_DESCRIPTION = 250
ICON_SIZE = (256, 256)


def png_size(path):
    with open(path, "rb") as f:
        head = f.read(24)
    if head[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError(f"{path} is not a PNG")
    return struct.unpack(">II", head[16:24])


def check():
    errors = []
    manifest = json.loads((PACKAGE / "manifest.json").read_text(encoding="utf-8"))
    for key in ("name", "version_number", "website_url", "description", "dependencies"):
        if key not in manifest:
            errors.append(f"manifest: missing '{key}'")
    if not re.fullmatch(r"[A-Za-z0-9_]+", manifest.get("name", "")):
        errors.append("manifest: name may contain only letters, digits and _")
    if not re.fullmatch(r"\d+\.\d+\.\d+", manifest.get("version_number", "")):
        errors.append("manifest: version_number must be major.minor.patch")
    if len(manifest.get("description", "")) > MAX_DESCRIPTION:
        errors.append(f"manifest: description is {len(manifest['description'])} chars, max {MAX_DESCRIPTION}")
    for dep in manifest.get("dependencies", []):
        if not re.fullmatch(r"[A-Za-z0-9_]+-[A-Za-z0-9_]+-\d+\.\d+\.\d+", dep):
            errors.append(f"manifest: dependency '{dep}' is not Namespace-Name-x.y.z")
    source_version = re.search(r'Version = "([^"]+)"', SOURCE.read_text(encoding="utf-8"))
    if not source_version or source_version.group(1) != manifest.get("version_number"):
        errors.append("manifest version_number does not match Plugin.Version in the source")
    project_version = re.search(r"<Version>([^<]+)</Version>", PROJECT.read_text(encoding="utf-8"))
    if not project_version or project_version.group(1) != manifest.get("version_number"):
        errors.append("manifest version_number does not match <Version> in src/BackroomsLoadFix.csproj")
    for name in ("icon.png", "README.md", "CHANGELOG.md"):
        if not (PACKAGE / name).is_file():
            errors.append(f"missing package/{name}")
    if (PACKAGE / "icon.png").is_file() and png_size(PACKAGE / "icon.png") != ICON_SIZE:
        errors.append(f"icon.png must be {ICON_SIZE[0]}x{ICON_SIZE[1]}")
    if not DLL.is_file():
        errors.append(f"missing {DLL} (build first)")
    return manifest, errors


def main():
    manifest, errors = check()
    for e in errors:
        print("ERROR:", e)
    if errors:
        sys.exit(1)
    print(f"ok: {manifest['name']} {manifest['version_number']}, description {len(manifest['description'])} chars")
    if "--check" in sys.argv:
        return
    out = ROOT / "dist" / f"{manifest['name']}-{manifest['version_number']}.zip"
    out.parent.mkdir(exist_ok=True)
    with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED) as z:
        for name in ("manifest.json", "icon.png", "README.md", "CHANGELOG.md"):
            z.write(PACKAGE / name, name)
        z.write(DLL, DLL_IN_ZIP)
    print("wrote", out)


if __name__ == "__main__":
    main()
