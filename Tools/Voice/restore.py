"""Repair missing Vosk assets from pinned upstream archives. No Python in the player."""
import argparse
import hashlib
from pathlib import Path
import tempfile
from urllib.request import urlretrieve
import zipfile

ROOT = Path(__file__).resolve().parents[2] / "My project/Assets/StreamingAssets/SideChairFighters/Voice"
MODEL_URL = "https://alphacephei.com/vosk/models/vosk-model-small-de-0.15.zip"
MODEL_HASH = "b7e53c90b1f0a38456f4cd62b366ecd58803cd97cd42b06438e2c131713d5e43"
EN_MODEL_URL = "https://alphacephei.com/vosk/models/vosk-model-small-en-us-0.15.zip"
EN_MODEL_HASH = "30f26242c4eb449f948e42cb302dd7a686cb29a3423a8367f99ff41780942498"
NATIVE_URL = ("https://files.pythonhosted.org/packages/c0/4c/"
              "deb0861f7da9696f8a255f1731bb73e9412cca29c4b3888a3fcb2a930a59/vosk-0.3.45-py3-none-win_amd64.whl")
NATIVE_HASH = "6994ddc68556c7e5730c3b6f6bad13320e3519b13ce3ed2aa25a86724e7c10ac"


def restore(archive, url, expected, dlls):
    if not archive.exists():
        urlretrieve(url, archive)
    if hashlib.sha256(archive.read_bytes()).hexdigest() != expected:
        raise SystemExit(f"SHA256 stimmt nicht für {archive}")
    with zipfile.ZipFile(archive) as source:
        for item in source.infolist():
            if item.is_dir() or (dlls and not item.filename.endswith(".dll")):
                continue
            path = Path(item.filename)
            if path.is_absolute() or ".." in path.parts:
                raise ValueError(f"Unzulässiger Pfad: {path}")
            target = ROOT / "win-x64" / path.name if dlls else ROOT / path
            target.parent.mkdir(parents=True, exist_ok=True)
            data = source.read(item)
            if target.exists():
                if target.read_bytes() != data:
                    raise SystemExit(f"Lokale Abweichung in {target}, nicht überschrieben")
            else:
                target.write_bytes(data)
                print("Ergänzt", target.relative_to(ROOT))


if __name__ == "__main__":
    args = argparse.ArgumentParser(description=__doc__)
    args.add_argument("--cache", type=Path, help="Local folder with model.zip, model-en.zip and vosk-win.whl")
    options = args.parse_args()
    with tempfile.TemporaryDirectory() as temp:
        cache = options.cache or Path(temp)
        cache.mkdir(exist_ok=True, parents=True)
        restore(cache / "model.zip", MODEL_URL, MODEL_HASH, False)
        restore(cache / "model-en.zip", EN_MODEL_URL, EN_MODEL_HASH, False)
        restore(cache / "vosk-win.whl", NATIVE_URL, NATIVE_HASH, True)
    print("Vosk 0.3.45 und Modelle de/en-us 0.15 geprüft.")
