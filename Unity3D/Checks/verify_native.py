"""Reject incomplete or WebView playtests before sharing the native build."""
from pathlib import Path
import sys
import zipfile

def check(path):
    required = {"AndroidManifest.xml", "classes.dex", "lib/arm64-v8a/libunity.so",
                "lib/arm64-v8a/libil2cpp.so"}
    with zipfile.ZipFile(path) as apk:
        if apk.testzip():
            raise ValueError("APK checksum failure")
        if any(n.startswith("lib/") and n.endswith(".so") and not n.startswith("lib/arm64-v8a/") for n in apk.namelist()):
            raise ValueError("Unexpected additional ABI")
        if "assets/game.html" in apk.namelist():
            raise ValueError("WebView preview detected")
        if not any(n.startswith("assets/bin/Data/") for n in apk.namelist()):
            raise ValueError("Missing Unity assets")
        # The Android player stores each Resource as a serialized entry inside the APK.
        png = (Path(__file__).resolve().parents[2] / "Art/Ali/AliPaint.png").read_bytes()
        candidates = [i for i in apk.infolist() if i.filename.startswith("assets/bin/Data/")
                      and i.file_size >= len(png)]
        if not any(png in apk.read(i) for i in candidates):
            raise ValueError("Original Ali PNG missing from APK")
        print("Original Ali artwork verified in APK")
        for stem in ("Courtyard", "Families", "ParentsRoster"):
            jpg = (Path(__file__).resolve().parents[2] / "Art/UI" / (stem + ".jpg")).read_bytes()
            if not any(jpg in apk.read(f) for f in apk.infolist()
                       if f.filename.startswith("assets/bin/Data/") and f.file_size >= len(jpg)):
                raise ValueError("Missing artwork " + stem)
        print("Courtyard, four alternate covers and family atlas verified")
        missing = required - {info.filename for info in apk.infolist() if info.file_size}
        if missing:
            raise ValueError("Missing Unity payload: " + ", ".join(sorted(missing)))
        for lib in sorted(required):
            if lib.endswith(".so"):
                with apk.open(lib) as stream:
                    header = stream.read(20)
                if header[:6] != b"\x7fELF\x02\x01" or header[18:20] != b"\xb7\x00":
                    raise ValueError("Expected AArch64 ELF in " + lib)

if __name__ == "__main__":
    try:
        check(Path(sys.argv[1]))
    except (ValueError, zipfile.BadZipFile, OSError) as exc:
        sys.exit(str(exc))
    print("Unity ARM64 IL2CPP payload present")
