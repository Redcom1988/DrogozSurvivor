# Dragon Punch — audio and VFX

Assets, extraction recipes, and per-phase specs for the Dragon Punch special.

Written so another agent can implement it without re-discovering the pipeline.

---

## 1. Status

| Item | State |
| --- | --- |
| Game audio events for the punch | **exist**, 8 default plus per-skin variants |
| Event IDs | **done**, all 8 confirmed present in the bank |
| txtp recipes | **done**, 7 files, render verified with vgmstream |
| Extraction script entries | **done**, 7 added, plan builds clean |
| `DrogozSounds` wiring | **done**, arrays, three one-shots, loop start and stop |
| OGG files in the mod | **blocked**, ffmpeg is not on this machine |
| Wwise project | `DrogozSurvivorWWISE/`, active |
| Shipped soundbank | `DrogozSoundbank.bnk`, version 150, 17 MB |
| `Play_` events for the punch | **not yet**, step 5 |
| Existing reusable audio | booster loop, thrust, rocket, salvo arm, fire spit |
| Thruster particle prefab | done, `fxDrogozThrust.prefab` |
| Impact burst | missing, can be rebuilt from the fire spit explosion |
| Cone blast VFX for the Reign variant | missing |
| Camera or screen effects | missing |

---

## 2. The game audio events

These are `AkEvent` names inside `DROGOZ_ASSETS_SF.upk`. Default skin first.

| Event | ID | Phase |
| --- | --- | --- |
| `drogoz_sp_dragonpunch_launch_play` | 281945785 | launch, third person |
| `drogoz_sp_dragonpunch_launch_1p_play` | 739477653 | launch, first person |
| `drogoz_sp_dragonpunch_lp_play` | 1211470466 | flight loop start |
| `drogoz_sp_dragonpunch_lp_stop` | 1854483420 | flight loop stop |
| `drogoz_sp_dragonpunch_impact_play` | 2528685296 | impact, third person |
| `drogoz_sp_dragonpunch_impact_1p_play` | 3139391902 | impact, first person |
| `drogoz_sp_dragonpunch_shutdown_play` | 1287547120 | recovery, third person |
| `drogoz_sp_dragonpunch_shutdown_1p_play` | 4181812638 | recovery, first person |
| `drogoz_sp_abilityultimate_play` | not in this bank | ultimate voice line |

The IDs are the 32-bit **FNV-1** hash of the event name. That was verified against six events already in the mod, all six matched exactly. So any missing event ID can be computed instead of dumped.

`drogoz_sp_abilityultimate_play` is not in the champion bank, so it is a voice bank asset. Skip it or find its bank separately.

`lp_stop` has no audio of its own. It is a stop action, so it needs no `.txtp`. Posting it just stops the loop.

`lp` means loop. The punch has a dedicated loop, which is exactly what a 6 s flight needs.

### Per-skin variants

Some skins rename the events:

| Skin | Events |
| --- | --- |
| skin02 | `drogoz_skin02_sp_dragonpunch_launch_play`, `_lp_play`, `_lp_stop`, plus 1p versions |
| skin04 | `drogoz_skin04_sp_ult_dragonpunch_launch_play`, `_launchandfly_1p_play`, `_lp_play`, `_impact_play`, `_shutdown_play`, `_roar_play` |
| skin05 | same as skin04 but only some 1p variants |
| skin06 | same as skin04 |

Skin04-06 have a `_roar_play`, which the default skin does not. If Terrormorph (skin01) becomes playable, check whether its events are the generic ones or a `skin01` set. From the listing, `skin01` has `sp_abilityultimate_play` but no `dragonpunch_*`, so it uses the default set.

---

## 3. Two audio paths, Wwise first

The mod does **not** just play OGG files. `DrogozSounds` has two modes and picks one at startup.

### Path A — Wwise, the real path

`UseWwise` is true when the plugin folder contains a custom soundbank:

```
<plugin dir>/SoundBanks/DrogozSoundbank.bnk
<plugin dir>/DrogozSoundbank.bnk
```

The bank must have a `BKHD` header and **bank version 150**, which is the game's Wwise version. If either check fails, the mod logs a warning and falls back to Path B.

The bank is queued with `SoundAPI.SoundBanks.Add(bankData)`.

### Path B — Unity AudioClip fallback

