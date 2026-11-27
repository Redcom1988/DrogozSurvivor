# Paladins additional Drogoz audio report

## Result

- Added **174 new OGG files** under `Assets/Audio/`: 64 weapon/ability files and 110 movement files.
- Added Rocket Launcher shoot, impact, and explosion sounds.
- Added Thrust launch sounds and first-person jetpack loop renders.
- Added two Salvo ready-beep variants and first-person/third-person Salvo steam loops.
- Added two distinct Fire Spit shoot sounds.
- Added 72 walking/footstep clips and 36 third-person Booster loop variants.
- Every new file is Ogg Vorbis, **44.1 kHz, stereo**, encoded at `-q:a 5`.
- Every new file passed a full FFmpeg decode test.
- The 11 existing Fire Spit explosion and impact OGG files were kept byte-for-byte unchanged.
- The movement run also kept all 75 OGG files from the first extraction unchanged.
- No file outside `tools/` and `Assets/Audio/` was changed.

`Assets/Audio/` now has 185 OGG files: 11 protected Fire Spit files and 174 new files.

## Banks and event-name recovery

| Input bank | Bank ID | Role |
| --- | --- | --- |
| `ExtractedPaladins/audio_pc/00000000.bnk` | `4223595851` (`0xFBBEF54B`) | Fire Spit shoot, Thrust launch, jetpack loop |
| `ExtractedPaladins/audio_wep/00000000.bnk` | `1158939070` (`0x451401BE`) | Rocket Launcher shoot, impact, explosion, Salvo arm sounds |

Both banks use Wwise version 120.

The bank companion name lists only contained the two earlier Fire Spit explosion/impact names. The additional event names were recovered from the local `DROGOZ_ASSETS_SF.upk` name table, written to `tools/paladins_additional_wwnames.txt`, and matched to bank event IDs by `wwiser`.

```bash
strings -a -n 4 tools/ueexplorer_output/unpacked/DROGOZ_ASSETS_SF.upk \
  | grep -E '^wep_drogoz_|^drogoz_sp_|^drogoz_mvt_' \
  | sort -u
```

## Event and WEM map

WEM lists use `;` to separate random groups. A WEM marked `base` is a deterministic layer.

| Target | Bank | Event name | Event ID | Action/container path | WEM IDs |
| --- | --- | --- | --- | --- | --- |
| Rocket shoot, 1p | WEP | `wep_drogoz_fire_1p_play` | `3216544785` | Action `752999703`; layer `1063037419`; random containers `714763407`, `1058408363` | `417355842`, `438981705`, `177226299`; `657141352`, `702485728`, `813928889`, `303817687`, `604002246` |
| Rocket shoot, 3p | WEP | `wep_drogoz_fire_3p_play` | `4132972815` | Action `295252671`; layers `627069484`, `802863093`; random containers `140208661`, `699162038` | `858821199`, `362486756`, `1036991366`; `747763866`, `636624549`, `551608673`, `623350171`, `215894332`, `962473486` |
| Rocket impact | WEP | `wep_drogoz_impact` | `2874452062` | Action `537142997`; random container `817184290` | `822096058`, `630305332`, `766726479`, `458782661` |
| Rocket explosion | WEP | `wep_drogoz_explo_play` | `670395695` | Action `721990229`; random container `672824341` | `905633586`, `439409034`, `721039125` |
| Thrust launch, 1p | PC | `drogoz_sp_thruster_launch_1p_play` | `2680482783` | Action `1059586696`; layer `852526019` | `661831707` with 0.050 s initial delay; `896071594` |
| Thrust launch, 3p | PC | `drogoz_sp_thruster_launch_play` | `603617659` | Action `247862153`; layer `908762047` | `559896919`, `879865458` |
| Thrust loop, 1p | PC | `drogoz_mvt_booster_lp_1p_play` | `1684586861` | Action `588839916`; layer `366771938`; random containers `428508392`, `725587926` | base `88663543`; `275189572`, `595792997`, `403009305`; `229493705`, `184742627`, `286766878` |
| Salvo ready beep A | WEP | One-shot action event beside `wep_drogoz_salvo_readybeep_play` | `3051239666` | Action `658992381`; sound `457042881` | `746463931` |
| Salvo ready beep B | WEP | One-shot action event beside `wep_drogoz_salvo_readybeep_play` | `3061726275` | Action `309677977`; sound `531272299` | `519152858` |
| Salvo steam loop, 1p | WEP | `wep_drogoz_salvo_ready_steam_loop_1p_play` | `3868408468` | Action `979645265`; layer `106426733` | `113761667`, `750423338` |
| Salvo steam loop, 3p | WEP | `wep_drogoz_salvo_ready_steam_loop_play` | `2719870438` | Action `445310590`; layer `502700347` | `750423338`, `874939569` |
| Fire Spit shoot, 1p | PC | `drogoz_sp_loogie_fire_1p_play` | `3765626070` | Action `522312078`; sound `785787924` | `107642942` |
| Fire Spit shoot, 3p | PC | `drogoz_sp_loogie_fire_play` | `448397160` | Action `695340343`; sound `196531835` | `46865093` |

