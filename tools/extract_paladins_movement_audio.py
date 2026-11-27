#!/usr/bin/env python3
"""Extract Drogoz footsteps and the third-person Booster loop to OGG.

Run from the DrogozSurvivor project root:
    python tools/extract_paladins_movement_audio.py

Only files under tools/ and Assets/Audio are written. Every OGG file that
already exists is hashed before and after the run and must stay unchanged.
"""

from __future__ import annotations

import hashlib
import itertools
import json
import re
import shutil
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
TOOLS = ROOT / "tools"
AUDIO = ROOT / "Assets" / "Audio"
SOURCE_TXTP = TOOLS / "paladins_movement_txtp_pc"
VARIANT_TXTP = TOOLS / "paladins_movement_txtp_variants"
WAV_DIR = TOOLS / "rendered_wav_movement"
METADATA_PATH = TOOLS / "paladins_movement_audio_metadata.json"

VGMSTREAM = TOOLS / "vgmstream" / "vgmstream-cli.exe"
FFMPEG = "ffmpeg"
FFPROBE = "ffprobe"

BANK = "ExtractedPaladins/audio_pc/00000000.bnk"
BANK_ID = 4223595851


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for block in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def run(command: list[str]) -> None:
    subprocess.run(command, cwd=ROOT, check=True)


def slug(text: str) -> str:
    return re.sub(r"[^A-Za-z0-9_.-]+", "_", text).strip("_")


def probe(path: Path) -> dict:
    result = subprocess.run(
        [
            FFPROBE,
            "-v",
            "error",
            "-show_entries",
            "stream=codec_name,sample_rate,channels:format=duration",
            "-of",
            "json",
            str(path),
        ],
        cwd=ROOT,
        check=True,
        capture_output=True,
        text=True,
    )
    data = json.loads(result.stdout)
    stream = data["streams"][0]
    return {
        "codec": stream["codec_name"],
        "sample_rate": int(stream["sample_rate"]),
        "channels": int(stream["channels"]),
        "duration": float(data["format"]["duration"]),
    }


def decode_test(path: Path) -> None:
    run([FFMPEG, "-v", "error", "-nostdin", "-i", str(path), "-f", "null", "-"])


def random_group_count(lines: list[str]) -> int:
    return sum(
        1
        for line in lines
        if re.match(r"^\s*group\s*=\s*-R\d+>1(?:\s|$)", line)
    )


def make_variant_recipe(lines: list[str], selections: tuple[int, ...]) -> str:
    output: list[str] = []
    group_index = 0
    for line in lines:
        if re.match(r"^\s*group\s*=\s*-R\d+>1(?:\s|$)", line):
            selection = selections[group_index]
            line = re.sub(
                r"(^\s*group\s*=\s*-R\d+)>1",
                lambda match: f"{match.group(1)}>{selection}",
                line,
                count=1,
            )
            group_index += 1
        output.append(line)
    if group_index != len(selections):
        raise ValueError(
            f"Recipe has {group_index} random groups, got {len(selections)} selections"
        )
    return "\n".join(output) + "\n"


def selected_wem_ids(lines: list[str], selections: tuple[int, ...]) -> list[int]:
    selected: list[int] = []
    pending: list[int] = []
    group_index = 0

    def append_pending() -> None:
        selected.extend(pending)
        pending.clear()

    for line in lines:
        stripped = line.strip()
        if not stripped or stripped.startswith("#"):
            continue
        ids = [int(value) for value in re.findall(r"##(\d+)\.wem", stripped)]
        if ids:
            pending.extend(ids)
            continue
        if re.match(r"^group\s*=\s*-R\d+>1(?:\s|$)", stripped):
            match = re.match(r"^group\s*=\s*-R(\d+)>1(?:\s|$)", stripped)
            if match is None:
                raise ValueError(f"Cannot read random-group size: {stripped}")
            group_size = int(match.group(1))
            choice = selections[group_index] - 1
            if len(pending) == group_size + 1:
                selected.append(pending[0])
                candidates = pending[1:]
            elif len(pending) == group_size:
                candidates = pending
            else:
                raise ValueError(
                    f"Random group has {len(pending)} WEM lines, expected {group_size} "
                    "or one deterministic base plus the candidates"
                )
            if choice < 0 or choice >= len(candidates):
                raise ValueError(f"Random choice {choice + 1} is out of range")
            selected.append(candidates[choice])
            pending.clear()
            group_index += 1
        elif stripped.startswith("group ="):
            append_pending()
    append_pending()
    return selected


def add_event(
    plan: list[dict],
    *,
    recipe: Path,
    event_name: str,
    event_id: int,
    output_stem: str,
    group_counts: tuple[int, ...],
    state: str = "",
) -> None:
    lines = recipe.read_text(encoding="utf-8").splitlines()
    actual_groups = random_group_count(lines)
    if actual_groups != len(group_counts):
        raise ValueError(
            f"{recipe}: expected {len(group_counts)} random groups, found {actual_groups}"
        )
    ranges = [range(1, count + 1) for count in group_counts]
    for variant_index, selections in enumerate(itertools.product(*ranges), start=1):
        plan.append(
            {
                "recipe": recipe,
                "event_name": event_name,
                "event_id": event_id,
                "output_stem": f"{output_stem}_{variant_index:02d}",
                "selections": selections,
                "group_counts": group_counts,
                "state": state,
                "recipe_lines": lines,
            }
        )


