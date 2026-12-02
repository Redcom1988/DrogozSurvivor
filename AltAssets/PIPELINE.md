# Paladins to Risk of Rain 2 — full asset pipeline

How to go from a Paladins install to a working RoR2 mod asset: models, animations, textures, weapons, audio, and effects.

Written so the whole chain can be repeated for another champion, skin, or ability.

Every command below is one that was actually run and verified on this project.

---

## 1. Environment

### Tools

| Tool | Path | Notes |
| --- | --- | --- |
| UE Viewer | `C:\Personal\software\UEViewer\umodel_64.exe` | extracts everything from the game |
| Blender | `C:\Program Files\Blender Foundation\Blender 5.3\blender.exe` | 5.3 |
| Blender Python | `C:\Program Files\Blender Foundation\Blender 5.3\5.3\python\bin\python.exe` | 3.13, use this when `python` is missing |
| vgmstream | `tools/vgmstream/vgmstream-cli.exe` | renders Wwise audio |
| wwiser | `tools/wwiser/wwiser.py` | parses `.bnk`, generates `.txtp` |
| ffmpeg | must be on PATH | OGG encoding, WAV conversion |
| Wwise | `C:/Audiokinetic/Wwise2023.1.8.8601/Authoring/x64/Release/bin/WwiseConsole.exe` | 2023.1.8.8601. Project and bank generation. WAAPI port 8091. |
| AssetRipper | `C:\Personal\software\AssetRipper_win_x64\AssetRipper.GUI.Free.exe` | extracts RoR2 assets, shaders, and YAML for reference |

UE Viewer is not on `PATH`. Either `cd "C:/Personal/software/UEViewer"` first, or call `"C:/Personal/software/UEViewer/umodel_64.exe"`.

### Blender add-on

```
bl_ext.user_default.io_scene_psk_psa
```

Operators it provides, and their **real** names:

```
bpy.ops.psk.import_file(filepath=...)
bpy.ops.psa.import_file(filepath=...)
bpy.ops.psa.import_all(filepath=...)
```

There is no `bpy.ops.import_scene.psk`. That name does not exist.

### Two environment traps

1. **Python is on PATH in this environment.** `python` resolves to `C:\Users\adika\AppData\Local\Python\bin\python.exe` (3.14.2). Use it for wwiser, WAAPI helpers, and quick checks. If a machine lacks `python`, use the Blender Python path above.
2. **The shell is Git Bash on Windows.** Never use `> nul`. Use `>/dev/null 2>&1`.

### Game install

```
C:\Games\Tempest\8.1 (2)\ChaosGame\CookedPCConsole
```

Packages are `*_ASSETS_SF.upk`, plus `TFC` texture caches and `PCK` Wwise banks.

---

## 2. Find the asset

### By package name

```
ls | grep -i drogoz
```

Champion packages follow the pattern `<CHAMPION>_ASSETS_SF.upk`, `_LOBBY_`, `_TRANS_`, `_UI_`.

### By object name inside a package

```
umodel_64.exe -path="C:\Games\Tempest\8.1 (2)" -game=smite -list DROGOZ_ASSETS_SF
```

Pipe it through `grep` for class names:

```
grep -iE " skeletalmesh | staticmesh | texture2d | particlesystem | akevent "
```

### When the file name tells you nothing

Weapon meshes for **every** skin were not in any `DROGOZ_*` package. They were in:

```
DEVICE13325_LOBBY_ASSETS_SF.upk
```

A file-name search would never find that. Byte-search the packages instead:

```bash
grep -rlai "wep_drogoz" --include="*.upk" .
grep -rlai "skl_wep_drogoz" --include="*.upk" .
```

This searches object-name strings inside the packages. It is the single most useful discovery trick in this whole document.

**Do this before concluding an asset does not exist.**

---

## 3. Extract models and animations

`-game=smite` is **mandatory**. Paladins has no tag, and without Smite the decompression fails with `unknown compression flags 202`.

**One object per call.** Passing several object names returns exit code 2 and writes nothing.

### Skeletal mesh (PSK)

```
cd "C:\Personal\software\UEViewer"

./umodel_64.exe -path="C:\Games\Tempest\8.1 (2)" -game=smite -export \
  -out="<out dir>" DROGOZ_ASSETS_SF skl_pc_drogoz_skin00a_3p
```