The named Salvo event `wep_drogoz_salvo_readybeep_play` is event `3045272718`. It has zero actions in `audio_wep`. The two adjacent one-shot action events above carry the actual beep WEM files and were exported as the two Salvo arm variants.

## Output files, WEM IDs, and durations

Durations are measured from the final 44.1 kHz OGG files.

### Rocket Launcher shoot, first person

Event `3216544785`. All 3 x 5 random-layer combinations were kept. The first random group changes slowest.

| Output | Selected WEM IDs | Duration |
| --- | --- | --- |
| `drogoz_rocket_shoot_01.ogg` | `417355842`, `657141352` | 1.193 s |
| `drogoz_rocket_shoot_02.ogg` | `417355842`, `702485728` | 1.298 s |
| `drogoz_rocket_shoot_03.ogg` | `417355842`, `813928889` | 1.168 s |
| `drogoz_rocket_shoot_04.ogg` | `417355842`, `303817687` | 1.304 s |
| `drogoz_rocket_shoot_05.ogg` | `417355842`, `604002246` | 1.379 s |
| `drogoz_rocket_shoot_06.ogg` | `438981705`, `657141352` | 1.193 s |
| `drogoz_rocket_shoot_07.ogg` | `438981705`, `702485728` | 1.298 s |
| `drogoz_rocket_shoot_08.ogg` | `438981705`, `813928889` | 1.182 s |
| `drogoz_rocket_shoot_09.ogg` | `438981705`, `303817687` | 1.304 s |
| `drogoz_rocket_shoot_10.ogg` | `438981705`, `604002246` | 1.379 s |
| `drogoz_rocket_shoot_11.ogg` | `177226299`, `657141352` | 1.193 s |
| `drogoz_rocket_shoot_12.ogg` | `177226299`, `702485728` | 1.298 s |
| `drogoz_rocket_shoot_13.ogg` | `177226299`, `813928889` | 1.168 s |
| `drogoz_rocket_shoot_14.ogg` | `177226299`, `303817687` | 1.304 s |
| `drogoz_rocket_shoot_15.ogg` | `177226299`, `604002246` | 1.379 s |

### Rocket Launcher shoot, third person

Event `4132972815`. All 3 x 6 random-layer combinations were kept.

| Output | Selected WEM IDs | Duration |
| --- | --- | --- |
| `drogoz_rocket_shoot_3p_01.ogg` | `858821199`, `747763866` | 1.193 s |
| `drogoz_rocket_shoot_3p_02.ogg` | `858821199`, `636624549` | 1.298 s |
| `drogoz_rocket_shoot_3p_03.ogg` | `858821199`, `551608673` | 1.297 s |
| `drogoz_rocket_shoot_3p_04.ogg` | `858821199`, `623350171` | 1.361 s |
| `drogoz_rocket_shoot_3p_05.ogg` | `858821199`, `215894332` | 1.379 s |
| `drogoz_rocket_shoot_3p_06.ogg` | `858821199`, `962473486` | 1.364 s |
| `drogoz_rocket_shoot_3p_07.ogg` | `362486756`, `747763866` | 1.193 s |
| `drogoz_rocket_shoot_3p_08.ogg` | `362486756`, `636624549` | 1.298 s |
| `drogoz_rocket_shoot_3p_09.ogg` | `362486756`, `551608673` | 1.297 s |
| `drogoz_rocket_shoot_3p_10.ogg` | `362486756`, `623350171` | 1.361 s |
| `drogoz_rocket_shoot_3p_11.ogg` | `362486756`, `215894332` | 1.379 s |
| `drogoz_rocket_shoot_3p_12.ogg` | `362486756`, `962473486` | 1.364 s |
| `drogoz_rocket_shoot_3p_13.ogg` | `1036991366`, `747763866` | 1.193 s |
| `drogoz_rocket_shoot_3p_14.ogg` | `1036991366`, `636624549` | 1.298 s |
| `drogoz_rocket_shoot_3p_15.ogg` | `1036991366`, `551608673` | 1.297 s |
| `drogoz_rocket_shoot_3p_16.ogg` | `1036991366`, `623350171` | 1.361 s |
| `drogoz_rocket_shoot_3p_17.ogg` | `1036991366`, `215894332` | 1.379 s |
| `drogoz_rocket_shoot_3p_18.ogg` | `1036991366`, `962473486` | 1.364 s |