def build_plan() -> list[dict]:
    plan: list[dict] = []
    add_event(
        plan,
        recipe=SOURCE_TXTP
        / "drogoz_mvt_footstep_default_3p_play [973285255=2299321487] {r}.txtp",
        event_name="drogoz_mvt_footstep_default_3p_play",
        event_id=3988310844,
        output_stem="drogoz_walk",
        group_counts=(6, 6),
        state="973285255=2299321487",
    )
    add_event(
        plan,
        recipe=SOURCE_TXTP / "drogoz_mvt_footstep_default_1p_play {r}.txtp",
        event_name="drogoz_mvt_footstep_default_1p_play",
        event_id=1526680362,
        output_stem="drogoz_walk_1p",
        group_counts=(6, 6),
        state="2469620754=2654748154 (default branch)",
    )
    add_event(
        plan,
        recipe=SOURCE_TXTP / "drogoz_mvt_booster_play {r}.txtp",
        event_name="drogoz_mvt_booster_play",
        event_id=2504410618,
        output_stem="drogoz_booster_loop_3p",
        group_counts=(2, 2, 3, 3),
    )
    return plan


def main() -> None:
    if not VGMSTREAM.is_file():
        raise FileNotFoundError(VGMSTREAM)
    if shutil.which(FFMPEG) is None or shutil.which(FFPROBE) is None:
        raise RuntimeError("ffmpeg and ffprobe must be on PATH")

    AUDIO.mkdir(parents=True, exist_ok=True)
    VARIANT_TXTP.mkdir(parents=True, exist_ok=True)
    WAV_DIR.mkdir(parents=True, exist_ok=True)

    protected = {path.name: sha256(path) for path in sorted(AUDIO.glob("*.ogg"))}
    plan = build_plan()
    planned_names = {f"{item['output_stem']}.ogg" for item in plan}
    overlap = planned_names.intersection(protected)
    if overlap:
        raise ValueError(f"Refusing to overwrite existing files: {sorted(overlap)}")

    records: list[dict] = []
    for item in plan:
        selections = item["selections"]
        selection_tag = "_".join(str(value) for value in selections)
        variant_name = f"{slug(item['recipe'].stem)}__{selection_tag}.txtp"
        variant_txtp = VARIANT_TXTP / variant_name
        variant_txtp.write_text(
            make_variant_recipe(item["recipe_lines"], selections), encoding="utf-8"
        )

        wav_path = WAV_DIR / f"{item['output_stem']}.wav"
        ogg_path = AUDIO / f"{item['output_stem']}.ogg"
        wem_ids = selected_wem_ids(item["recipe_lines"], selections)

        run(
            [
                str(VGMSTREAM),
                "-w",
                "-i",
                "-o",
                str(wav_path),
                str(variant_txtp),
            ]
        )
        run(
            [
                FFMPEG,
                "-y",
                "-nostdin",
                "-i",
                str(wav_path),
                "-ar",
                "44100",
                "-ac",
                "2",
                "-c:a",
                "libvorbis",
                "-q:a",
                "5",
                str(ogg_path),
            ]
        )

        info = probe(ogg_path)
        if info["codec"] != "vorbis":
            raise ValueError(f"{ogg_path}: expected Vorbis, got {info['codec']}")
        if info["sample_rate"] != 44100 or info["channels"] != 2:
            raise ValueError(f"{ogg_path}: expected 44.1 kHz stereo, got {info}")
        if info["duration"] <= 0:
            raise ValueError(f"{ogg_path}: empty output")
        decode_test(ogg_path)

        records.append(
            {
                "output": ogg_path.name,
                "event_name": item["event_name"],
                "bank": BANK,
                "bank_id": BANK_ID,
                "event_id": item["event_id"],
                "state": item["state"],
                "wem_ids": wem_ids,
                "random_selections": list(selections),
                "duration_seconds": round(info["duration"], 3),
                "sample_rate": info["sample_rate"],
                "channels": info["channels"],
                "codec": info["codec"],
                "recipe": str(variant_txtp.relative_to(ROOT)).replace("\\", "/"),
                "wav": str(wav_path.relative_to(ROOT)).replace("\\", "/"),
                "sha256": sha256(ogg_path),
                "decode_test": "pass",
            }
        )

    aliases = {
        "drogoz_walk.ogg": "drogoz_walk_01.ogg",
        "drogoz_booster_loop_3p.ogg": "drogoz_booster_loop_3p_01.ogg",
    }
    by_name = {record["output"]: record for record in records}
    for alias_name, source_name in aliases.items():
        source = AUDIO / source_name
        alias = AUDIO / alias_name
        shutil.copyfile(source, alias)
        info = probe(alias)
        decode_test(alias)
        source_record = by_name[source_name]
        records.append(
            {
                "output": alias_name,
                "alias_of": source_name,
                "event_name": source_record["event_name"],
                "bank": source_record["bank"],
                "bank_id": source_record["bank_id"],
                "event_id": source_record["event_id"],
                "state": source_record["state"],
                "wem_ids": source_record["wem_ids"],
                "duration_seconds": round(info["duration"], 3),
                "sample_rate": info["sample_rate"],
                "channels": info["channels"],
                "codec": info["codec"],
                "sha256": sha256(alias),
                "decode_test": "pass",
            }
        )

    for name, old_hash in protected.items():
        path = AUDIO / name
        if not path.is_file() or sha256(path) != old_hash:
            raise ValueError(f"Existing OGG file changed: {name}")

    metadata = {
        "tools": {
            "wwiser": "v20260808",
            "vgmstream": "r2168",
            "ffmpeg": "9.0.1",
        },
        "protected_existing_ogg_count": len(protected),
        "protected_existing_ogg_files": protected,
        "outputs": records,
    }
    METADATA_PATH.write_text(
        json.dumps(metadata, indent=2) + "\n", encoding="utf-8"
    )
    print(f"Wrote {len(records)} OGG files and passed every decode test.")
    print(f"Metadata: {METADATA_PATH.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
