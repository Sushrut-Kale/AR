"""Validate the repository inputs without a Unity license. Run with Python 3.9+."""
import json
import re
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "Assets"
MUSEUM = ASSETS / "MuseAR"
CATALOG = MUSEUM / "Data/Resources/MuseumCatalog"
ERRORS = []


def check(condition, message):
    if not condition:
        ERRORS.append(message)


def read(path):
    return path.read_text(encoding="utf-8-sig")


def field(text, name):
    match = re.search(r"^  " + re.escape(name) + r": *(.*)$", text, re.M)
    if not match:
        return ""
    value = match.group(1).strip()
    return json.loads(value) if value.startswith('"') else value


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def validate():
    guids = {}
    for meta in ASSETS.rglob("*.meta"):
        match = re.search(r"^guid: ([a-f0-9]{32})$", read(meta), re.M)
        if match:
            value = match[1]
            check(value not in guids, f"Duplicate asset GUID in {meta}")
            guids[value] = meta
    for path in [MUSEUM, *MUSEUM.rglob("*")]:
        if path.suffix != ".meta":
            check(Path(str(path) + ".meta").is_file(), f"Missing meta for {path}")
    scene = MUSEUM / "Scenes/Museum.unity"
    settings = read(ROOT / "ProjectSettings/EditorBuildSettings.asset")
    check("  - enabled: 1\n    path: Assets/MuseAR/Scenes/Museum.unity" in settings, "Missing museum startup scene")
    check(re.search(r"^guid: (\w+)$", read(Path(str(scene) + ".meta")), re.M)[1] in settings, "Startup scene GUID mismatch")
    for path in [scene, *MUSEUM.rglob("*.prefab")]:
        text = read(path)
        ids = re.findall(r"^--- !u!\d+ &(\d+)", text, re.M)
        check(len(set(ids)) == len(ids), f"Duplicate local IDs in {path.name}")
        for ref in re.findall(r"\{fileID: (\d+)\}", text):
            check(ref == "0" or ref in ids, f"Dangling local reference {ref} in {path.name}")
    script_guid = re.search(r"^guid: (\w+)$", read(MUSEUM / "Scripts/Exhibits/ExhibitData.cs.meta"), re.M)[1]
    check(re.search(r"^guid: (\w+)$", read(MUSEUM / "Scripts/Core/MuseumApp.cs.meta"), re.M)[1] in read(scene), "Missing app root")
    ids, targets = set(), set()
    for path in sorted(CATALOG.glob("*.asset")):
        data = read(path)
        item = field(data, "exhibitId")
        check(item and item not in ids, f"Duplicate or empty exhibit ID in {path.name}")
        ids.add(item)
        check(script_guid in data and field(data, "displayName"), f"Invalid exhibit definition {item}")
        model = field(data, "modelResource")
        db = field(data, "databasePath")
        marker = field(data, "targetName")
        if model:
            resources = [p for folder in ASSETS.rglob("Resources") for p in (folder / model).parent.glob(Path(model).name + ".*")
                         if p.suffix.lower() in (".fbx", ".prefab", ".obj")]
            check(len(resources) == 1, f"Unresolved or ambiguous model for {item}")
        if db or marker:
            xml = ASSETS / "StreamingAssets" / db
            check(bool(model) and (db, marker) not in targets, f"Invalid or repeated marker for {item}")
            targets.add((db, marker))
            names = {n.attrib["name"] for n in ET.parse(xml).iter("ImageTarget")}
            check(marker in names and xml.with_suffix(".dat").stat().st_size > 0, f"Invalid target pair for {item}")
        for ref in re.findall(r"guid: ([a-f0-9]{32})", data):
            check(ref in guids, f"Missing asset reference in {item}")
    check(len(targets) >= 4, "Expected at least four runnable exhibit bindings")
    check(not re.search(r"(?im)^\s*\w*LicenseKey:[ \t]*\S.+$", read(ROOT / "VuforiaConfiguration.asset.example")), "Template needs empty key fields")
    generated = ["Assets/Resources/VuforiaConfiguration.asset", "Assets/VuforiaLicense.cs", "swayam bio.apk", ".env"]
    for path in generated:
        check(subprocess.run(["git", "check-ignore", "-q", path], cwd=ROOT).returncode == 0, f"Missing ignore for {path}")
    local = ASSETS / "Resources/VuforiaConfiguration.asset"
    if local.exists():
        keys = [v.strip().encode() for v in re.findall(r"(?im)^\s*\w*LicenseKey:[ \t]*([^\r\n]{8,})$", read(local))]
        if keys:
            paths = git("ls-files", "-co", "--exclude-standard", "-z").decode().split("\0")
            for name in filter(None, paths):
                path = ROOT / name
                if path.is_file():
                    # Scan all publishable files, including binary assets. Do not print credentials.
                    with path.open("rb") as stream:
                        tail = b""
                        overlap = max(map(len, keys)) - 1
                        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
                            block = tail + chunk
                            check(not any(key in block for key in keys), f"Local license appears in {name}")
                            tail = block[-overlap:]
    print(f"Checked {len(ids)} exhibits, {len(targets)} marker bindings, scene and prefab references, metadata and local key exclusions.")


if __name__ == "__main__":
    validate()
    for error in ERRORS:
        print(error, file=sys.stderr)
    sys.exit(1 if ERRORS else 0)

