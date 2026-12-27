#!/usr/bin/env python3
"""Read-only validation from the repository root, including untracked files."""
from pathlib import Path
import argparse, re, subprocess, sys, tempfile
from urllib.parse import unquote

AREAS = """GameDesign Architecture MenuAndLobby Steam Networking Voice Commands Moves Combat
Fighters Ragdolls ArenaAndCamera MatchFlow HUDAndAudio BuildAndDelivery Testing Documentation""".split()
SECTIONS = ["Soll – vom Nutzer editierbar", "Ist – aktueller Stand", "Technische Umsetzung",
            "Ändern und erweitern", "Prüfung", "Offene Punkte und spätere Ideen"]
ROOT = Path(__file__).resolve().parents[2]


def changes(root, base):
    def git(*args):
        return subprocess.check_output(["git", *args], cwd=root, stderr=subprocess.PIPE)
    if base is None:
        try:
            git("rev-parse", "--verify", "HEAD")
        except (FileNotFoundError, subprocess.CalledProcessError):
            print("Keine Git-Basis, prüfe Struktur und vorhandene Zuordnungen.")
            return None
    diff = git("diff", "--no-renames", "--name-only", "-z", base or "HEAD", "--")
    extra = git("ls-files", "-o", "--exclude-standard", "-z")
    return set(filter(None, (diff + extra).decode().split("\0")))


def check(root, changed):
    errors, rules = [], []
    def read(rel):
        p = root / rel
        if not p.is_file():
            errors.append(f"{rel} fehlt")
            return ""
        return p.read_text(encoding="utf-8-sig")
    index = read("Docs/INDEX.md")
    for area in AREAS:
        doc = f"Docs/{area}.md"
        rows = [r for r in index.splitlines() if r.startswith("|") and len(r.split("|")) >= 3 and f"]({area}.md)" in r.split("|")[2]]
        if len(rows) != 1 or len(rows[0].split("|")) < 7:
            errors.append(f"INDEX: eine Zeile für {area} mit fünf Spalten erforderlich")
        else:
            paths = re.findall(r"`([^`]+)`", rows[0].split("|")[3])
            if not paths:
                errors.append(f"INDEX: Quellpfad für {area} fehlt")
            for path in paths:
                rules.append((path, doc))
        body = read(doc)
        for section in SECTIONS:
            if "## " + section not in body.splitlines():
                errors.append(f"{doc}: Abschnitt {section} fehlt")
    for rel in ("README.md", "AGENTS.md", "Docs/STATUS.md", "Docs/CHANGELOG.md"):
        read(rel)
    for p in [root / "README.md", root / "AGENTS.md", *(root / "Docs").glob("*.md")]:
        if not p.is_file():
            continue
        for href in re.findall(r"\]\(([^)]+)\)", p.read_text(encoding="utf8")):
            path = unquote(href.strip("<>").split("#")[0])
            if path and not re.match(r"[a-z]+:", path) and not (p.parent / path).exists():
                errors.append(f"{p.name}: Linkziel {path} fehlt")
    # Include both names of a rename. Folder metadata belongs to its folder.
    paths = changed if changed is not None else {
        str(p.relative_to(root)).replace("\\", "/")
        for d in ("My project/Assets", "My project/Packages", "My project/ProjectSettings", "Tools")
        for p in (root / d).rglob("*") if p.is_file()}
    required = set()
    for path in sorted(paths):
        if path != "AGENTS.md" and not path.startswith(("My project/Assets/", "My project/Packages/", "My project/ProjectSettings/", "Tools/")):
            continue
        name = path.removesuffix(".meta")
        matches = [(len(k), d) for k, d in rules if name == k.rstrip("/") or (k.endswith("/") and name.startswith(k))]
        if not matches:
            errors.append(f"INDEX: keine Zuordnung für {path}")
            continue
        best = max(n for n, _ in matches)
        required.update(d for n, d in matches if n == best)
    if changed is not None and required:
        print("Fachlich prüfen:", ", ".join(sorted(required)))
        for d in sorted((required | {"Docs/STATUS.md", "Docs/CHANGELOG.md"}) - changed):
            errors.append(f"Begleitende Änderung fehlt: {d}")
    return errors


def negative_test():
    from shutil import copytree, copy2
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        copytree(ROOT / "Docs", root / "Docs")
        for filename in ["README.md", "AGENTS.md"]:
            copy2(ROOT / filename, root / filename)
        (root / "Docs/Moves.md").write_text("[Defekt](fehlt.md)", encoding="utf8")
        errors = check(root, {"Tools/Validation/docs.py", "Tools/Unmapped/foo.cs"})
        for expected in ["Abschnitt Soll", "fehlt.md", "keine Zuordnung", "Begleitende Änderung fehlt: Docs/Documentation.md"]:
            if not any(expected in msg for msg in errors):
                raise AssertionError(expected)
        print("Negativtest bestanden.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--self-test", action="store_true")
    parser.add_argument("--base")
    args = parser.parse_args()
    if args.self_test:
        negative_test()
    problems = check(ROOT, changes(ROOT, args.base))
    if problems:
        sys.exit("\n".join(problems))
    print("Dokumentationsprüfung bestanden.")
