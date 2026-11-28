#!/usr/bin/env python3
"""Extract Mach-O 64-bit load-command summaries, Apple plists, Unity metadata, and AssetBundle configs/TextAssets."""

import json
import plistlib
import re
import shutil
import struct
import sys
from collections import Counter
from pathlib import Path

import UnityPy

INVALID_PATH_CHARS = re.compile(r'[<>:"/\\|?*\x00-\x1f]')


def sanitize_filename(name: str) -> str:
    cleaned = INVALID_PATH_CHARS.sub("_", name).strip(" .")
    return cleaned or "_unnamed"


def json_default(obj):
    if isinstance(obj, (bytes, bytearray)):
        return obj.hex()
    return str(obj)


def parse_macho64(path: Path) -> dict:
    data = path.read_bytes()
    magic, cputype, cpusubtype, filetype, ncmds, sizeofcmds, flags, _reserved = struct.unpack_from("<8I", data, 0)
    assert magic == 0xFEEDFACF, f"{path.name}: unexpected Mach-O64 magic 0x{magic:08X}"

    segments = []
    dylibs = []
    rpaths = []
    encryption_info = None

    off = 32
    for _ in range(ncmds):
        cmd, cmdsize = struct.unpack_from("<2I", data, off)
        if cmd == 0x19:  # LC_SEGMENT_64
            segname = data[off + 8 : off + 24].split(b"\x00", 1)[0].decode("ascii", errors="replace")
            vmaddr, vmsize, fileoff, filesize = struct.unpack_from("<4Q", data, off + 24)
            maxprot, initprot, nsects, segflags = struct.unpack_from("<4I", data, off + 56)
            segments.append({
                "name": segname,
                "vmaddr": f"0x{vmaddr:X}",
                "vmsize": vmsize,
                "fileoff": fileoff,
                "filesize": filesize,
                "initprot": initprot,
                "maxprot": maxprot,
                "nsects": nsects,
            })
        elif cmd == 0x2C:  # LC_ENCRYPTION_INFO_64
            cryptoff, cryptsize, cryptid = struct.unpack_from("<3I", data, off + 8)
            encryption_info = {
                "cryptoff": cryptoff,
                "cryptsize": cryptsize,
                "cryptid": cryptid,
                "decrypted": cryptid == 0,
            }
        elif cmd in (0xC, 0x18, 0x80000018, 0x8000001F):  # LC_LOAD_DYLIB / WEAK / REEXPORT / UPWARD
            name_off = struct.unpack_from("<I", data, off + 8)[0]
            raw_name = data[off + name_off : off + cmdsize].split(b"\x00", 1)[0].decode("utf-8", errors="replace")
            dylibs.append(raw_name)
        elif cmd == 0x8000001C:  # LC_RPATH
            rp_off = struct.unpack_from("<I", data, off + 8)[0]
            rpaths.append(data[off + rp_off : off + cmdsize].split(b"\x00", 1)[0].decode("utf-8", errors="replace"))
        off += cmdsize

    return {
        "file": path.name,
        "size_bytes": len(data),
        "cputype": f"0x{cputype:X}",
        "filetype": filetype,
        "ncmds": ncmds,
        "flags": f"0x{flags:X}",
        "encryption_info": encryption_info,
        "rpaths": rpaths,
        "segments": segments,
        "load_dylibs_count": len(dylibs),
        "load_dylibs": dylibs,
    }


