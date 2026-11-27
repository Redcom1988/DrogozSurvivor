#!/usr/bin/env python3
"""Verify selected Paladins CDO values directly from TgGame.upk bytes.

The object offsets and sizes come from tools/paladins_default_objects.txt, which
was produced by UE Explorer's Eliot.UELib. This script does not use UELib. It
parses the UE3 name table and property tags, then compares scalar values with
the UELib evidence.
"""

from __future__ import annotations

import hashlib
import math
import re
import struct
from dataclasses import dataclass
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PACKAGE = ROOT / "tools/ueexplorer_output/unpacked/TgGame.upk"
EVIDENCE = ROOT / "tools/paladins_default_objects.txt"
OUTPUT = ROOT / "tools/paladins_raw_verified.txt"


@dataclass
class ObjectSpec:
    name: str
    index: int
    offset: int
    size: int


@dataclass
class PropertySpec:
    name: str
    type_name: str
    size: int
    array_index: int
    value: str


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def parse_evidence(text: str) -> tuple[dict[str, str], list[ObjectSpec], dict[str, list[PropertySpec]]]:
    metadata: dict[str, str] = {}
    objects: list[ObjectSpec] = []
    properties: dict[str, list[PropertySpec]] = {}
    current: ObjectSpec | None = None
    for line in text.splitlines():
        if line.startswith("OBJECT|"):
            parts = line.split("|")
            current = ObjectSpec(parts[1], -1, -1, -1)
            objects.append(current)
            properties[current.name] = []
        elif current and line.startswith("OBJECT_INDEX|"):
            current.index = int(line.split("|", 1)[1])
        elif current and line.startswith("OBJECT_SERIAL_OFFSET|"):
            current.offset = int(line.split("|", 1)[1])
        elif current and line.startswith("OBJECT_SERIAL_SIZE|"):
            current.size = int(line.split("|", 1)[1])
        elif current and line.startswith("PROPERTY|"):
            fields = dict(part.split("=", 1) for part in line.split("|")[1:])
            properties[current.name].append(
                PropertySpec(
                    fields["name"],
                    fields["type"],
                    int(fields["size"]),
                    int(fields["array_index"]),
                    fields["value"],
                )
            )
        elif "|" in line and not line.startswith(("CLASS_FIELD", "PROPERTY", "OBJECT")):
            key, value = line.split("|", 1)
            metadata[key] = value
    return metadata, objects, properties


def parse_names(data: bytes) -> tuple[list[str], int]:
    version = struct.unpack_from("<I", data, 4)[0]
    if version < 300:
        raise ValueError(f"Expected a UE3 package, got version {version}")
    # TgGame's UE3 893 summary places the name table counts at byte 25.
    # The standard fields before it include FolderName and LocalizationId.
    name_count = struct.unpack_from("<i", data, 25)[0]
    name_offset = struct.unpack_from("<i", data, 29)[0]
    pos = name_offset
    names: list[str] = []
    for _ in range(name_count):
        length = struct.unpack_from("<i", data, pos)[0]
        pos += 4
        count = abs(length)
        raw = data[pos : pos + count]
        pos += count
        if length < 0:
            name = raw.decode("utf-16le", errors="replace")
        else:
            name = raw.decode("latin1", errors="replace")
        names.append(name.rstrip("\x00"))
        pos += 8  # name flags
    return names, pos


def read_name(data: bytes, pos: int, names: list[str]) -> tuple[str, int, int]:
    index, stored_number = struct.unpack_from("<ii", data, pos)
    if index < 0 or index >= len(names):
        raise ValueError(f"Bad name index {index} at object offset {pos}")
    number = stored_number - 1
    suffix = f"_{number}" if number >= 0 else ""
    return names[index] + suffix, index, pos + 8


def format_float(value: float) -> str:
    if math.isnan(value):
        return "nan"
    if math.isinf(value):
        return "inf" if value > 0 else "-inf"
    return f"{value:.7f}"