### Rocket projectile impact

Event `2874452062`. All four random impacts were kept.

| Output | WEM ID | Duration |
| --- | --- | --- |
| `drogoz_rocket_impact_01.ogg` | `822096058` | 0.886 s |
| `drogoz_rocket_impact_02.ogg` | `630305332` | 0.922 s |
| `drogoz_rocket_impact_03.ogg` | `766726479` | 0.966 s |
| `drogoz_rocket_impact_04.ogg` | `458782661` | 0.906 s |

### Rocket explosion

Event `670395695`. All three random explosions were kept.

| Output | WEM ID | Duration |
| --- | --- | --- |
| `drogoz_rocket_explosion_01.ogg` | `905633586` | 1.436 s |
| `drogoz_rocket_explosion_02.ogg` | `439409034` | 1.902 s |
| `drogoz_rocket_explosion_03.ogg` | `721039125` | 1.822 s |

### Thrust launch

| Output | Event ID | Selected WEM IDs | Duration |
| --- | --- | --- | --- |
| `drogoz_thrust_01.ogg` | `2680482783` | `661831707`, `896071594` | 2.164 s |
| `drogoz_thrust_02.ogg` | `603617659` | `559896919`, `879865458` | 2.094 s |

### Thrust jetpack loop, first person

Event `1684586861`. All 3 x 3 random-layer combinations were kept. WEM `88663543` is the base layer in every file.

| Output | Selected WEM IDs | Duration |
| --- | --- | --- |
| `drogoz_thrust_loop_01.ogg` | `88663543`, `275189572`, `229493705` | 34.156 s |
| `drogoz_thrust_loop_02.ogg` | `88663543`, `275189572`, `184742627` | 34.156 s |
| `drogoz_thrust_loop_03.ogg` | `88663543`, `275189572`, `286766878` | 34.156 s |
| `drogoz_thrust_loop_04.ogg` | `88663543`, `595792997`, `229493705` | 33.282 s |
| `drogoz_thrust_loop_05.ogg` | `88663543`, `595792997`, `184742627` | 33.282 s |
| `drogoz_thrust_loop_06.ogg` | `88663543`, `595792997`, `286766878` | 33.282 s |
| `drogoz_thrust_loop_07.ogg` | `88663543`, `403009305`, `229493705` | 24.550 s |
| `drogoz_thrust_loop_08.ogg` | `88663543`, `403009305`, `184742627` | 23.643 s |
| `drogoz_thrust_loop_09.ogg` | `88663543`, `403009305`, `286766878` | 23.311 s |

These files are one full TXTP render of the Wwise loop event. Unity can set them as looping clips.

### Salvo arm

| Output | Event ID | Selected WEM IDs | Duration |
| --- | --- | --- | --- |
| `drogoz_salvo_arm_01.ogg` | `3051239666` | `746463931` | 1.300 s |
| `drogoz_salvo_arm_02.ogg` | `3061726275` | `519152858` | 0.879 s |
| `drogoz_salvo_arm_steam_1p.ogg` | `3868408468` | `113761667`, `750423338` | 4.900 s |
| `drogoz_salvo_arm_steam_3p.ogg` | `2719870438` | `750423338`, `874939569` | 4.900 s |

### Fire Spit shoot

| Output | Event ID | WEM ID | Duration |
| --- | --- | --- | --- |
| `drogoz_firespit_shoot_01.ogg` | `3765626070` | `107642942` | 2.463 s |
| `drogoz_firespit_shoot_02.ogg` | `448397160` | `46865093` | 2.446 s |

## Base-name aliases

Each base name is an exact copy of variant `01`. Each alias was also decode-tested.

