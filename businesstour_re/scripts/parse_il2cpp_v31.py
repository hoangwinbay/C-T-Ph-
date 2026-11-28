#!/usr/bin/env python3
"""Reconstruct C# type skeletons, metadata summary, and string literals from IL2CPP v31 global-metadata.dat."""
# shortcut: composite/generic/primitive Il2CppType indices stay as Type#<idx> until resolved from UnityFramework MetadataRegistration

import json
import re
import struct
import sys
from collections import defaultdict
from pathlib import Path

GAME_ASSEMBLY_PREFIXES = (
    "Assembly-CSharp.dll",
    "Assembly-CSharp-firstpass.dll",
    "Creobit.",
    "ResourceManagement.dll",
    "Variables.dll",
)

INVALID_PATH_CHARS = re.compile(r'[<>:"/\\|?*\x00-\x1f]')


def sanitize_filename(name: str) -> str:
    cleaned = INVALID_PATH_CHARS.sub("_", name).strip(" .")
    return cleaned or "_global"


def read_cstr(data: bytes, string_offset: int, idx: int) -> str:
    if idx < 0:
        return ""
    start = string_offset + idx
    end = data.find(b"\x00", start)
    if end == -1:
        return data[start:].decode("utf-8", errors="replace")
    return data[start:end].decode("utf-8", errors="replace")


def type_visibility(flags: int) -> str:
    vis = flags & 0x7
    return {
        0: "internal",
        1: "public",
        2: "public",
        3: "private",
        4: "protected",
        5: "internal",
        6: "private protected",
        7: "protected internal",
    }.get(vis, "internal")


def method_visibility(flags: int) -> str:
    acc = flags & 0x7
    return {
        1: "private",
        2: "private protected",
        3: "internal",
        4: "protected",
        5: "protected internal",
        6: "public",
    }.get(acc, "private")


def is_game_assembly(name: str) -> bool:
    return any(name == p or name.startswith(p) for p in GAME_ASSEMBLY_PREFIXES)