def decode_value(type_name: str, raw: bytes, struct_name: str | None, enum_name: str | None, names: list[str]) -> str | None:
    if type_name == "FloatProperty" and len(raw) == 4:
        return format_float(struct.unpack_from("<f", raw)[0])
    if type_name == "IntProperty" and len(raw) == 4:
        return str(struct.unpack_from("<i", raw)[0])
    if type_name == "ByteProperty":
        if len(raw) == 1:
            return str(raw[0])
        if len(raw) == 8:
            index, stored_number = struct.unpack_from("<ii", raw)
            number = stored_number - 1
            tag = names[index] + (f"_{number}" if number >= 0 else "")
            return f"{enum_name}.{tag}" if enum_name else tag
    if type_name == "StructProperty" and struct_name == "Vector" and len(raw) == 12:
        x, y, z = struct.unpack("<fff", raw)
        return f"(X={format_float(x)},Y={format_float(y)},Z={format_float(z)})"
    if type_name == "StructProperty" and struct_name == "Vector2D" and len(raw) == 8:
        x, y = struct.unpack("<ff", raw)
        return f"(X={format_float(x)},Y={format_float(y)})"
    if type_name in {"ObjectProperty", "ClassProperty", "ComponentProperty"} and len(raw) == 4:
        return f"package_index={struct.unpack_from('<i', raw)[0]}"
    if type_name == "NameProperty" and len(raw) == 8:
        index, stored_number = struct.unpack_from("<ii", raw)
        number = stored_number - 1
        return names[index] + (f"_{number}" if number >= 0 else "")
    if type_name == "ArrayProperty" and len(raw) >= 4:
        count = struct.unpack_from("<i", raw)[0]
        return f"array_count={count},element_bytes={raw[4:].hex()}"
    return None


def parse_object(data: bytes, spec: ObjectSpec, names: list[str]) -> tuple[list[dict[str, object]], int]:
    blob = data[spec.offset : spec.offset + spec.size]
    if len(blob) != spec.size:
        raise ValueError(f"Short read for {spec.name}")
    pos = 0
    net_index = struct.unpack_from("<i", blob, pos)[0]
    pos += 4
    rows: list[dict[str, object]] = []
    while pos < len(blob):
        tag_offset = pos
        name, name_index, pos = read_name(blob, pos, names)
        if name_index == names.index("None"):
            return rows, pos
        type_name, _, pos = read_name(blob, pos, names)
        size, array_index = struct.unpack_from("<ii", blob, pos)
        pos += 8
        if size < 0:
            raise ValueError(f"Negative size for {spec.name}.{name}")
        struct_name: str | None = None
        enum_name: str | None = None
        bool_value: bool | None = None
        type_data_offset = pos
        if type_name == "StructProperty":
            struct_name, _, pos = read_name(blob, pos, names)
        elif type_name == "ByteProperty":
            enum_name, _, pos = read_name(blob, pos, names)
        elif type_name == "BoolProperty":
            bool_value = blob[pos] != 0
            pos += 1
        value_offset = pos
        raw = blob[pos : pos + size]
        if len(raw) != size:
            raise ValueError(f"Short value for {spec.name}.{name}")
        pos += size
        decoded = decode_value(type_name, raw, struct_name, enum_name, names)
        if type_name == "BoolProperty":
            decoded = "true" if bool_value else "false"
        rows.append(
            {
                "tag_offset": tag_offset,
                "name": name,
                "type": type_name,
                "size": size,
                "array_index": array_index,
                "struct": struct_name,
                "enum": enum_name,
                "bool": bool_value,
                "type_data_offset": type_data_offset,
                "value_offset": value_offset,
                "raw": raw,
                "decoded": decoded,
            }
        )
    return rows, pos