Output: `<out>\DROGOZ_ASSETS_SF\SkeletalMesh3\<name>.psk` and `.props.txt`.

### Animations (PSA)

```
./umodel_64.exe -path="..." -game=smite -export -out="<out dir>" DROGOZ_ASSETS_SF as_pc_drogoz_skin00a_3p
```

Output: a single `.psa` holding every sequence.

### Static mesh

Exports as `.pskx` plus a `.gltf` when available:

```
./umodel_64.exe -path="..." -game=smite -export -out="<out dir>" DROGOZ_ASSETS_SF wep_drogoz_launcher_projectile
```

### Textures (PNG)

```
./umodel_64.exe -path="..." -game=smite -png -export -out="<out dir>" DROGOZ_ASSETS_SF t_pc_drogoz_id1_skin00a_dif
```

`-dds` instead of `-png` gives the raw compressed format. Both produce the same resolution here.

### Materials

Materials come out with the mesh export as `.mat` and `.props.txt`. A `.mat` looks like:

```
Diffuse=t_pc_drogoz_id1_skin00a_dif
Normal=t_pc_drogoz_id1_skin00a_nrm
Specular=t_pc_drogoz_id1_skin00a_spc
Opacity=...
Other[0]=...
```

The `.props.txt` adds the important runtime facts: `BlendMode`, `TwoSided`, referenced textures, and scalar/vector parameters. **Always read it before assuming a material is opaque.**

---

## 4. The texture resolution limit

Most game textures extract at **64x64**, with the log line:

```
Decompressing <name>: TFC file "automated" is missing
```

That is not a bug you can fix. Full-size textures live in a texture cache file named `automated.tfc`, which is absent from this install. Searching the whole game folder finds nothing.

Consequences:

- Body and head textures are 64x64 unless a high-res copy exists elsewhere.
- In this project, the 2048 body textures came from a **Source-engine rip** already in the repo, not from Paladins.
- Particle textures are fine at 64x64, because particles are soft by nature.

Do not spend time trying to fix this. Either accept it or source higher-resolution files elsewhere.

---

## 5. Blender: import PSK and PSA

```python
import bpy, addon_utils

addon_utils.enable("bl_ext.user_default.io_scene_psk_psa", default_set=True, persistent=True)

bpy.ops.psk.import_file(filepath=r"C:\...\skl_pc_drogoz_skin00a_3p.psk")

# PSA needs an ARMATURE active, and at least one sequence ticked or "All"
bpy.ops.psa.import_file(filepath=r"C:\...\as_pc_drogoz_skin00a_3p.psa")
```

PSA rules:

1. The armature must be the **active object**.
2. At least one sequence must be selected, or press `All`.
3. Importing twice duplicates every action with a `.001` suffix. Delete the duplicates.

### Always do this headless

Any long Blender job should be run with `--background`, not through MCP. MCP times out at 30 s and the session looks broken while the export is still running.

```
"C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" --background \
  "<file.blend>" --python "<script.py>"
```

---

## 6. NLA setup for FBX export

Blender 5 **does not export loose actions**. Every action must be stashed in its own NLA track, then exported with NLA baking.

```python
arm = bpy.data.objects["<armature>"]

# one track per action, muted so they do not all stack
for action in bpy.data.actions:
    track = arm.animation_data.nla_tracks.new()
    track.name = action.name
    strip = track.strips.new(action.name, int(action.frame_start), action)
    strip.name = action.name
    track.mute = True

arm.animation_data.action = None
```

### Export

```python
bpy.ops.export_scene.fbx(
    filepath=OUT,
    use_selection=True,
    add_leaf_bones=False,
    bake_anim=True,
    bake_anim_use_nla_strips=True,
    bake_anim_use_all_actions=False,
)
```

Rules:

- `bake_anim_use_all_actions=False` is mandatory. `True` exports only the active action.
- The clip name becomes `<armature>` + `|` + `<action>` in Unity.
- Before exporting: clear the active action, unmute every track, clear solo.
- `add_leaf_bones=False` keeps the bone count clean.

### Frame rate