def main() -> int:
    if len(sys.argv) != 3:
        print("Usage: parse_il2cpp_v31.py <global-metadata.dat> <output_dir>", file=sys.stderr)
        return 2

    meta_path = Path(sys.argv[1])
    out_dir = Path(sys.argv[2])
    out_dir.mkdir(parents=True, exist_ok=True)

    gm = meta_path.read_bytes()
    hdr = struct.unpack("<64I", gm[:256])
    magic, version = hdr[0], hdr[1]
    assert magic == 0xFAB11BAF, f"Unexpected magic: 0x{magic:08X}"
    assert version == 31, f"Unexpected IL2CPP metadata version: {version}"

    sl_off, sl_sz = hdr[2], hdr[3]
    sld_off, sld_sz = hdr[4], hdr[5]
    str_off = hdr[6]
    ev_off, ev_sz = hdr[8], hdr[9]
    pr_off, pr_sz = hdr[10], hdr[11]
    m_off, m_sz = hdr[12], hdr[13]
    p_off, p_sz = hdr[22], hdr[23]
    f_off, f_sz = hdr[24], hdr[25]
    nt_off, nt_sz = hdr[32], hdr[33]
    iface_off, iface_sz = hdr[34], hdr[35]
    td_off, td_sz = hdr[40], hdr[41]
    img_off, img_sz = hdr[42], hdr[43]

    assert img_sz % 40 == 0 and td_sz % 88 == 0 and m_sz % 36 == 0
    assert f_sz % 12 == 0 and pr_sz % 20 == 0 and ev_sz % 24 == 0 and p_sz % 12 == 0

    img_count = img_sz // 40
    td_count = td_sz // 88
    m_count = m_sz // 36
    f_count = f_sz // 12
    pr_count = pr_sz // 20
    ev_count = ev_sz // 24
    p_count = p_sz // 12
    sl_count = sl_sz // 8

    assert (img_count, td_count, m_count, f_count, pr_count, ev_count) == (
        130, 21500, 139829, 82042, 29334, 2330
    ), f"Unexpected table counts: {(img_count, td_count, m_count, f_count, pr_count, ev_count)}"

    # 1. String literals
    string_literals = []
    for i in range(sl_count):
        length, data_idx = struct.unpack_from("<2I", gm, sl_off + i * 8)
        assert data_idx + length <= sld_sz, f"StringLiteral[{i}] out of range"
        val = gm[sld_off + data_idx : sld_off + data_idx + length].decode("utf-8", errors="replace")
        string_literals.append({"index": i, "value": val})
    (out_dir / "string_literals.json").write_text(
        json.dumps(string_literals, ensure_ascii=False, indent=2), encoding="utf-8"
    )

    # 2. Parse tables
    images = []
    for i in range(img_count):
        e = struct.unpack_from("<10I", gm, img_off + i * 40)
        images.append({
            "index": i,
            "name": read_cstr(gm, str_off, e[0]),
            "typeStart": e[2],
            "typeCount": e[3],
            "entryPointIndex": e[6],
            "token": e[7],
        })

    types = []
    byval_map: dict[int, str] = {}
    for i in range(td_count):
        i32 = struct.unpack_from("<16i", gm, td_off + i * 88)
        u16 = struct.unpack_from("<8H", gm, td_off + i * 88 + 64)
        u32 = struct.unpack_from("<2I", gm, td_off + i * 88 + 80)
        name = read_cstr(gm, str_off, i32[0])
        ns = read_cstr(gm, str_off, i32[1])
        full_name = f"{ns}.{name}" if ns else name
        td = {
            "index": i,
            "name": name,
            "namespace": ns,
            "full_name": full_name,
            "byvalTypeIndex": i32[2],
            "declaringTypeIndex": i32[3],
            "parentIndex": i32[4],
            "flags": i32[7],
            "fieldStart": i32[8],
            "methodStart": i32[9],
            "eventStart": i32[10],
            "propertyStart": i32[11],
            "nestedTypesStart": i32[12],
            "interfacesStart": i32[13],
            "method_count": u16[0],
            "property_count": u16[1],
            "field_count": u16[2],
            "event_count": u16[3],
            "nested_type_count": u16[4],
            "interfaces_count": u16[6],
            "bitfield": u32[0],
            "token": u32[1],
        }
        types.append(td)
        if td["byvalTypeIndex"] >= 0:
            byval_map[td["byvalTypeIndex"]] = full_name

    # Sanity check from plan: Assembly-CSharp.dll has 5623 types; DisplayBuilding2DAnimationEvents has 2 fields, 2 events, 7 methods
    asm_cs = next(img for img in images if img["name"] == "Assembly-CSharp.dll")
    assert asm_cs["typeCount"] == 5623, f"Assembly-CSharp typeCount={asm_cs['typeCount']}"
    db_td = next(t for t in types if t["name"] == "DisplayBuilding2DAnimationEvents")
    assert (db_td["field_count"], db_td["event_count"], db_td["method_count"]) == (2, 2, 7), db_td

    methods = [struct.unpack_from("<7I4H", gm, m_off + i * 36) for i in range(m_count)]
    fields = [struct.unpack_from("<3I", gm, f_off + i * 12) for i in range(f_count)]
    props = [struct.unpack_from("<5i", gm, pr_off + i * 20) for i in range(pr_count)]
    events = [struct.unpack_from("<6i", gm, ev_off + i * 24) for i in range(ev_count)]
    params = [struct.unpack_from("<3I", gm, p_off + i * 12) for i in range(p_count)]
    nested_ids = struct.unpack(f"<{nt_sz // 4}i", gm[nt_off : nt_off + nt_sz])
    iface_ids = struct.unpack(f"<{iface_sz // 4}i", gm[iface_off : iface_off + iface_sz])

    def fmt_type(type_idx: int) -> str:
        if type_idx < 0:
            return "void"
        return byval_map.get(type_idx, f"Type#{type_idx}")

    def render_type(td: dict, indent: str = "") -> list[str]:
        lines: list[str] = []
        flags = td["flags"]
        vis = type_visibility(flags)
        parent_name = fmt_type(td["parentIndex"]) if td["parentIndex"] >= 0 else ""
        is_iface = bool(flags & 0x20)
        is_enum = parent_name == "System.Enum"
        is_struct = parent_name == "System.ValueType"
        if is_iface:
            kind = "interface"
            mods = f"{vis} interface"
        elif is_enum:
            kind = "enum"
            mods = f"{vis} enum"
        elif is_struct:
            kind = "struct"
            mods = f"{vis} struct"
        else:
            kind = "class"
            extra = []
            if (flags & 0x180) == 0x180:
                extra.append("static")
            elif flags & 0x80:
                extra.append("abstract")
            elif flags & 0x100:
                extra.append("sealed")
            mods = " ".join([vis, *extra, "class"])

        bases = []
        if kind == "class" and parent_name and parent_name != "System.Object":
            bases.append(parent_name)
        if td["interfaces_count"] > 0 and td["interfacesStart"] >= 0:
            for k in range(td["interfaces_count"]):
                bases.append(fmt_type(iface_ids[td["interfacesStart"] + k]))

        base_clause = f" : {', '.join(bases)}" if bases else ""
        lines.append(f"{indent}// Token: 0x{td['token']:08X} | TypeDefIndex: {td['index']}")
        lines.append(f"{indent}{mods} {td['name']}{base_clause}")
        lines.append(f"{indent}{{")
        inner = indent + "    "

        if td["field_count"] > 0 and td["fieldStart"] >= 0:
            for k in range(td["field_count"]):
                fn_idx, f_type_idx, f_tok = fields[td["fieldStart"] + k]
                fname = read_cstr(gm, str_off, fn_idx)
                lines.append(f"{inner}{fmt_type(f_type_idx)} {fname}; // 0x{f_tok:08X}")

        if td["property_count"] > 0 and td["propertyStart"] >= 0:
            for k in range(td["property_count"]):
                pn_idx, p_get, p_set, _attrs, p_tok = props[td["propertyStart"] + k]
                pname = read_cstr(gm, str_off, pn_idx)
                acc = []
                ptype = "object"
                if p_get >= 0 and td["methodStart"] >= 0:
                    acc.append("get;")
                    gm_entry = methods[td["methodStart"] + p_get]
                    ptype = fmt_type(gm_entry[2])
                if p_set >= 0 and td["methodStart"] >= 0:
                    acc.append("set;")
                    if ptype == "object":
                        sm_entry = methods[td["methodStart"] + p_set]
                        if sm_entry[10] > 0 and sm_entry[4] != 0xFFFFFFFF:
                            ptype = fmt_type(params[sm_entry[4]][2])
                lines.append(f"{inner}{ptype} {pname} {{ {' '.join(acc)} }} // 0x{p_tok:08X}")

        if td["event_count"] > 0 and td["eventStart"] >= 0:
            for k in range(td["event_count"]):
                en_idx, e_type_idx, _add, _rem, _raise, e_tok = events[td["eventStart"] + k]
                ename = read_cstr(gm, str_off, en_idx)
                lines.append(f"{inner}event {fmt_type(e_type_idx)} {ename}; // 0x{e_tok:08X}")

        if td["method_count"] > 0 and td["methodStart"] >= 0:
            for k in range(td["method_count"]):
                m = methods[td["methodStart"] + k]
                mname = read_cstr(gm, str_off, m[0])
                ret = fmt_type(m[2])
                m_flags = m[7]
                m_vis = method_visibility(m_flags)
                m_mods = [m_vis]
                if m_flags & 0x10:
                    m_mods.append("static")
                elif m_flags & 0x400:
                    m_mods.append("abstract")
                elif m_flags & 0x40:
                    m_mods.append("virtual")
                p_list = []
                p_start = m[4]
                p_cnt = m[10]
                if p_cnt > 0 and p_start != 0xFFFFFFFF and p_start + p_cnt <= p_count:
                    for pi in range(p_cnt):
                        pn, _ptok, pt = params[p_start + pi]
                        p_list.append(f"{fmt_type(pt)} {read_cstr(gm, str_off, pn)}")
                sig_prefix = f"{' '.join(m_mods)} " if not is_iface else ""
                lines.append(f"{inner}{sig_prefix}{ret} {mname}({', '.join(p_list)}); // 0x{m[6]:08X}")

        if td["nested_type_count"] > 0 and td["nestedTypesStart"] >= 0:
            for k in range(td["nested_type_count"]):
                nt_idx = nested_ids[td["nestedTypesStart"] + k]
                lines.append("")
                lines.extend(render_type(types[nt_idx], inner))

        lines.append(f"{indent}}}")
        return lines

    # 3. Summaries & Game CS reconstruction
    assemblies_summary = []
    all_game_lines = [
        "// Reconstructed from IL2CPP v31 global-metadata.dat (Unity 6000.0.58f2)",
        "// Method bodies reside in ARM64 UnityFramework Mach-O and are not decompiled here.",
        "",
    ]
    cs_root = out_dir / "cs_headers"
    cs_root.mkdir(parents=True, exist_ok=True)

    for img in images:
        t_start, t_cnt = img["typeStart"], img["typeCount"]
        img_types = types[t_start : t_start + t_cnt]
        m_tot = sum(t["method_count"] for t in img_types)
        f_tot = sum(t["field_count"] for t in img_types)
        p_tot = sum(t["property_count"] for t in img_types)
        e_tot = sum(t["event_count"] for t in img_types)

        ns_counts: dict[str, int] = defaultdict(int)
        for t in img_types:
            if t["declaringTypeIndex"] == -1:
                ns_counts[t["namespace"] or "<global>"] += 1

        entry = {
            "name": img["name"],
            "typeCount": t_cnt,
            "methodCount": m_tot,
            "fieldCount": f_tot,
            "propertyCount": p_tot,
            "eventCount": e_tot,
        }
        if is_game_assembly(img["name"]):
            entry["namespaces"] = dict(sorted(ns_counts.items(), key=lambda kv: (-kv[1], kv[0])))
        assemblies_summary.append(entry)

        if is_game_assembly(img["name"]):
            asm_dir = cs_root / sanitize_filename(img["name"].removesuffix(".dll"))
            asm_dir.mkdir(parents=True, exist_ok=True)
            by_ns: dict[str, list[dict]] = defaultdict(list)
            for t in img_types:
                if t["declaringTypeIndex"] == -1:
                    by_ns[t["namespace"] or ""].append(t)

            all_game_lines.append(f"// ============================================================")
            all_game_lines.append(f"// Assembly: {img['name']} ({t_cnt} types, {m_tot} methods)")
            all_game_lines.append(f"// ============================================================")
            for ns, ns_types in sorted(by_ns.items()):
                ns_lines = [f"// Assembly: {img['name']}", ""]
                if ns:
                    ns_lines.append(f"namespace {ns}")
                    ns_lines.append("{")
                    all_game_lines.append(f"namespace {ns}")
                    all_game_lines.append("{")
                    t_indent = "    "
                else:
                    t_indent = ""
                for t in ns_types:
                    rendered = render_type(t, t_indent)
                    ns_lines.extend(rendered)
                    ns_lines.append("")
                    all_game_lines.extend(rendered)
                    all_game_lines.append("")
                if ns:
                    ns_lines.append("}")
                    all_game_lines.append("}")
                all_game_lines.append("")

                ns_fname = sanitize_filename(ns) if ns else "_global"
                (asm_dir / f"{ns_fname}.cs").write_text("\n".join(ns_lines), encoding="utf-8")

    (out_dir / "assemblies_summary.json").write_text(
        json.dumps(
            {
                "metadata_version": version,
                "totals": {
                    "images": img_count,
                    "types": td_count,
                    "methods": m_count,
                    "fields": f_count,
                    "properties": pr_count,
                    "events": ev_count,
                    "parameters": p_count,
                    "string_literals": sl_count,
                },
                "assemblies": assemblies_summary,
            },
            ensure_ascii=False,
            indent=2,
        ),
        encoding="utf-8",
    )
    (out_dir / "dump_game_all.cs").write_text("\n".join(all_game_lines), encoding="utf-8")
    print(f"OK: {img_count} assemblies, {td_count} types, {m_count} methods, {sl_count} string literals.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