def comparable(property_spec: PropertySpec, row: dict[str, object]) -> bool:
    type_name = property_spec.type_name
    decoded = row["decoded"]
    if decoded is None:
        return True
    if type_name == "FloatProperty":
        return math.isclose(float(property_spec.value), float(decoded), rel_tol=1e-6, abs_tol=1e-6)
    if type_name in {"IntProperty", "ByteProperty"}:
        return property_spec.value == decoded
    if type_name == "BoolProperty":
        return property_spec.value == decoded
    if type_name == "StructProperty" and row["struct"] in {"Vector", "Vector2D"}:
        return property_spec.value == decoded
    return True


def main() -> None:
    data = PACKAGE.read_bytes()
    evidence_text = EVIDENCE.read_text(encoding="utf-8")
    metadata, objects, expected = parse_evidence(evidence_text)
    names, names_end = parse_names(data)

    if metadata.get("PACKAGE_SHA256") != sha256(data):
        raise ValueError("Package hash does not match the UELib evidence")
    if int(metadata["PACKAGE_SIZE"]) != len(data):
        raise ValueError("Package size does not match the UELib evidence")

    lines = [
        f"PACKAGE|{PACKAGE}",
        f"PACKAGE_SIZE|{len(data)}",
        f"PACKAGE_SHA256|{sha256(data)}",
        f"UE_VERSION|{struct.unpack_from('<I', data, 4)[0]}",
        f"NAME_COUNT|{len(names)}",
        f"NAME_TABLE_END|{names_end}",
        "METHOD|Raw UE3 property-tag parser; no UELib calls",
    ]
    checked = 0
    mismatches: list[str] = []
    for spec in objects:
        if min(spec.index, spec.offset, spec.size) < 0:
            raise ValueError(f"Incomplete object metadata for {spec.name}")
        rows, end = parse_object(data, spec, names)
        lines.extend(
            [
                "",
                f"OBJECT|{spec.name}|index={spec.index}|offset={spec.offset}|size={spec.size}|sha256={sha256(data[spec.offset:spec.offset + spec.size])}",
                f"OBJECT_PARSE|net_index={struct.unpack_from('<i', data, spec.offset)[0]}|property_count={len(rows)}|end_offset={end}",
            ]
        )
        expected_by_key = {(p.name, p.array_index): p for p in expected[spec.name]}
        for row in rows:
            decoded = row["decoded"] if row["decoded"] is not None else ""
            lines.append(
                f"PROPERTY|name={row['name']}|type={row['type']}|size={row['size']}|array_index={row['array_index']}|"
                f"tag_offset={row['tag_offset']}|type_data_offset={row['type_data_offset']}|value_offset={row['value_offset']}|"
                f"raw={row['raw'].hex()}|decoded={decoded}"
            )
            prop = expected_by_key.get((str(row["name"]), int(row["array_index"])))
            if prop and prop.type_name in {"FloatProperty", "IntProperty", "ByteProperty", "BoolProperty", "StructProperty"}:
                checked += 1
                if not comparable(prop, row):
                    mismatches.append(f"{spec.name}.{row['name']}[{row['array_index']}]: UELib={prop.value!r}, raw={decoded!r}")
        if len(rows) != len(expected[spec.name]):
            mismatches.append(f"{spec.name}: UELib property count {len(expected[spec.name])}, raw count {len(rows)}")
        if end != spec.size:
            mismatches.append(f"{spec.name}: parsed end {end}, serial size {spec.size}")

    lines.extend(["", f"SCALAR_COMPARISONS|{checked}", f"MISMATCH_COUNT|{len(mismatches)}"])
    lines.extend(f"MISMATCH|{item}" for item in mismatches)
    OUTPUT.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(f"Wrote {OUTPUT}")
    print(f"Objects: {len(objects)}; scalar comparisons: {checked}; mismatches: {len(mismatches)}")
    if mismatches:
        raise SystemExit(1)


if __name__ == "__main__":
    main()