| Base output | Copy of | Duration |
| --- | --- | --- |
| `drogoz_rocket_shoot.ogg` | `drogoz_rocket_shoot_01.ogg` | 1.193 s |
| `drogoz_rocket_impact.ogg` | `drogoz_rocket_impact_01.ogg` | 0.886 s |
| `drogoz_rocket_explosion.ogg` | `drogoz_rocket_explosion_01.ogg` | 1.436 s |
| `drogoz_thrust.ogg` | `drogoz_thrust_01.ogg` | 2.164 s |
| `drogoz_thrust_loop.ogg` | `drogoz_thrust_loop_01.ogg` | 34.156 s |
| `drogoz_salvo_arm.ogg` | `drogoz_salvo_arm_01.ogg` | 1.300 s |
| `drogoz_firespit_shoot.ogg` | `drogoz_firespit_shoot_01.ogg` | 2.463 s |

## Exact commands

Run all commands from `C:\Personal\projects\DrogozSurvivor` in Git Bash.

### 1. Dump both banks with recovered names

```bash
python tools/wwiser/wwiser.py -d txt \
  -nl tools/paladins_additional_wwnames.txt \
  ExtractedPaladins/audio_pc/00000000.bnk \
  -dn tools/paladins_additional_audio_pc_named.txt

python tools/wwiser/wwiser.py -d txt \
  -nl tools/paladins_additional_wwnames.txt \
  ExtractedPaladins/audio_wep/00000000.bnk \
  -dn tools/paladins_additional_audio_wep_named.txt
```

`wwiser` appends `.txt`, so the dump files are:

- `tools/paladins_additional_audio_pc_named.txt.txt`
- `tools/paladins_additional_audio_wep_named.txt.txt`

### 2. Generate event TXTP recipes

```bash
python tools/wwiser/wwiser.py -d none \
  -nl tools/paladins_additional_wwnames.txt \
  ExtractedPaladins/audio_pc/00000000.bnk \
  -g -gf 448397160 3765626070 603617659 2680482783 1684586861 2504410618 \
  -go tools/paladins_additional_txtp_pc \
  -gw ../paladins_additional_wem_pc

python tools/wwiser/wwiser.py -d none \
  -nl tools/paladins_additional_wwnames.txt \
  ExtractedPaladins/audio_wep/00000000.bnk \
  -g -gf 3216544785 4132972815 2874452062 670395695 3045272718 2719870438 3868408468 1804202886 \
  -go tools/paladins_additional_txtp_wep \
  -gw ../paladins_additional_wem_wep

python tools/wwiser/wwiser.py -d none \
  -nl tools/paladins_additional_wwnames.txt \
  ExtractedPaladins/audio_wep/00000000.bnk \
  -g -gf 3051239666 3061726275 \
  -go tools/paladins_additional_txtp_wep \
  -gw ../paladins_additional_wem_wep
```

The empty named Salvo event `3045272718` creates no TXTP. The two one-shot action events create:

- `tools/paladins_additional_txtp_wep/00000000-0210-event.txtp`
- `tools/paladins_additional_txtp_wep/00000000-0212-event.txtp`

### 3. Place bank copies beside the TXTP folders

```bash
mkdir -p tools/paladins_additional_wem_pc \
  tools/paladins_additional_wem_wep \
  tools/rendered_wav_additional

cp ExtractedPaladins/audio_pc/00000000.bnk \
  tools/paladins_additional_wem_pc/00000000.bnk

cp ExtractedPaladins/audio_wep/00000000.bnk \
  tools/paladins_additional_wem_wep/00000000.bnk
```

### 4. Generate every random variant, decode, encode, and test

The exact extraction script is `tools/extract_paladins_additional_audio.py`.

```bash
python tools/extract_paladins_additional_audio.py \
  > tools/paladins_additional_audio_extraction.log 2>&1
```

The script changes each TXTP random group from `>1` to the selected variant. It keeps the Wwise layers, source volumes, and master volume. It then runs these commands for every primary output. This is the exact first rocket shoot example:

```bash
./tools/vgmstream/vgmstream-cli.exe -w -i \
  -o tools/rendered_wav_additional/drogoz_rocket_shoot_01.wav \
  tools/paladins_additional_txtp_variants/wep_drogoz_fire_1p_play_r__1_1.txtp

ffmpeg -y -nostdin \
  -i tools/rendered_wav_additional/drogoz_rocket_shoot_01.wav \
  -ar 44100 -ac 2 \
  -c:a libvorbis -q:a 5 \
  Assets/Audio/drogoz_rocket_shoot_01.ogg

ffmpeg -v error -nostdin \
  -i Assets/Audio/drogoz_rocket_shoot_01.ogg \
  -f null -

ffprobe -v error \
  -show_entries stream=codec_name,sample_rate,channels:format=duration \
  -of json \
  Assets/Audio/drogoz_rocket_shoot_01.ogg
```