Set the scene to the rate the game baked at. Paladins is **30 fps**. At 24, everything plays 25 percent slow.

---

## 7. Materials

Build them in Blender so the FBX carries sensible slots, then finish in Unity.

```python
mat.use_nodes = True
nt = mat.node_tree
nt.nodes.clear()
out = nt.nodes.new("ShaderNodeOutputMaterial")
bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
tex = nt.nodes.new("ShaderNodeTexImage")
ntex = nt.nodes.new("ShaderNodeTexImage")
nmap = nt.nodes.new("ShaderNodeNormalMap")
uv = nt.nodes.new("ShaderNodeUVMap")

uv.uv_map = mesh.data.uv_layers[0].name
tex.image.colorspace_settings.name = 'sRGB'
ntex.image.colorspace_settings.name = 'Non-Color'
```

Rules:

- Diffuse and spec: sRGB. Normal and mask: `Non-Color`.
- Blender 5.3 reports opaque materials as `HASHED`. That is the new EEVEE naming. Ignore it, and it does not travel to Unity anyway.
- Pack textures before saving the blend so the file is portable:

```python
bpy.ops.file.pack_all()
```

### Emissive skins

Skins like Terrormorph get their glow from **mask textures plus a ramp**, not from particles:

```
t_pc_drogoz_id1_skinXXa_msk01
t_pc_drogoz_id1_skinXXa_msk02
t_ramp
```

The master material lists them as `Other[0..2]`. Wire the mask into an emission input if you want the glow. Otherwise the painted colour stays flat.

---

## 8. Multi-armature assets: baking a weapon onto the body rig

A weapon shipped with its own armature will break Unity: one Avatar, one skeleton. Bake it onto the body rig.

### The math

Blender deforms a skinned vertex like this:

```
v_out = M_pose * M_rest^-1 * v_rest
```

So to keep a vertex at its current visible position:

```
v_rest = M_rest * M_pose^-1 * (armature_world^-1 * v_world)
```

- `M_rest` = `body.data.bones["r_wep_root_bn"].matrix_local`
- `M_pose` = `body.pose.bones["r_wep_root_bn"].matrix`

Leaving out `M_rest * M_pose^-1` applies the pose twice, and the weapon jumps by the rest-to-pose distance. In this project that was 73 units.

### Steps

1. Remove the Armature modifier from the weapon mesh.
2. Clear parent, keep transform.
3. Apply location, rotation, scale. Vertices are now world space.
4. `mesh.transform(M_maw_armature_world.inverted())`
5. `mesh.transform(M_char_rest @ M_maw_rest.inverted())` to map into the body's bone space.
6. `object.matrix_world = body.matrix_world`
7. Clear vertex groups, add one named after the bone, weight 1.0 on all vertices.
8. Add an Armature modifier pointing at the body armature.
9. Parent to the body armature, keep transform.
10. Delete the weapon armature.

### Check

Record the world bounding box **before** and compare afterwards. In this project:

```
launcher min (-61.2, 18.5, 10.2) max (-19.3, 81.1, 79.1)
glass    min (-38.2, 24.8, 47.1) max (-25.4, 42.2, 65.7)
```

If the numbers moved, the pose correction is wrong.

---

## 9. Splitting a mesh for RoR2 skins

RoR2 `SkinDef` replaces **one renderer with one mesh**. A body with two materials must be split by material first.

```python
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.separate(type="MATERIAL")
bpy.ops.object.mode_set(mode="OBJECT")

MATERIAL_OBJECTS = {
    "mic_pc_drogoz_id1_skin00a": "DrogozBody",
    "mic_pc_drogoz_id2_skin00a": "DrogozHead",
}
```

Then remove the unused slots so Unity does not create empty materials:

```python
bpy.ops.object.material_slot_remove_unused()
```

Hidden objects cannot be selected, so unhide before operating on them.

---

## 10. Audio: from game bank to mod

Paladins audio goes through five stages.

```
game .upk (.pck banks)
  -> event names        (umodel -list, class akevent)
  -> event ids          (FNV-1 32-bit hash)
  -> .txtp recipes      (wwiser -g -gf <ids>)
  -> .wav               (vgmstream-cli)
  -> .ogg               (ffmpeg)
  -> Wwise bank         (build_wwise_audio.py over WAAPI, then WwiseConsole generate-soundbank)
```