If the bank is missing or invalid, the mod loads the `.ogg` files from the asset bundle and plays them with an `AudioSource`.

### The naming contract

This is the part that matters, and it is easy to get wrong.

`EventNames()` builds every Wwise event name from the clip name:

```csharp
events[i] = "Play_" + clips[i].name;
```

So:

| OGG file name | Wwise event name |
| --- | --- |
| `drogoz_rocket_shoot_3p_01` | `Play_drogoz_rocket_shoot_3p_01` |
| `drogoz_booster_loop_3p` | `Play_drogoz_booster_loop_3p` |

The OGG file name must match the event name **exactly**, minus the `Play_` prefix. If the two disagree, the sound is silent in Wwise mode and works in fallback mode, which is a confusing bug to chase.

So every new sound needs **both**:

1. an `.ogg` in the bundle, for the fallback and for the clip length
2. a matching `Play_<name>` event inside the custom bank, for the real path

---

## 4. The Wwise project

| Thing | Path |
| --- | --- |
| Wwise project | `DrogozSurvivorWWISE/` |
| Work unit | `Events/Default Work Unit.wwu` |
| Generated bank | `GeneratedSoundBanks/Windows/DrogozSoundbank.bnk` |
| Bank shipped with the mod | `Assets/Audio/DrogozSoundbank.bnk` |
| Event list dump | `GeneratedSoundBanks/Windows/DrogozSoundbank.txt` |

The event list dump is the fastest way to confirm what the bank actually contains:

```
Event   ID   Name   Wwise Object Path
19111664  Play_drogoz_firespit_explosion_09  \Default Work Unit\Drogoz\FireSpitExplosion\...
```

Events are grouped by folder under `Drogoz\`:

```
Drogoz\RocketShoot
Drogoz\RocketExplosion
Drogoz\RocketImpact
Drogoz\FireSpitShoot
Drogoz\FireSpitExplosion
Drogoz\FireSpitImpact
Drogoz\BoosterLoop
Drogoz\Walk
```

Add a `Drogoz\DragonPunch` group next to them.

A new sound is four things, in the Wwise project: an Actor-Mixer SFX object, the imported WAV, an Event named `Play_<clip name>` inside the right folder, and the bank regeneration.

---

## 5. Extracting the WAVs from the game

This part is only about getting the audio out of Paladins. It does not create the bank.

### Banks

| Bank | Path | Wwise bank id |
| --- | --- | --- |
| Champion | `ExtractedPaladins/audio_pc/00000000.bnk` | 4223595851 |
| Weapon | `ExtractedPaladins/audio_wep/00000000.bnk` | 1158939070 |

Both already exist. Do not re-extract them.

### Tools

| Tool | Path |
| --- | --- |
| wwiser | `tools/wwiser/` |
| vgmstream | `tools/vgmstream/vgmstream-cli.exe` |
| ffmpeg | on PATH |
| Extraction script | `tools/extract_paladins_additional_audio.py` |

### The pattern

Each sound is one entry in the script:

1. a `.txtp` recipe pointing at the WEM ids inside the bank
2. an **event id** (the Wwise short id)
3. an **output name** that becomes the `.ogg`

```python
recipe=pc / "drogoz_sp_thruster_launch_1p_play.txtp",
event_id=2680482783,
```

Recipes live in `tools/paladins_additional_txtp_pc/`. Output goes to `tools/rendered_wav_additional/`, then `Assets/Audio/` and the Unity bundle copy.

---

## 6. Adding the Dragon Punch sounds

### Step 1 — the event ids are already known

No dump is needed. The IDs are in section 2, and they were confirmed to exist in the bank.

If one is ever missing, compute the FNV-1 32-bit hash of the exact event name.

### Step 2 — the txtp recipes already exist

Generated and verified:

```
tools/paladins_dragonpunch_txtp_pc/
  drogoz_sp_dragonpunch_launch_play.txtp
  drogoz_sp_dragonpunch_launch_1p_play.txtp
  drogoz_sp_dragonpunch_lp_play.txtp
  drogoz_sp_dragonpunch_shutdown_play.txtp
  drogoz_sp_dragonpunch_impact_play.txtp
  drogoz_sp_dragonpunch_impact_1p_play.txtp
  drogoz_sp_dragonpunch_shutdown_1p_play.txtp
