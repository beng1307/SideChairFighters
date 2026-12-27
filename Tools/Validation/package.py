#!/usr/bin/env python3
"""Verify a complete private ZIP independently of the Unity build process."""
import argparse
import hashlib
import json
from pathlib import Path, PurePosixPath
from zipfile import ZipFile

parser = argparse.ArgumentParser()
parser.add_argument("archive", type=Path)
args = parser.parse_args()
archive = args.archive
digest = hashlib.sha256(archive.read_bytes()).hexdigest()
expected = Path(str(archive) + ".sha256").read_text().split()[0]
if digest != expected:
    raise SystemExit("SHA-256 stimmt nicht überein.")
repo = Path(__file__).resolve().parents[2]
prefix = "SideChairFighters_Data/StreamingAssets/"
voice = repo / "My project/Assets/StreamingAssets"
needed = {prefix + f.relative_to(voice).as_posix() for f in voice.rglob("*")
          if f.is_file() and f.suffix != ".meta"}
files = {"SideChairFighters.exe", "SideChairFighters_Data/data.unity3d", "UnityPlayer.dll",
         "SideChairFighters_Data/Plugins/x86_64/steam_api64.dll", "SideChairFighters_Data/Managed/SCF.dll",
         "SideChairFighters_Data/Managed/com.rlabrecque.steamworks.net.dll", "build-info.json",
         "steam_appid.txt", "Steam-NOTICE.txt", "Steamworks.NET-LICENSE.md", "LIESMICH.txt",
         "MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll"}
patterns = [p.encode(enc) for p in ("C:/Users/", "C:/SideChairFighterss/", "C:/SideChairFighters/")
            for enc in ("utf-8", "utf-16-le")]
with ZipFile(archive) as bundle:
    names = bundle.namelist()
    missing = (needed | files) - set(names)
    if missing or len(set(n.lower() for n in names)) != len(names):
        raise SystemExit("Doppelte Einträge oder Pflichtdateien fehlen " + str(missing))
    info = json.loads(bundle.read("build-info.json"))
    if archive.name != "SideChairFighters-FriendTest-" + info["build"] + "-Win64.zip":
        raise SystemExit("Abweichende Build-Kennung")
    if bundle.read("steam_appid.txt").strip() != b"480" or info["privateAppId"] != 480:
        raise SystemExit("Ungültiges Testprofil")
    model_files = ("README", "am/final.mdl", "graph/HCLr.fst", "graph/Gr.fst")
    for field, model in (("model", "vosk-model-small-de-0.15"), ("englishModel", "vosk-model-small-en-us-0.15")):
        model_root = prefix + "SideChairFighters/Voice/" + model + "/"
        if info.get(field) != model or not all(model_root + path in needed for path in model_files):
            raise SystemExit("Sprachmodell und Build-Metadaten stimmen nicht überein: " + model)
    for name in names:
        if (name.startswith("/") or ":" in name or "\\" in name or ".." in PurePosixPath(name).parts or
                name.lower().endswith((".log", ".pdb", ".cs", ".meta"))):
            raise SystemExit("Unzulässiger Inhalt " + name)
        data = bundle.read(name)  # CRC checked by zipfile
        if name in needed and data != (voice / name[len(prefix):]).read_bytes():
            raise SystemExit("Geänderte Sprachdatei " + name)
        if name in files and not data:
            raise SystemExit("Leere Pflichtdatei " + name)
        normalized = data.replace(b"\\", b"/")
        if any(p in normalized for p in patterns):
            raise SystemExit("Lokaler Pfad in " + name)
    print(f"{len(names)} Dateien, {len(needed)} Sprachdateien identisch, SHA-256 {digest}")