The script writes full per-file metadata, WEM selections, durations, hashes, and decode results to `tools/paladins_additional_audio_metadata.json`.

### 5. Independent final decode test

This command fully decoded all 75 OGG files present after the first extraction, including the 11 protected Fire Spit files. It produced no errors.

```bash
for f in Assets/Audio/*.ogg; do
  ffmpeg -v error -nostdin -i "$f" -f null - || exit 1
done
```

This command checked all 64 new files and the protected-file hashes:

```bash
python -c 'import json,hashlib,pathlib; d=json.load(open("tools/paladins_additional_audio_metadata.json")); rows=d["outputs"]; assert len(rows)==64; assert all(r["decode_test"]=="pass" and r["codec"]=="vorbis" and r["sample_rate"]==44100 and r["channels"]==2 for r in rows); p=pathlib.Path("Assets/Audio"); assert all(hashlib.sha256((p/n).read_bytes()).hexdigest()==h for n,h in d["protected_files"].items()); print("64 new OGG files: Vorbis, 44.1 kHz, stereo, decode pass; 11 protected Fire Spit files unchanged")'
```

## Notes

- `audio_pc` sources are already 44.1 kHz. `audio_wep` sources are 48 kHz and were resampled to 44.1 kHz.
- Mono impact, explosion, and Salvo beep sources were converted to stereo. Multichannel Wwise mixes were reduced to stereo by `vgmstream`.
- No loudness normalization was added. The Wwise event mix and source volumes were kept.
- `wwiser` reported missing Wwise buses because `init.bnk` was not supplied. This did not block TXTP generation or decoding.
- `ww2ogg` was not needed. `vgmstream r2168` decoded the Wwise Vorbis data directly.
- Tools used: `wwiser v20260808`, `vgmstream r2168`, and `ffmpeg/ffprobe 9.0.1`.

## Drogoz walking and third-person Booster addendum

### Result

- Added **110 new OGG files**: 108 variants and 2 base-name aliases.
- Added 36 third-person walking/footstep mixes.
- Added 36 first-person walking/footstep mixes.
- Added 36 third-person Booster/jetpack loop mixes.
- All 110 files are Ogg Vorbis, 44.1 kHz, stereo, and passed a full decode test.
- All 75 OGG files that existed before this movement run stayed byte-for-byte unchanged.

### Movement event map

| Target | Bank | Event name | Event ID | Action/container path | WEM IDs |
| --- | --- | --- | --- | --- | --- |
| Walk/footstep, 3p | PC | `drogoz_mvt_footstep_default_3p_play` | `3988310844` | Action `739938855`; switch `197432338`, state `973285255=2299321487`; layers `967524479`, `90020433`; random containers `10452322`, `536602367` | `288161134`, `567391607`, `8003191`, `454217273`, `622430070`, `291849991`; `276575478`, `183091717`, `835724797`, `734584813`, `657213717`, `74387736` |
| Walk/footstep, 1p | PC | `drogoz_mvt_footstep_default_1p_play` | `1526680362` | Action `408753403`; layer `708140740`; switch `236744447`, default state `2469620754=2654748154`; random containers `1007368178`, `92519058` | `716120547`, `669934075`, `990661893`, `225563611`, `312135096`, `207869993`; `603847242`, `343487375`, `695227378`, `944315396`, `456690172`, `591043344` |
| Booster loop, 3p | PC | `drogoz_mvt_booster_play` | `2504410618` | Action `789017730`; layers `91529881`, `143770542`, `99055418`, `930663135`; random containers `507609667`, `677163608`, `86370299`, `790106612` | base `88663543`; `70057739`, `582684334`; `153449253`, `711011469`; `70057739`, `582684334`, `58293429`; `153449253`, `711011469`, `137357002`; base `88663543` |

The 3p Booster loop is a different event from the existing 1p `drogoz_thrust_loop_*` files. The existing 1p files use event `1684586861` (`drogoz_mvt_booster_lp_1p_play`). The new 3p files use event `2504410618` (`drogoz_mvt_booster_play`).

The footstep files use the default movement branches. They do not include the extra surface-switch layer or skin-specific footstep events.

### Output layout and durations

Variant numbers use row-major order. The first random group changes slowest.