```

Seven files, not eight. `lp_stop` has no audio, so it has no recipe.

The recipes reference the bank copy at `tools/paladins_dragonpunch_wem_pc/00000000.bnk`, which is already in place.

They were produced with:

```
python wwiser.py -g -gf <ids...> -go ../paladins_dragonpunch_txtp_pc ^
  -gw ../paladins_dragonpunch_wem_pc ../../ExtractedPaladins/audio_pc/00000000.bnk
```

Verified: `vgmstream-cli` renders `drogoz_sp_dragonpunch_impact_play.txtp` as 6.6 s of layered audio.

### Step 3 — the script entries are already added

Seven entries sit at the end of `build_plan()` in `extract_paladins_additional_audio.py`, using the recipe folder `dp = TOOLS / "paladins_dragonpunch_txtp_pc"`.

Verified by importing the module and calling `build_plan()`: 64 entries total, the last 7 are the punch.

| Output stem | Event ID |
| --- | --- |
| `drogoz_dragonpunch_launch_3p` | 281945785 |
| `drogoz_dragonpunch_launch_1p` | 739477653 |
| `drogoz_dragonpunch_loop` | 1211470466 |
| `drogoz_dragonpunch_impact_3p` | 2528685296 |
| `drogoz_dragonpunch_impact_1p` | 3139391902 |
| `drogoz_dragonpunch_shutdown_3p` | 1287547120 |
| `drogoz_dragonpunch_shutdown_1p` | 4181812638 |

Names carry `_3p` or `_1p` on purpose. Without the suffix, `Find("drogoz_dragonpunch_impact")` would match both clips and the C# side could not tell them apart.

### Step 4 — run it

```
python tools/extract_paladins_additional_audio.py
```

It writes the `.ogg` files to `Assets/Audio`, copies them into the Unity bundle folder, and updates `paladins_additional_audio_metadata.json` with checksums.

**This step is blocked on ffmpeg.** The script requires `ffmpeg` and `ffprobe` on PATH and raises if they are missing. Neither was found on this machine. Install ffmpeg, or add it to PATH, then run the command.

The script re-renders all 64 entries. That is expected and takes a few minutes.

### Step 5 — build the Wwise project the same way the old audio was built

The old sounds were **not** added by hand. They were generated by a WAAPI script:

```
tools/build_wwise_audio.py
```

It connects to a running Wwise, then creates the whole project from the OGG files:

| What | Detail |
| --- | --- |
| Source | every `*.ogg` in `Assets/Audio` that matches a prefix group |
| Conversion | OGG to PCM WAV in `DrogozSurvivorWWISE/Originals/` using ffmpeg |
| Actors | `\Actor-Mixer Hierarchy\Default Work Unit\Drogoz\<Group>` |
| Sounds | one Sound SFX per clip, imported with `useExisting` |
| Events | one `Play_<clip stem>` per clip, under `\Events\...\Drogoz\<Group>` |
| Attenuation | assigned from the `ATTENUATIONS` table |
| Bank | the event group is added to `DrogozSoundbank` with events, structures and media |
| Output | saves the project and rewrites `drogoz_sound_manifest.json` |

The punch is already registered in its `GROUPS` table:

```python
("DragonPunchLaunch",   "drogoz_dragonpunch_launch",   None, 0.45, 60, "DrogozUltimateAttenuation", False),
("DragonPunchLoop",     "drogoz_dragonpunch_loop",     None, 0.50, 60, "DrogozUltimateAttenuation", True),
("DragonPunchImpact",   "drogoz_dragonpunch_impact",   None, 0.65, 80, "DrogozUltimateAttenuation", False),
("DragonPunchShutdown", "drogoz_dragonpunch_shutdown", None, 0.30, 40, "DrogozAbilityAttenuation", False),
```

Plus a new attenuation, `DrogozUltimateAttenuation`, at radius 80. The old maximum was 55.

The loop group is marked `True`, so its event is created as looping, which matches the C# start and stop pair.

Prefixes match both `_3p` and `_1p`, so both variants land in their group automatically.

So step 5 is:

1. Install the `waapi` Python package.
2. Open `DrogozSurvivorWWISE/DrogozSurvivorWWISE.wproj` in Wwise 2026.1 and start the WAAPI server on `ws://127.0.0.1:8091/waapi`.
3. Run `python tools/build_wwise_audio.py`.

It re-imports all groups, which is harmless because every call uses `onNameConflict: merge` and `importOperation: useExisting`.