def main() -> int:
    if len(sys.argv) != 3:
        print("Usage: extract_game_configs.py <BusinessTour.app_dir> <output_root>", file=sys.stderr)
        return 2

    app_dir = Path(sys.argv[1])
    out_root = Path(sys.argv[2])
    cfg_dir = out_root / "configs"
    bundles_out = cfg_dir / "bundles"
    cfg_dir.mkdir(parents=True, exist_ok=True)
    bundles_out.mkdir(parents=True, exist_ok=True)

    # 1. Mach-O summaries
    macho_targets = [
        app_dir / "BusinessTour",
        app_dir / "Frameworks/UnityFramework.framework/UnityFramework",
        app_dir / "Frameworks/EOSSDK.framework/EOSSDK",
    ]
    macho_summary = [parse_macho64(p) for p in macho_targets if p.exists()]
    (out_root / "macho_summary.json").write_text(
        json.dumps(macho_summary, ensure_ascii=False, indent=2), encoding="utf-8"
    )

    # 2. Plists
    for plist_rel in ("Info.plist", "GoogleService-Info.plist"):
        p = app_dir / plist_rel
        if p.exists():
            pl = plistlib.loads(p.read_bytes())
            (cfg_dir / f"{plist_rel}.json").write_text(
                json.dumps(pl, ensure_ascii=False, indent=2, default=json_default), encoding="utf-8"
            )

    # 3. Copy standalone Unity config/manifest files
    for rel in (
        "Data/ScriptingAssemblies.json",
        "Data/RuntimeInitializeOnLoads.json",
        "Data/boot.config",
        "Data/Raw/UnityServicesProjectConfiguration.json",
        "Data/Raw/google-services-desktop.json",
        "Data/Raw/StreamingAssets.manifest",
    ):
        src = app_dir / rel
        if src.exists():
            shutil.copy2(src, cfg_dir / src.name)

    # 4. Scan Data/Raw/*.unity3d (plus Data/resources.assets for TextAssets)
    inventory = []
    bundle_files = sorted((app_dir / "Data/Raw").glob("*.unity3d"))
    extra_assets = [app_dir / "Data/resources.assets"]

    for bf in bundle_files + [p for p in extra_assets if p.exists()]:
        bname = bf.stem
        env = UnityPy.load(str(bf))
        type_counts: Counter[str] = Counter()
        scripts: dict[int, str] = {}
        exported_texts: list[str] = []
        exported_configs: list[str] = []

        # Collect MonoScripts first so MonoBehaviours can be labeled
        for obj in env.objects:
            tname = obj.type.name
            type_counts[tname] += 1
            if tname == "MonoScript":
                try:
                    d = obj.read()
                    scripts[obj.path_id] = f"{d.m_AssemblyName}::{d.m_Namespace}.{d.m_ClassName}"
                except Exception:
                    pass

        b_out = bundles_out / sanitize_filename(bname)
        seen_names: Counter[str] = Counter()

        for obj in env.objects:
            tname = obj.type.name
            if tname == "TextAsset":
                d = obj.read()
                raw_name = sanitize_filename(getattr(d, "m_Name", "") or f"text_{obj.path_id}")
                seen_names[raw_name] += 1
                if seen_names[raw_name] > 1:
                    raw_name = f"{raw_name}_{seen_names[raw_name]}"
                b_out.mkdir(parents=True, exist_ok=True)
                script_data = d.m_Script
                if isinstance(script_data, str):
                    content_bytes = script_data.encode("utf-8", errors="replace")
                else:
                    content_bytes = bytes(script_data)
                ext = "" if "." in raw_name else ".txt"
                out_file = b_out / f"{raw_name}{ext}"
                out_file.write_bytes(content_bytes)
                exported_texts.append(out_file.name)

            elif tname == "MonoBehaviour" and bf.name == "configs_bundle.unity3d":
                try:
                    d = obj.read()
                    mb_name = sanitize_filename(getattr(d, "m_Name", "") or f"mb_{obj.path_id}")
                    seen_names[mb_name] += 1
                    if seen_names[mb_name] > 1:
                        mb_name = f"{mb_name}_{seen_names[mb_name]}"
                    tt = obj.read_typetree()
                    script_ref = scripts.get(d.m_Script.path_id, "") if hasattr(d, "m_Script") else ""
                    b_out.mkdir(parents=True, exist_ok=True)
                    payload = {"_script": script_ref, "_name": getattr(d, "m_Name", ""), "data": tt}
                    out_file = b_out / f"{mb_name}.json"
                    out_file.write_text(
                        json.dumps(payload, ensure_ascii=False, indent=2, default=json_default),
                        encoding="utf-8",
                    )
                    exported_configs.append(out_file.name)
                except Exception as exc:
                    exported_configs.append(f"ERROR:{obj.path_id}:{exc}")

        inventory.append({
            "source": bf.name,
            "size_bytes": bf.stat().st_size,
            "object_counts": dict(sorted(type_counts.items())),
            "exported_text_assets": exported_texts,
            "exported_config_monobehaviours": exported_configs,
        })

    (cfg_dir / "configs_inventory.json").write_text(
        json.dumps(inventory, ensure_ascii=False, indent=2), encoding="utf-8"
    )
    tot_txt = sum(len(x["exported_text_assets"]) for x in inventory)
    tot_cfg = sum(len(x["exported_config_monobehaviours"]) for x in inventory)
    print(f"OK: {len(macho_summary)} Mach-O binaries, {len(inventory)} bundles/assets scanned, {tot_txt} TextAssets, {tot_cfg} MonoBehaviour configs exported.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