### 10.1 Event names

```
umodel_64.exe -path="..." -game=smite -list DROGOZ_ASSETS_SF | grep " akevent "
```

Example names:

```
drogoz_sp_dragonpunch_launch_play
drogoz_sp_dragonpunch_impact_play
```

### 10.2 Event ids are an FNV-1 hash

Wwise event ids are the 32-bit **FNV-1** hash of the exact event name. Verified against six known events in this project, all six matched.

```python
def fnv1(s):
    h = 2166136261
    for ch in s:
        h = (h * 16777619) & 0xFFFFFFFF
        h ^= ord(ch)
    return h
```

So a missing id is **computable**. You do not need a dump.

Confirm it exists in the bank anyway:

```
python wwiser.py -d txt -dn dump.txt "<bank>.bnk"
grep "ulID = <id>$" dump.txt
```

### 10.3 Generate `.txtp` recipes

```
python wwiser.py -g -gf <id1> <id2> ... \
  -go "../paladins_dragonpunch_txtp_pc" \
  -gw "../paladins_dragonpunch_wem_pc" \
  "../../ExtractedPaladins/audio_pc/00000000.bnk"
```

Then copy the source bank into the `-gw` folder so the recipes resolve:

```
cp ExtractedPaladins/audio_pc/00000000.bnk tools/paladins_dragonpunch_wem_pc/
```

Stop events (names ending `_stop`) have no audio and produce no recipe. That is normal.

### 10.4 Render to WAV

```
tools/vgmstream/vgmstream-cli.exe -w -i -o out.wav recipe.txtp
```

Check the header output. `layered (2 layers)` and a real duration means it worked.

### 10.5 Encode to OGG

```
ffmpeg -y -nostdin -i in.wav -ar 44100 -ac 2 -c:a libvorbis -q:a 5 out.ogg
```

This is the fallback path. It is also what the Wwise build reads.

### 10.6 Build the Wwise project, then the bank

Start a WwiseConsole WAAPI server for `DrogozSurvivorWWISE.wproj` on port `8091`, then run:

```bash
python tools/build_wwise_audio.py
```

It connects over WAAPI to `ws://127.0.0.1:8091/waapi` and fills the project:

| Stage | Result |
| --- | --- |
| OGG to WAV | `DrogozSurvivorWWISE/Originals/*.wav` via ffmpeg |
| Actor-Mixer | `\Actor-Mixer Hierarchy\Default Work Unit\Drogoz\<Group>` |
| Sounds | one Sound SFX per clip, `importOperation: useExisting` |
| Events | one `Play_<clip stem>` per clip |
| Attenuation | from the `ATTENUATIONS` table |
| Bank definition | event group added to `DrogozSoundbank` with events, structures, media |
| Finish | saves the project, rewrites `drogoz_sound_manifest.json` |

The script updates the project. It does **not** replace the bank generation step. Generate the bank:

```bash
"C:/Audiokinetic/Wwise2023.1.8.8601/Authoring/x64/Release/bin/WwiseConsole.exe" \
  generate-soundbank "DrogozSurvivorWWISE/DrogozSurvivorWWISE.wproj" \
  --bank DrogozSoundbank --platform Windows --language SFX \
  --clear-audio-file-cache --save
```

Copy `DrogozSurvivorWWISE\GeneratedSoundBanks\Windows\DrogozSoundbank.bnk` to `Assets/Audio/DrogozSoundbank.bnk` and to the plugin `SoundBanks/` folder. Check that the header is `BKHD` and the version is `150`.

Add a new sound by adding one entry to `GROUPS`:

```python
("GroupName", "clip_prefix", None, volume_linear, max_distance, "AttenuationName", False),
```

### 10.7 The naming contract

This is the rule that decides whether audio works:

```csharp
events[i] = "Play_" + clips[i].name;
```

The C# derives the Wwise event name from the OGG file name. So:

| OGG | Event |
| --- | --- |
| `drogoz_rocket_shoot_3p_01` | `Play_drogoz_rocket_shoot_3p_01` |

If the two disagree, the sound works **only** when the bank is missing and is silent when the bank loads. That is the confusing failure the naming contract prevents.