### Step 6 — generate and ship the bank

1. In Wwise, generate the Windows SoundBank named `DrogozSoundbank`.
2. Check `GeneratedSoundBanks/Windows/DrogozSoundbank.txt` contains the new `Play_` events.
3. Copy `GeneratedSoundBanks/Windows/DrogozSoundbank.bnk` to:
   - `Assets/Audio/DrogozSoundbank.bnk`
   - the plugin output folder, as `DrogozSoundbank.bnk` or `SoundBanks/DrogozSoundbank.bnk`

The bank must stay at **version 150**. If the Wwise project is upgraded, the mod rejects the bank and silently falls back to Unity audio.

### Step 7 — check before moving on

1. Open one `.ogg` and confirm it is longer than 0.2 s.
2. Confirm the loop file actually loops cleanly.
3. Confirm `drogoz_dragonpunch_impact` sounds like an impact and not a voice line.
4. Launch the game and check the log line `Drogoz audio mode: Wwise`. If it says `Unity fallback`, the bank did not load.
5. Confirm `Play_drogoz_dragonpunch_impact` appears in the Wwise log when it fires.

If a file is silent, the WEM id in the `.txtp` is wrong. Recheck the wwiser dump.

If a sound works but only after removing the bank, the event name and the OGG name disagree. That is the naming contract from section 3.

---

## 7. Wiring into `DrogozSounds`

Already written. Four clip/event pairs, three one-shot calls, and a loop pair.

| Field pair | Clips |
| --- | --- |
| `DragonPunchLaunch` / `DragonPunchLaunchEvents` | `drogoz_dragonpunch_launch_3p`, `_1p` |
| `DragonPunchLoop` / `DragonPunchLoopEvents` | `drogoz_dragonpunch_loop` |
| `DragonPunchImpact` / `DragonPunchImpactEvents` | `drogoz_dragonpunch_impact_3p`, `_1p` |
| `DragonPunchShutdown` / `DragonPunchShutdownEvents` | `drogoz_dragonpunch_shutdown_3p`, `_1p` |

Loading uses the existing `Find` prefix match, so `drogoz_dragonpunch_launch` picks up both the 3p and 1p clip. `EventNames` then produces `Play_` names automatically, which is the contract from section 3.

Public API:

```csharp
DrogozSounds.PlayDragonPunchLaunch(position);      // one shot
GameObject loop = DrogozSounds.StartDragonPunchLoop(gameObject);   // loop
DrogozSounds.PlayDragonPunchImpact(position);      // one shot
DrogozSounds.StopDragonPunchLoop(loop);            // stop
DrogozSounds.PlayDragonPunchShutdown(position);    // one shot
```

The loop helper creates a child object so it travels with the player at 70 units per second. In Wwise mode it stops with `StopAll` on that child; in fallback mode it destroys the child.

`DrogozBoosterAudio` was not reused. It is wired to the booster's jump input and fuel, so it cannot drive a punch loop.

Startup logs one line so a missing asset is obvious:

```
Drogoz Dragon Punch audio: launch=2, loop=1, impact=2, shutdown=2.
```

If any of those is 0, the OGG is missing from the bundle.

---

## 8. Audio per phase

| Phase | Sound | Notes |
| --- | --- | --- |
| Channel start | `drogoz_dragonpunch_launch` | one shot at `OnEnter` |
| Flight start | `drogoz_dragonpunch_loop` | start looping, attach to the player |
| Flight end | loop stop | always stop it, including on death |
| Impact | `drogoz_dragonpunch_impact` | one shot, 8 unit falloff |
| Cancel or timeout | `drogoz_dragonpunch_shutdown` | one shot |
| Ultimate voice | `drogoz_sp_abilityultimate_play` | optional, once per cast |

Rules:

- Stop the loop in `OnExit`, not in the impact handler, so every exit path is covered.
- Do not play `impact` on a cancel.
- Attach the loop to the moving character, not to a fixed position, or it will trail behind at 70 units per second.

---

## 9. Particles: what already exists

| Prefab | Built by | Reuse for |
| --- | --- | --- |
| `fxDrogozThrust.prefab` | `Assets/Editor/BuildDrogozThrust.cs` | channel flare and flight trail |
| `fxDrogozFireSpitExplosion.prefab` | earlier session | impact burst |
| `fxDrogozFireSpitImpact.prefab` | earlier session | small hit spark |

