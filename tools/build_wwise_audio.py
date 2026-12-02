#!/usr/bin/env python3
"""Build the Drogoz Wwise project, events, attenuations, and soundbank.

Requirements:
- Wwise 2023.1.8.8601 authoring tools.
- A running WwiseConsole WAAPI server for the Drogoz project.
- ffmpeg on PATH.
"""

from __future__ import annotations

import json
import math
import subprocess
from pathlib import Path

from waapi import WaapiClient

ROOT = Path(r"C:\Personal\projects\DrogozSurvivor")
AUDIO = ROOT / "Assets" / "Audio"
PROJECT = ROOT / "DrogozSurvivorWWISE" / "DrogozSurvivorWWISE.wproj"
ORIGINALS = ROOT / "DrogozSurvivorWWISE" / "Originals"
WAAPI_URL = "ws://127.0.0.1:8091/waapi"

GROUPS = [
    ("RocketShoot", "drogoz_rocket_shoot_3p_", None, 0.22, 45, "DrogozWeaponAttenuation", False),
    ("RocketImpact", "drogoz_rocket_impact_", None, 0.28, 40, "DrogozWeaponAttenuation", False),
    ("RocketExplosion", "drogoz_rocket_explosion_", None, 0.45, 55, "DrogozWeaponAttenuation", False),
    ("Thrust", "drogoz_thrust", "drogoz_thrust_loop", 0.30, 40, "DrogozAbilityAttenuation", False),
    ("SalvoArm", "drogoz_salvo_arm", None, 0.30, 35, "DrogozAbilityAttenuation", False),
    ("FireSpitShoot", "drogoz_firespit_shoot", "drogoz_firespit_shoot_", 0.28, 40, "DrogozAbilityAttenuation", False),
    ("FireSpitExplosion", "drogoz_firespit_explosion_", None, 0.45, 55, "DrogozAbilityAttenuation", False),
    ("FireSpitImpact", "drogoz_firespit_impact", None, 0.30, 35, "DrogozAbilityAttenuation", False),
    ("Walk", "drogoz_walk_", "drogoz_walk_1p_", 0.15, 18, "DrogozFootstepAttenuation", False),
    ("BoosterLoop", "drogoz_booster_loop_3p", None, 0.09, 22, "DrogozBoosterAttenuation", True),
    ("DragonPunchLaunch", "drogoz_dragonpunch_launch", None, 0.45, 60, "DrogozUltimateAttenuation", False),
    ("DragonPunchLoop", "drogoz_dragonpunch_loop", None, 0.50, 60, "DrogozUltimateAttenuation", True),
    ("DragonPunchImpact", "drogoz_dragonpunch_impact", None, 0.65, 80, "DrogozUltimateAttenuation", False),
    ("DragonPunchShutdown", "drogoz_dragonpunch_shutdown", None, 0.30, 40, "DrogozAbilityAttenuation", False),
]

ATTENUATIONS = {
    "DrogozWeaponAttenuation": 55,
    "DrogozAbilityAttenuation": 55,
    "DrogozFootstepAttenuation": 18,
    "DrogozBoosterAttenuation": 22,
    "DrogozUltimateAttenuation": 80,
}


def volume_db(linear: float) -> float:
    return 20 * math.log10(max(0.0001, linear))


def select_files():
    result = {}
    for group, prefix, exclude, *_ in GROUPS:
        files = []
        for path in AUDIO.glob("*.ogg"):
            name = path.name.lower()
            if not name.startswith(prefix.lower()):
                continue
            if exclude and name.startswith(exclude.lower()):
                continue
            files.append(path)
        files.sort(key=lambda p: p.name)
        if not files:
            raise RuntimeError(f"No audio files for {group}")
        result[group] = files
    return result


def convert_to_wav(files):
    ORIGINALS.mkdir(parents=True, exist_ok=True)
    for source in files:
        target = ORIGINALS / (source.stem + ".wav")
        if target.exists() and target.stat().st_mtime >= source.stat().st_mtime:
            continue
        subprocess.run([
            "ffmpeg", "-nostdin", "-y", "-loglevel", "error",
            "-i", str(source), "-c:a", "pcm_s16le", str(target)
        ], check=True)
        print("WAV", target.name)