### 10.8 Bank requirements

The shipped bank must satisfy all three:

1. File named `DrogozSoundbank.bnk`
2. Located next to the plugin, or in `SoundBanks/`
3. Header `BKHD`, **version 150**

If any check fails the mod logs a warning and falls back to Unity `AudioClip` playback.

---

## 11. VFX: rebuild, never extract

UE3 particle systems **cannot be exported**. Tested:

```
umodel_64.exe -path="..." -game=smite -export -out="..." DROGOZ_ASSETS_SF fx_thruster_a
```

Writes **zero files**. The object is an emitter graph with no export format.

So the method is:

1. Extract the textures the particle references.
2. Read the material parameters from `.mat` and `.props.txt`.
3. Build a Unity particle system with an editor script.

| Prefab | Builder | Source texture |
| --- | --- | --- |
| `fxDrogozThrust` | `Assets/Editor/BuildDrogozThrust.cs` | `drogoz_thruster_flame.png` (2x2 atlas) |
| `fxDrogozFireSpitExplosion` | `DrogozAssetBuilder.cs` | `drogoz_firespit_blob.png` |
| `fxDrogozFireSpitImpact` | same | flash plus smoke |

Build prefabs with a script, not by hand. A prefab is YAML full of file ids; one wrong GUID gives a pink or empty object. An editor script using the real API cannot produce a malformed file.

### Emitter bones

Drogoz emits thrust from six bones:

```
l_wingfx_01_bn  l_wingfx_02_bn  l_wingfx_03_bn
r_wingfx_01_bn  r_wingfx_02_bn  r_wingfx_03_bn
```

`DrogozThrusterVFX` resolves them through `ChildLocator` and spawns one prefab per bone.

---

## 12. Unity side

### Import

| Setting | Value |
| --- | --- |
| Rig | `Generic` |
| Avatar | `Create From This Model` |
| Root Motion | off |
| Animation | excluded for skins, included for the body |

Unity names clips `<Armature>|Clip`. Strip the prefix with an `AssetPostprocessor` if you want clean names.

### Skins

`SkinDef` with `skinDefParams.meshReplacements`, one entry per renderer:

```csharp
new SkinDefParams.MeshReplacement
{
    renderer = bodyRenderer,
    mesh = skinBodyMesh,
    materials = new[] { skinBodyMaterial }
}
```

A skin that changes the weapon needs entries for the weapon renderers too, and must disable the base glass if the new weapon has none.

### Shared skeleton rule

A mesh swap is only safe if the bone **order** matches. It does when the new mesh was reparented to the same armature object before export. If a skin mesh comes from a separate import, verify by assigning it and playing an idle.

---

## 13. Troubleshooting

| Symptom | Cause | Fix |
| --- | --- | --- |
| `unknown compression flags 202` | missing `-game=smite` | add the flag |
| umodel writes nothing, exit 2 | several object names in one call | one object per call |
| Weapon floats away from the hand | pose applied twice in the bake | apply `M_rest @ M_pose^-1` |
| Animation missing in Unity | actions not stashed in NLA | one NLA track per action, bake NLA strips |
| Only one clip exports | `bake_anim_use_all_actions=True` | set it to `False` |
| Everything plays slow | scene at 24 fps | set 30 fps |
| Texture is 64x64 | TFC cache missing | cannot be fixed in this install |
| Sound silent with bank, works without | OGG name and event name disagree | `Play_<clip name>` |
| `Drogoz audio mode: Unity fallback` | bank missing or not version 150 | regenerate and ship the bank |
| Prefab pink or empty | hand-written YAML | build it with an editor script |
| Asset "does not exist" | it is in an oddly named package | byte-search the `.upk` files |

---

## 14. Repeating this for another champion