| Outputs | Event ID | Variant count | Duration range |
| --- | --- | --- | --- |
| `drogoz_walk_01.ogg` through `drogoz_walk_36.ogg` | `3988310844` | 36, all 6 x 6 mixes | 0.589-0.676 s |
| `drogoz_walk_1p_01.ogg` through `drogoz_walk_1p_36.ogg` | `1526680362` | 36, all 6 x 6 mixes | 0.456-0.545 s |
| `drogoz_booster_loop_3p_01.ogg` through `drogoz_booster_loop_3p_36.ogg` | `2504410618` | 36, all 2 x 2 x 3 x 3 mixes | 33.176-33.708 s |

| Base alias | Copy of | Duration |
| --- | --- | --- |
| `drogoz_walk.ogg` | `drogoz_walk_01.ogg` | 0.656 s |
| `drogoz_booster_loop_3p.ogg` | `drogoz_booster_loop_3p_01.ogg` | 33.708 s |

Full per-file WEM selections, durations, hashes, and decode results are in `tools/paladins_movement_audio_metadata.json`.

The Booster files are one full TXTP render of the Wwise loop event. Unity can set them as looping clips.

### Exact movement commands

Run from `C:\Personal\projects\DrogozSurvivor` in Git Bash.

The two footstep names were added to `tools/paladins_additional_wwnames.txt`.

```bash
python tools/wwiser/wwiser.py -d txt \
  -nl tools/paladins_additional_wwnames.txt \
  ExtractedPaladins/audio_pc/00000000.bnk \
  -dn tools/paladins_movement_audio_pc_named.txt

python tools/wwiser/wwiser.py -d none \
  -nl tools/paladins_additional_wwnames.txt \
  ExtractedPaladins/audio_pc/00000000.bnk \
  -g -gf 1526680362 3988310844 2504410618 \
  -go tools/paladins_movement_txtp_pc \
  -gw ../paladins_additional_wem_pc

mkdir -p tools/rendered_wav_movement

python tools/extract_paladins_movement_audio.py \
  > tools/paladins_movement_audio_extraction.log 2>&1
```

`wwiser` writes the dump to `tools/paladins_movement_audio_pc_named.txt.txt`. The extraction script uses the existing bank copy at `tools/paladins_additional_wem_pc/00000000.bnk`.

The script fixes each TXTP random group, keeps the Wwise layers and source volumes, then runs these commands for every variant. These are the exact first footstep and first 3p Booster examples:

```bash
./tools/vgmstream/vgmstream-cli.exe -w -i \
  -o tools/rendered_wav_movement/drogoz_walk_01.wav \
  tools/paladins_movement_txtp_variants/drogoz_mvt_footstep_default_3p_play_973285255_2299321487_r__1_1.txtp

ffmpeg -y -nostdin \
  -i tools/rendered_wav_movement/drogoz_walk_01.wav \
  -ar 44100 -ac 2 \
  -c:a libvorbis -q:a 5 \
  Assets/Audio/drogoz_walk_01.ogg

./tools/vgmstream/vgmstream-cli.exe -w -i \
  -o tools/rendered_wav_movement/drogoz_booster_loop_3p_01.wav \
  tools/paladins_movement_txtp_variants/drogoz_mvt_booster_play_r__1_1_1_1.txtp

ffmpeg -y -nostdin \
  -i tools/rendered_wav_movement/drogoz_booster_loop_3p_01.wav \
  -ar 44100 -ac 2 \
  -c:a libvorbis -q:a 5 \
  Assets/Audio/drogoz_booster_loop_3p_01.ogg
```

### Movement decode verification

This command fully decoded all 185 OGG files after the movement extraction. It produced no errors.

```bash
for f in Assets/Audio/*.ogg; do
  ffmpeg -v error -nostdin -i "$f" -f null - || exit 1
done
```

This command checked all 110 movement outputs and the hashes of all 75 earlier OGG files:

```bash
python -c 'import json,hashlib,pathlib; d=json.load(open("tools/paladins_movement_audio_metadata.json")); rows=d["outputs"]; assert len(rows)==110; assert all(r["decode_test"]=="pass" and r["codec"]=="vorbis" and r["sample_rate"]==44100 and r["channels"]==2 for r in rows); p=pathlib.Path("Assets/Audio"); assert all(hashlib.sha256((p/n).read_bytes()).hexdigest()==h for n,h in d["protected_existing_ogg_files"].items()); print("110 new OGG files: Vorbis, 44.1 kHz, stereo, decode pass; 75 existing OGG files unchanged")'
```
