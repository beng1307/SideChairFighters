#!/usr/bin/env python3
"""Exercise the unpacked Windows Player, using Python on Windows or WSL."""
import argparse
import json
from pathlib import Path
import re
import subprocess
import time

parser = argparse.ArgumentParser()
parser.add_argument("folder", type=Path)
parser.add_argument("--steam", action="store_true", help="Steam und Vosk starten, Mikrofon bleibt aus")
parser.add_argument("--lobby", action="store_true", help="zusätzlich private Steam-Lobby erzeugen und schließen")
parser.add_argument("--pictures", action="store_true", help="Menü oder Gastfenster mit Grafik testen und Spielbilder sichern")
args = parser.parse_args()
folder = args.folder.resolve()
info = json.loads((folder / "build-info.json").read_text(encoding="utf-8-sig"))
exe = folder / "SideChairFighters.exe"


def player(name, *flags, pictures=False):
    mode = ["-screen-fullscreen", "0", "-screen-width", "1280", "-screen-height", "720", "-scf-photo"] if pictures else ["-batchmode", "-nographics"]
    return subprocess.Popen([str(exe), *mode, *flags, "-logFile", name + ".log"], cwd=folder, stdout=subprocess.DEVNULL)


def report(process, name):
    exitcode = process.wait(105)
    log = (folder / (name + ".log")).read_text(encoding="utf8", errors="replace")
    for line in log.splitlines():
        if line.startswith("SCF ") or "Exception:" in line:
            print(name, line)
    if exitcode or re.search(r"Exception:|MissingReferenceException", log):
        raise SystemExit(f"{name} fehlgeschlagen, Exit {exitcode}. Siehe {name}.log")
    return log


if args.steam or args.lobby:
    extra = ["-scf-lobbycheck"] if args.lobby else []
    check = report(player("Check", "-scf-check", *extra, pictures=args.pictures), "Check")
    if f"SCF CHECK {info['build']} {info['content']}" not in check or "Vosk" not in check or "Steam bereit" not in check:
        raise SystemExit("Steam, Inhaltskennung oder Vosk nicht bestätigt")
    if args.lobby and "SCF PRIVATE LOBBY True" not in check:
        raise SystemExit("Private Steam-Lobby nicht bestätigt")
else:
    red = player("Red", "-scf-host", "-scf-probe", "-scf-noise")
    time.sleep(3)
    blue = player("Blue", "-scf-guest", "-scf-probe", "-scf-noise", pictures=args.pictures)
    logs = [report(red, "Red"), report(blue, "Blue")]
    results = [re.search(r"SCF ROUND winner=(\d+) hits=(\d+)", log) for log in logs]
    if not all(results) or results[0].groups() != results[1].groups() or results[0][1] != "1" or int(results[0][2]) < 1:
        raise SystemExit("Gemeinsamer Gastsieg fehlt")
    if not all("SCF PROBE success=True" in log for log in logs):
        raise SystemExit("Revanche nicht bestätigt")
    print("Zwei lokale Windows-Player, gleiches Ergebnis und Revanche bestätigt.")