1. Byte-search for the weapon or mesh name if the obvious package has nothing.
2. `umodel -list <CHAMPION>_ASSETS_SF` and record every skeletal mesh, static mesh, texture, and `akevent`.
3. Extract the body PSK and the PSA into a temp folder.
4. Blender: import PSK, import PSA, stash every action in NLA, 30 fps.
5. Build materials from the extracted textures. Read the `.props.txt` first.
6. Bake any weapon onto the body rig using the math in section 8, and check the bounding box.
7. Export FBX with the flags in section 6.
8. Split the body by material for the skin pipeline.
9. Audio: collect `akevent` names, compute FNV-1 ids, generate `.txtp`, render, encode, add a `GROUPS` entry. Run `build_wwise_audio.py`, then `WwiseConsole generate-soundbank` (section 10.6).
10. VFX: extract textures, rebuild prefabs with editor scripts, attach to emitter bones.
11. Unity: Generic rig, materials, SkinDef, Animator. Build the DLL and the asset bundle with the commands in section 17.

---

## 15. Existing artefacts to copy from

| Thing | Path |
| --- | --- |
| Main body blend | `AltAssets/drogoz_psk_psa.blend` |
| Main FBX | `AltAssets/drogoz_unity.fbx` |
| Main FBX (Unity-ready) | `AltAssets/drogoz_unity_ror2.fbx` |
| Skin blend | `AltAssets/drogoz_terrormorph.blend` |
| Skin FBX | `AltAssets/drogoz_terrormorph.fbx` |
| Skin FBX (Unity-ready) | `AltAssets/drogoz_terrormorph_ror2.fbx` |
| Split plus export script | `tools/prepare_terrormorph_ror2.py` |
| Base split script | `tools/prepare_altassets_for_ror2.py` |
| Headless import plus export | `tools/import_psk_psa_export_fbx.py` |
| Audio extraction | `tools/extract_paladins_additional_audio.py` |
| Wwise build | `tools/build_wwise_audio.py` + `WwiseConsole generate-soundbank` |
| Thruster FX builder | `DrogozSurvivorUnityProject/Assets/Editor/BuildDrogozThrust.cs` |
| Material and prefab builder | `DrogozSurvivorUnityProject/Assets/Editor/DrogozAssetBuilder.cs` |
| Sound module | `Modules/DrogozSounds.cs` |
| Weapon bake reference | `Modules/DrogozProjectileAim.cs`, `tools/import_drogoz_weapon_animated.py`, `PROJECTILE_MUZZLE_AIM.md` |
| Separate weapon rig | `Components/DrogozSeparateWeaponRig.cs` |
| RoR2 reference dumps | `C:\Personal\projects\ROR2Resources\prefabs1.5.0` |
| RoR2 asset path dump | `C:\Personal\projects\ROR2Resources\assetPathsDump.html` |
| RoR2 prefab dump script | `C:\Personal\projects\ROR2Resources\RoR2AssetDump.cs` |
| AssetRipper | `C:\Personal\software\AssetRipper_win_x64` |

---

## 16. See also

| Topic | File |
| --- | --- |
| Model and animation handoff | `UNITY_ANIMATION_SETUP.md` |
| Clip names | `ANIMATION_BINDINGS.md` |
| Transition and state timings | `TRANSITIONS_AND_STATE_FLOW.md` |
| Projectiles and muzzle aim | `PROJECTILE_MUZZLE_AIM.md` |
| VFX and projectiles | `VFX_AND_PROJECTILES.md` |
| Dragon Punch design | `DRAGON_PUNCH_PLAN.md` |
| Dragon Punch audio and VFX | `DRAGON_PUNCH_AUDIO_VFX.md` |
| Terrormorph skin | `TERRORMORPH_SKIN.md` |
| RoR2 asset extraction | https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Assets/Extraction/ |
| RoR2 text style reference | https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Developer-Reference/Style-Reference-Sheet/ |

---

## 17. Agent runbook: port another champion

Use this as the top-level checklist. The sections above explain each step. Replace every `Drogoz` name with the new champion name.

1. **Copy the project.** Rename the survivor, body, DLL, asset bundle, Wwise project, card tokens, and mod manifest. Do not reuse Drogoz asset names.
2. **Find the assets.** Byte-search the `.upk` files if the obvious package is empty:
   ```bash
   grep -rlai "wep_<champion>" --include="*.upk" .
   grep -rlai "skl_wep_<champion>" --include="*.upk" .
   ```
   Then run `umodel -list` and record every skeletal mesh, static mesh, texture, and `akevent`.