def ensure_folder(client, parent, name):
    return client.call("ak.wwise.core.object.create", {
        "parent": parent,
        "type": "Folder",
        "name": name,
        "onNameConflict": "merge",
    })["id"]


def build_project(files_by_group):
    manifest = {}
    with WaapiClient(url=WAAPI_URL, allow_exception=True) as client:
        actor_root = ensure_folder(client, r"\Actor-Mixer Hierarchy\Default Work Unit", "Drogoz")
        event_root = ensure_folder(client, r"\Events\Default Work Unit", "Drogoz")

        attenuation_ids = {}
        for name, radius in ATTENUATIONS.items():
            created = client.call("ak.wwise.core.object.create", {
                "parent": r"\Attenuations\Default Work Unit",
                "type": "Attenuation",
                "name": name,
                "onNameConflict": "merge",
            })
            attenuation_ids[name] = created["id"]
            client.call("ak.wwise.core.object.set", {
                "objects": [{"object": created["id"], "@RadiusMax": radius}],
                "onNameConflict": "merge",
            })

        bank = client.call("ak.wwise.core.object.create", {
            "parent": r"\SoundBanks\Default Work Unit",
            "type": "SoundBank",
            "name": "DrogozSoundbank",
            "onNameConflict": "merge",
        })

        for group, prefix, exclude, linear_volume, max_distance, attenuation_name, looping in GROUPS:
            sources = files_by_group[group]
            actor_group = ensure_folder(client, actor_root, group)
            event_group = ensure_folder(client, event_root, group)
            imports = []
            for source in sources:
                wav = ORIGINALS / (source.stem + ".wav")
                imports.append({
                    "audioFile": str(wav),
                    "objectPath": f"\\Actor-Mixer Hierarchy\\Default Work Unit\\Drogoz\\{group}\\<Sound SFX>{source.stem}",
                })
            for start in range(0, len(imports), 40):
                client.call("ak.wwise.core.audio.import", {
                    "importOperation": "useExisting",
                    "default": {"importLanguage": "SFX"},
                    "imports": imports[start:start + 40],
                }, {"platform": "Windows", "return": ["id", "name"]})

            sound_updates = []
            event_names = []
            for source in sources:
                stem = source.stem
                sound_path = f"\\Actor-Mixer Hierarchy\\Default Work Unit\\Drogoz\\{group}\\{stem}"
                event_name = "Play_" + stem
                event_names.append(event_name)
                sound_updates.append({
                    "object": sound_path,
                    "@Volume": volume_db(linear_volume),
                    "@IsLoopingEnabled": looping,
                    "@Attenuation": attenuation_ids[attenuation_name],
                })
                client.call("ak.wwise.core.object.create", {
                    "parent": f"\\Events\\Default Work Unit\\Drogoz\\{group}",
                    "type": "Event",
                    "name": event_name,
                    "onNameConflict": "merge",
                    "children": [{
                        "name": "",
                        "type": "Action",
                        "@ActionType": 1,
                        "@Target": sound_path,
                    }],
                })
            client.call("ak.wwise.core.object.set", {
                "objects": sound_updates,
                "onNameConflict": "merge",
            })
            client.call("ak.wwise.core.soundbank.setInclusions", {
                "soundbank": bank["id"],
                "operation": "add",
                "inclusions": [{
                    "object": f"\\Events\\Default Work Unit\\Drogoz\\{group}",
                    "filter": ["events", "structures", "media"],
                }],
            })
            manifest[group] = {
                "events": event_names,
                "volume": linear_volume,
                "max_distance": max_distance,
                "loop": looping,
            }
            print("WWISE_GROUP", group, len(sources))

        client.call("ak.wwise.core.project.save", {})
    return manifest


def main():
    files_by_group = select_files()
    all_files = [path for paths in files_by_group.values() for path in paths]
    print("AUDIO_FILES", len(all_files))
    convert_to_wav(all_files)
    manifest = build_project(files_by_group)
    output = ROOT / "DrogozSurvivorWWISE" / "drogoz_sound_manifest.json"
    output.write_text(json.dumps(manifest, indent=2), encoding="utf-8")
    print("MANIFEST", output)


if __name__ == "__main__":
    main()