The thruster prefab is a flame plus a smoke child, driven by `drogoz_thruster_flame.png` (a 2x2 atlas of 4 flames) and `drogoz_smoke.png`.

Rebuild it any time with **Tools > Drogoz > Build Thrust FX**.

---

## 10. Particles per phase

### Channel, the 2 s freeze

| Setting | Value |
| --- | --- |
| Prefab | `fxDrogozThrust` |
| Count | 1, at the back |
| Rate | ramp 20 to 120 over 2 s |
| Scale | 1.0 to 2.2 over 2 s |
| Color | shift toward hot white as it charges |

The ramp is the read: the player must see the charge. Do not use a constant rate.

### Flight

| Setting | Value |
| --- | --- |
| Prefab | `fxDrogozThrust`, on all 6 `wingfx` bones |
| Rate | 90 per bone |
| Lifetime | 0.15 s, so the trail is short and fast |
| Simulation space | World |

World space is what makes the trail hang behind the player at speed.

### Impact

| Setting | Value |
| --- | --- |
| Prefab | `fxDrogozFireSpitExplosion`, scaled 1.5 |
| Extra | 1 white flash sprite, 0.1 s |
| Extra | short screen shake, 0.15 s, 0.25 amplitude |

### Cone blast, Reign of Terror variant

The cone is the talent's signature, so it needs its own read.

| Setting | Value |
| --- | --- |
| Shape | 70 degree cone, 9 units |
| Visual | a stretched, flattened shockwave plane, or 3 stacked thrust puffs |
| Colour | orange to red |
| Duration | 0.35 s, expand and fade |

Simplest version that looks right: spawn 5 thrust puffs along the cone axis at increasing distance and decreasing scale. That costs one prefab and no new art.

### Cancel

Thruster off, no burst. Optionally one small smoke puff.

---

## 11. The impact VFX the game uses

`fx_dragonslam_impact` is a particle system in `DROGOZ_ASSETS_SF`. It **cannot be exported**: UE Viewer writes no files for particle systems. This was tested on `fx_thruster_a` and confirmed empty.

So the impact VFX must be rebuilt with Unity particles, exactly like the thruster was. The name is recorded here only so nobody wastes time trying to export it.

Similarly `fx_thruster_ultidle_a` and `fx_thruster_ultbuild_a` exist and cannot be exported. They are the game's channel and flight VFX, and they are why the thrusters charge visibly during the ultimate.

---

## 12. Camera and screen effects

Optional, but they carry most of the punch feel.

| Moment | Effect |
| --- | --- |
| Channel | slight camera pull-in, 0.15 FOV |
| Launch | FOV punch out 8 degrees over 0.2 s, back over 0.5 s |
| Flight | motion blur off, high FOV for speed |
| Impact | screen shake 0.15 s, 0.25 amplitude |
| Cone | brief radial orange flash overlay |

Do these only after the audio and particles work. They are the last 10 percent of feel and the first thing that looks broken.

---

## 13. Implementation checklist

1. Dump the bank with wwiser, collect the 8 game event ids.
2. Create 8 `.txtp` recipes.
3. Add 8 entries to `extract_paladins_additional_audio.py`.
4. Run the script, verify 8 new `.ogg` files.
5. **Add the 8 sounds to the Wwise project as `Play_<name>` events.**
6. **Regenerate `DrogozSoundbank.bnk` and copy it to the plugin and `Assets/Audio`.**
7. Confirm the log says `Drogoz audio mode: Wwise`.
8. Add 4 clip/event pairs and 4 play methods to `DrogozSounds`.
9. Wire launch, loop, impact, shutdown into `DragonPunch`.
10. Verify the loop stops on hit, cancel, timeout and death.
11. Build the channel flare ramp.
12. Reuse the fire spit explosion as the impact.
13. Build the cone VFX for the Reign variant.
14. Add camera effects last.

Steps 5 and 6 are the ones my first draft missed. Skip them and the mod quietly falls back to Unity audio.

---

## 14. See also

| Topic | File |
| --- | --- |
| Skill design and behaviour | `DRAGON_PUNCH_PLAN.md` |
| Thruster FX builder | `VFX_AND_PROJECTILES.md` |
| Rocket and Fire Spit assets | `VFX_AND_PROJECTILES.md` |