3. **Extract** the body PSK and the PSA with `umodel -game=smite`. One object per call.
4. **Blender headless:** import PSK, import PSA, stash every action in its own NLA track, set 30 fps. Run with `--background`, never through MCP.
5. **Materials:** build from the extracted textures. Read `.props.txt` before assuming a material is opaque.
6. **Weapon:** bake it onto the body rig with the math in section 8. Compare the world bounding box before and after.
7. **Export** the FBX with the NLA settings in section 6.
8. **Split** the body by material for `SkinDef` replacements.
9. **Audio:** collect `akevent` names, compute FNV-1 ids, generate `.txtp`, render, encode OGG, add `GROUPS` entries. Start the WAAPI server on port `8091`, then run:
   ```bash
   python tools/build_wwise_audio.py
   ```
10. **Generate the bank** with Wwise 2023.1.8:
    ```bash
    "C:/Audiokinetic/Wwise2023.1.8.8601/Authoring/x64/Release/bin/WwiseConsole.exe" \
      generate-soundbank "<project>.wproj" \
      --bank <SoundbankName> --platform Windows --language SFX \
      --clear-audio-file-cache --save
    ```
    Check the header is `BKHD` and the version is `150`.
11. **VFX:** rebuild prefabs with editor scripts. Attach them to the emitter bones.
12. **Unity:** Generic rig, Avatar, materials, `SkinDef`, Animator. The `DrogozAssetBuilder` in this project builds the controller, blend trees, prefabs, and bundle.
13. **Build the DLL:**
    ```bash
    dotnet build <Project>.csproj -c Release --no-restore
    ```
14. **Build the asset bundle.** Close Unity first. Only one Unity instance can open the project. If the batch build says "another Unity instance is running with this project open", wait for the other build or close the editor.
    ```bash
    "C:/Program Files/Unity 2021.3.45f2/Editor/Unity.exe" -batchmode -nographics -quit \
      -projectPath "<project>/UnityProject" \
      -executeMethod <BuilderClass>.BuildAssetBundle \
      -logFile "<temp>/unity-build.log"
    ```
    Check the log ends with `Exiting batchmode successfully now!`. Check the bundle timestamp in `<project>\UnityProject\AssetBundles`.
15. **Package:** DLL, asset bundle, sound bank, `manifest.json`, `README.md`, `CHANGELOG.md`, `THIRD_PARTY_NOTICES.md`, `icon.png`. Put the bank in `SoundBanks/` next to the DLL.
16. **Verify:** startup log shows the bank loaded, audio events play, materials are not pink, animations and aim work, buff icons show their true colors, and loadout cards apply.

### What we actually ran for Drogoz 0.1.36

- `dotnet build DrogozSurvivor.csproj -c Release --no-restore`
- `Unity.exe -batchmode -nographics -quit -projectPath "...\DrogozSurvivorUnityProject" -executeMethod DrogozAssetBuilder.BuildAssetBundle -logFile "...\unity-build.log"`
- `python tools/extract_paladins_additional_audio.py` (71 OGGs)
- `python tools/build_wwise_audio.py` (WAAPI, port 8091)
- `WwiseConsole generate-soundbank ...` with Wwise `2023.1.8.8601`
- Copy the DLL, `drogozassetbundle`, `DrogozSoundbank.bnk`, manifest, README, CHANGELOG, notices, and icon to the plugin folder.

The common failures we hit:

- The Unity build failed with "another Unity instance is running with this project open". Wait for the other build, then retry.
- The bank was silent when the event names and OGG names disagreed. The rule is `Play_<clip name>`.
- A custom explosion effect had its particles disabled, so it looked invisible. Use `OmniExplosionVFXQuick` for a visible blast.
- Buff icons were tinted by `BuffDef.buffColor`. Set the color to white when the icon must keep its own colors.
- Conditional talent descriptions based on `LocalUser.cachedBody` do not work in character select. Use keywords instead.

---

## 18. RoR2 reference assets and text style

Porting a champion needs vanilla references: prefabs, components, projectile settings, effect paths, and the text style rules.

### 18.1 Extract the game with AssetRipper

Tool: `C:\Personal\software\AssetRipper_win_x64\AssetRipper.GUI.Free.exe`.

1. Open the executable. A console window and a browser GUI open. If the GUI does not open, copy the link from the console.
2. In **Settings**, set **Shader Export Format** to **Dummy Shaders** for Post-SOTS, or **YAML Assets** for Pre-SOTS. Set **Script Export Format** as needed.
3. In **Commands**, enter the Risk of Rain 2 folder and click **Load**.
4. Set an **empty** export folder and click **Export**.
5. Open the exported project with the Unity version named by the guide. It is currently `2021.3.33.23082` for Alloyed Collective. The first load can take a long time. If it shows no progress for more than 10 minutes, something is wrong.
6. For AssetRipper `0.3.4.0` and older: delete `ExportedProject/Assets/LightingDataAsset`, copy `AuxiliaryFiles/GameAssemblies/UnityEngine.UI.dll` to `ExportedProject/Assets/Plugins`, then open the project.

Use the extracted project for shaders, materials, prefabs, and component values. Do not ship extracted assets. Use them as reference.

Guide: https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Assets/Extraction/

### 18.2 Dump prefabs and components with `RoR2AssetDump.cs`

Script: `C:\Personal\projects\ROR2Resources\RoR2AssetDump.cs`.

It writes a text dump of every prefab, component, field, and `EntityStateConfiguration`.

1. Add the script to the mod.
2. In the plugin `Awake`, add:
   ```csharp
   RoR2Application.onLoad += delegate() { RoR2AssetDump.RoR2AssetDump.Execute(Logger); };
   ```
3. Run the game. The dump goes to `<Risk of Rain 2>/prefabs<buildId>`.
4. Read `.prefab.txt` and `.asset.txt` files for component values. `EntityStateConfiguration` shows vanilla skill timings, damage, and projectile fields.

A ready dump for 1.5.0 is at `C:\Personal\projects\ROR2Resources\prefabs1.5.0` (about 663 MB). The provided copy has an extra top-level folder; the dump root is `prefabs1.5.0\prefabs1.5.0`. Use it before extracting again.

### 18.3 Find vanilla asset paths

`C:\Personal\projects\ROR2Resources\assetPathsDump.html` is a searchable dump of addressable asset paths. Search it in a browser or with `grep` to find exact paths, for example:

```
RoR2/Base/Common/VFX/OmniExplosionVFXQuick.prefab
```

Then load the path with `Addressables.LoadAssetAsync<GameObject>(path)`.

### 18.4 Text style tags and sprites

Use the vanilla style tags in `Language.Add` descriptions and keywords. The current list (Hallowed Concepts) is:

| Style | Tag |
| --- | --- |
| Damage | `<style=cIsDamage>` |
| Healing | `<style=cIsHealing>` |
| Utility | `<style=cIsUtility>` |
| Health | `<style=cIsHealth>` |
| Stack | `<style=cStack>` |
| Mono | `<style=cMono>` |
| Death | `<style=cDeath>` |
| User Settings | `<style=cUserSetting>` |
| Artifact | `<style=cArtifact>` |
| Sub | `<style=cSub>` |
| Event | `<style=cEvent>` |
| World Event | `<style=cWorldEvent>` |
| Keyword Name | `<style=cKeywordName>` |
| Shrine | `<style=cShrine>` |
| Lunar Objective | `<style=cLunarObjective>` |
| Human Objective | `<style=cHumanObjective>` |
| Void | `<style=cIsVoid>` |
| Lunar | `<style=cIsLunar>` |
| Boss | `<style=cIsTierBoss>` |
| Cursed | `<style=cIsCursed>` |
| Temporary | `<style=cIsTemporary>` |
| Rental | `<style=cIsRental>` |

Close every tag with `</style>`. Example:

```csharp
"Deal <style=cIsDamage>2200% damage</style> and gain <style=cIsUtility>Ironclad</style>."
```

Inline sprites use this form:

```csharp
"<sprite name=\"LunarCoin\">"
```

Available sprites: `LunarCoin`, `CloudLeft`, `CloudRight`, `Skull`, `TP`, `WIP`, `VoidCoin`.

Live previews:

- https://xuerian.github.io/RoR2LanguageEditor/
- https://icebro.party/ror2helper/

Style reference: https://risk-of-thunder.github.io/R2Wiki/Mod-Creation/Developer-Reference/Style-Reference-Sheet/
