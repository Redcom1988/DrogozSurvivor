# Drogoz — Unity animation setup

This file explains how to wire the Drogoz clips in Unity.

It covers:

1. Import settings
2. Movement blend tree
3. Aim blend tree and the body split
4. State machine parameters
5. Scripts
6. Gotchas

Clip names are in `ANIMATION_BINDINGS.md`.

---

## 0. The one thing to know first

Each aim clip is a **full-body pose**. It has 252 bones and 1764 curves, including the legs.

So the aim clips do **not** give you "top half only". If you play an aim clip, the legs move too.

To get "running legs plus aiming torso", you must split the body with an **Avatar Mask**. That is step 3.

---

## 1. Import settings

1. Select the FBX in the Project window.
2. Open the `Rig` tab.
3. Set `Animation Type` to `Generic`.
4. Set `Avatar Definition` to `Create From This Model`.
5. Press `Apply`.
6. Open the `Animation` tab.
7. Select all clips.
8. Set `Loop Time` **on** for the loops. Set it **off** for everything else.
9. Press `Apply`.

`Root Motion` must stay **off**. All clips are in place. Move the character with code.

### Which clips loop

Loop on:

- `idle_com`, `idle_com_var_01`
- `run_com_*` (8)
- `booster_idle`, `booster_run_*` (8)
- `jump_com_upstate`, `jump_com_downstate`
- `stunned`

Do **not** loop `ability_03_loop`. Thrust is a burst, so that clip never plays in the real game. Its first frame is `ability_03_jetpack` frame 10, so it is a tail of the burst, not a loop.

Loop off for every aim pose, every ability, `fire`, `reload`, `death`, `melee`, `intro`.

---

## 2. Movement blend tree

One node handles idle and all 8 run directions.

1. Make an Animator Controller.
2. Open the Animator window.
3. Right-click, `Create State`, `From New Blend Tree`.
4. Double-click the state.
5. Set `Blend Type` to `2D Freeform Directional`.
6. Set `Parameters` to `moveX` and `moveY`.
7. Add 9 motion fields from this table.

| Field | Clip | X | Y | Angle |
| --- | --- | --- | --- | --- |
| idle | `idle_com` | 0 | 0 | – |
| forward | `run_com_f` | 0 | 1 | 0° |
| forward-right | `run_com_fr` | 0.707 | 0.707 | 45° |
| right | `run_com_r` | 1 | 0 | 90° |
| back-right | `run_com_br` | 0.707 | -0.707 | 135° |
| back | `run_com_b` | 0 | -1 | 180° |
| back-left | `run_com_bl` | -0.707 | -0.707 | 225° |
| left | `run_com_l` | -1 | 0 | 270° |
| forward-left | `run_com_fl` | -0.707 | 0.707 | 315° |

Use radius exactly **1** on all 8 outer fields. Not `(-1, -1)`.

### Why Directional

`2D Freeform Directional` uses the **angle** of the input to pick clips, and the **length** of the input to set speed.

- Angle 225° = back-left. That is exactly `run_com_bl`.
- Length 0 = idle. Length 1 = full run.

So one node covers every direction and the stop.

### What Unity does with real input

| Input | Length | Angle | Result |
| --- | --- | --- | --- |
| `(0, 1)` | 1 | 0° | `run_com_f` alone |
| `(-0.7, -0.7)` | 1 | 225° | `run_com_bl` alone |
| `(0, -1)` | 1 | 180° | `run_com_b` alone |
| `(0.3, -0.9)` | 0.95 | 161° | mix of `run_com_b` and `run_com_br` |
| `(0, 0)` | 0 | – | blends to `idle_com` |

You do not write 8 states. You do not write 8 transitions.

### Speed match

All 8 run clips are 27 frames at 30 fps. They are equal, so they blend in step.

If the feet slide, change the `Speed` value on each field. Use the **same** value on all 8.

---

## 3. Aim

### 3.1 Choose an approach

**Approach A — aim is its own state.** The character stands still while aiming. Simple. Use it for a stand-and-shoot game.

**Approach B — layer split.** The legs keep running while the torso aims. This is what Paladins does. Use it when the player moves and shoots at the same time.

Approach B is described below.

### 3.2 Make the mask

Create `Assets/Animations/DrogozUpperBody.mask`.

Open it and allow only the upper body:

- `spine`, `spine1`, `spine2`
- `neck`, `neck1`, `head`
- both `clavicle` / shoulder bones
- both upper arms, forearms, hands, fingers
- `r_wep_root_bn`
- the left hand IK bones

Turn **off** everything from `pelvis` down:

- `pelvis`
- thighs, calves, feet
- tail bones
- wing and flame bones

### 3.3 Make the layers

| Layer | Name | Weight | Blending | Mask |
| --- | --- | --- | --- | --- |
| 0 | `Base` | 1 | Override | none |
| 1 | `Aim` | float `aimWeight` | Override | `DrogozUpperBody` |

Layer 0 holds the movement blend tree from step 2.

Layer 1 holds the aim blend tree from step 3.4.

Set layer 1 weight from a parameter named `aimWeight`.

### 3.4 Aim blend tree

1. In layer 1, make a state with a blend tree.
2. Set `Blend Type` to `2D Freeform Cartesian`.
3. Set `Parameters` to `aimX` and `aimY`.
4. Add 9 fields.

| Pose | Clip | X | Y |
| --- | --- | --- | --- |
| center | `aim_com_cc` | 0 | 0 |
| up | `aim_com_cu` | 0 | 1 |
| down | `aim_com_cd` | 0 | -1 |
| left | `aim_com_lc` | -1 | 0 |
| right | `aim_com_rc` | 1 | 0 |
| up-left | `aim_com_lu` | -1 | 1 |
| up-right | `aim_com_ru` | 1 | 1 |
| down-left | `aim_com_ld` | -1 | -1 |
| down-right | `aim_com_rd` | 1 | -1 |

Use **Cartesian** here, not Directional. The aim clips are a square grid of poses, not a direction ring.

### 3.5 The other two aim sets

| Set | When |
| --- | --- |
| `aim_com_*` | normal aim |
| `ability_01_aim_*` | the Dragon Punch ultimate is selected |
| `booster_aim_*` | while flying on Thrust |

Ability names used in this file: `ability_01` = **Dragon Punch** (ultimate), `ability_02` = **Fire Spit**, `ability_03` = **Thrust**, `ability_04` = **Salvo**. See `ANIMATION_BINDINGS.md`.

Make one blend tree per set and switch between them with a state.

---

## 4. Parameters

| Parameter | Type | Used by |
| --- | --- | --- |
| `moveX` | Float | movement blend tree |
| `moveY` | Float | movement blend tree |
| `aimX` | Float | aim blend tree |
| `aimY` | Float | aim blend tree |
| `aimWeight` | Float | layer 1 weight |
| `aiming` | Bool | state changes |
| `grounded` | Bool | jump and flight states |
| `fire` | Trigger | `fire` |

---

## 5. Ability state chains

Each ability is a short chain of states, not one clip.

| Ability | Internal name | Chain |
| --- | --- | --- |
| Dragon Punch (ultimate) | `ability_01` | `ability_01_prehit` or `ability_01_prehit_midair`, then `ability_01_posthit` |
| Fire Spit | `ability_02` | `ability_02` |
| Thrust | `ability_03` | `ability_03_jetpack`, then `booster_idle` or `booster_run_*` for direction |
| Salvo | `ability_04` | `ability_04_preload`, then `ability_04_fire` (repeat), then `ability_04_fire_last_round` |

Use `Has Exit Time` for each link, so the clip finishes before the next starts. Do not use a crossfade longer than 0.1 seconds inside a chain.

Set each ability with a Trigger, and lock the other abilities while one chain runs.

---

## 6. Scripts

### 6.1 Movement and facing

```csharp
using UnityEngine;

public class DrogozMove : MonoBehaviour
{
    public Animator animator;
    public float speed = 6f;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(h, v);
        if (input.sqrMagnitude > 1f) input.Normalize();

        animator.SetFloat("moveX", input.x);
        animator.SetFloat("moveY", input.y);

        if (input.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(
                new Vector3(input.x, 0f, input.y));
        }

        transform.position +=
            transform.forward * speed * input.magnitude * Time.deltaTime;
    }
}
```

`Normalize()` matters. A diagonal key press gives length 1.41. Without it, the run plays 1.41 times too fast.

### 6.2 Aim

```csharp
using UnityEngine;

public class DrogozAim : MonoBehaviour
{
    public Animator animator;
    public Transform aimTarget;

    void Update()
    {
        Vector3 world = aimTarget.position - transform.position;
        Vector3 local = transform.InverseTransformDirection(world);

        float yaw   = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        float pitch = Mathf.Asin(local.normalized.y) * Mathf.Rad2Deg;

        float aimX = Mathf.Clamp(yaw / 55f, -1f, 1f);
        float aimY = Mathf.Clamp(pitch / 35f, -1f, 1f);

        animator.SetFloat("aimX", aimX, 0.08f, Time.deltaTime);
        animator.SetFloat("aimY", aimY, 0.08f, Time.deltaTime);
    }
}
```

`InverseTransformDirection` puts the aim in the character's own space. So `aimX` means "left or right of my body", not "left or right of the world".

The `0.08f` is a small smoothing time. Without it, the pose snaps between grid cells.

---

## 7. Gotchas

1. **Do not make 8 movement states.** Use one blend tree. Eight states give pops.
2. **Use radius 1, not 1.41.** Corners are `0.707`, not `1`.
3. **Normalize the input.** Otherwise diagonals run too fast.
4. **Aim clips are full body.** You must mask them, or the legs will change.
5. **Loop Time off for aim poses.** They are 1 frame and must hold.
6. **Root Motion off.** The clips are in place.
7. **The weapon is a bone.** Your launcher is parented to `r_wep_root_bn`. The aim pose moves that bone. Do not animate the weapon.
8. **The vertical aim has only 3 steps.** Up, center, down. Smooth `aimY` in code, or the pose will snap.
9. **The wing flame is not anatomy.** `Drogoz_BoosterFlame` in the blend file is a translucent flame sheet. Do not use it as a body part. Use a particle system for the booster.
10. **No walk clips.** This animset has run only. If you want a walk tier, you must add one.

---

## 8. File map

| Thing | Path |
| --- | --- |
| Blender file | `AltAssets/drogoz_psk_psa.blend` |
| Unity FBX | `AltAssets/drogoz_unity.fbx` |
| Textures (external) | `AltAssets/Textures/*.png` |
| Clip names | `AltAssets/ANIMATION_BINDINGS.md` |
| Transition timings and evidence | `AltAssets/TRANSITIONS_AND_STATE_FLOW.md` |
| Rocket, Fire Spit, thruster FX | `AltAssets/VFX_AND_PROJECTILES.md` |
| This guide | `AltAssets/UNITY_ANIMATION_SETUP.md` |

### What is inside `drogoz_unity.fbx`

| Item | Count |
| --- | --- |
| Armature | 1 |
| Bones | 254 |
| Meshes | 3 (body, launcher, glass) |
| Animation clips | 78 |
| Materials | 4 |

The launcher is baked onto the `r_wep_root_bn` bone. It is **not** a separate armature. One Avatar covers the whole character.

The booster flame mesh is **not** in the FBX. Use particles for it.

### Clip names in Unity

Blender writes the clip name as `skl_pc_drogoz_skin00a_3p|run_com_f`. Unity keeps that full text.

Two ways to fix it:

1. Rename each clip in the FBX `Animation` tab. Slow for 78 clips.
2. Add a small editor script that strips the prefix on import:

```csharp
using UnityEditor;
using UnityEngine;

public class DrogozClipRenamer : AssetPostprocessor
{
    void OnPreprocessAnimation()
    {
        if (!assetPath.EndsWith("drogoz_unity.fbx")) return;

        ModelImporter importer = (ModelImporter)assetImporter;
        ModelImporterClipAnimation[] clips = importer.clipAnimations;

        for (int i = 0; i < clips.Length; i++)
        {
            int bar = clips[i].name.LastIndexOf('|');
            if (bar >= 0)
                clips[i].name = clips[i].name.Substring(bar + 1);
        }

        importer.clipAnimations = clips;
    }
}
```

Put it in `Assets/Editor/DrogozClipRenamer.cs`.

---

# 9. Handoff: what was done to the model

Read this before you change anything.

## 9.1 The launcher is baked into the body skeleton

**Before**

```
skl_pc_drogoz_skin00a_3p        armature, 254 bones
└── Drogoz_Weapon_ARM           armature, 30 bones, bone-parented to r_wep_root_bn
    ├── 40_MICWEPDrogozV2_1_0_0 15,662 verts, skinned to Drogoz_Weapon_ARM
    └── 7_MICGlass_1_0_0           576 verts, skinned to Drogoz_Weapon_ARM
```

Unity cannot build one Avatar from two armatures. The launcher drifts, or does not follow the hand.

**Now**

```
skl_pc_drogoz_skin00a_3p             armature, 254 bones
├── skl_pc_drogoz_skin00a_3p.001     body      16,661 verts, 2 materials
├── 40_MICWEPDrogozV2_1_0_0          launcher  15,662 verts, 1 material
└── 7_MICGlass_1_0_0                 glass        576 verts, 1 material
```

Both weapon meshes now have:

- exactly one vertex group, `r_wep_root_bn`
- every vertex at weight `1.0`
- one Armature modifier that points at the body armature
- no weapon armature at all

The launcher keeps the fit that was tuned by eye. Do not re-scale it.

### The regression check

If a future change moves the launcher, these world bounding boxes will differ.

| Mesh | Min | Max |
| --- | --- | --- |
| `40_MICWEPDrogozV2_1_0_0` | (-61.2, 18.5, 10.2) | (-19.3, 81.1, 79.1) |
| `7_MICGlass_1_0_0` | (-38.2, 24.8, 47.1) | (-25.4, 42.2, 65.7) |

### The math, if you must redo it

Blender deforms a skinned vertex like this:

```
v_out = M_pose * M_rest^-1 * v_rest
```

So to keep a vertex at its current visible place:

```
v_rest = M_rest * M_pose^-1 * (armature_world^-1 * v_world)
```

where:

- `M_rest` = `body.data.bones["r_wep_root_bn"].matrix_local`
- `M_pose` = `body.pose.bones["r_wep_root_bn"].matrix`

The first attempt left out `M_rest * M_pose^-1`. The pose was then applied twice, and the launcher jumped about **73 units**. That is the distance between the rest and posed bone at that moment.

### Steps to redo the bake

1. Remove the Armature modifier from the weapon mesh.
2. Clear the parent, keep transform.
3. Apply location, rotation and scale. The vertices are now in world space.
4. `mesh.transform(armature_world.inverted())`
5. `object.matrix_world = armature.matrix_world`
6. Clear vertex groups. Add one group named `r_wep_root_bn`. Add every vertex at weight `1.0`.
7. Add an Armature modifier that points at the body armature.
8. Parent the mesh to the body armature, `keep_transform`.
9. Apply `M_rest @ M_pose.inverted()` to the mesh data. This is the step that was missing.
10. Check the bounding box against the table above.

The weapon scale was **40** when it was baked. That scale is now inside the vertex positions, so the object scale is 1.

## 9.2 The booster flame is not part of the body

`mic_drogozwings_a` comes from the `fx_drogoz` package. It is a translucent flame sheet, not anatomy:

- `BlendMode = BLEND_Translucent`
- `flamecolor1 = (24, 6, 0.75)`
- `flamecolor2 = (6, 0.6, 0.025)`
- diffuse = `t_gen_distort_pack_a`
- opacity = `t_drogoxwing_a`

The 192 flame faces were split off the body into an object named `Drogoz_BoosterFlame`. It is hidden, and it is **not** in the FBX.

Do not weld it back. Use a Unity particle system on the booster bones.

## 9.3 Four clips are not their original length

| Clip | Original | Now | Reason |
| --- | --- | --- | --- |
| `booster_fire` | 35 | 28 | 7 frames of dead air at the end |
| `death` | 46 | 33 | 13 frames of dead air at the end |
| `idle_com_var_01` | 96 | 95 | last frame was a copy of the first, which stalls a loop |
| `stunned` | 108 | 107 | same duplicate-frame stall |

Every other clip keeps its original length. Nothing was cut to 24 frames.

`ability_03_loop` is still 19 frames, but it is unused. See `ANIMATION_BINDINGS.md`, section 4.3.

## 9.4 The file must stay at 30 fps

The clips were baked by the game at 30 fps. The scene is set to 30 fps.

If you see 24 in the scene settings, every clip plays 25 percent slow. Set it back to 30.

Note: the manual frame range on an action does **not** limit the timeline. Only the scene range does.

## 9.5 The export call

This is the exact call that made `drogoz_unity.fbx`:

```python
bpy.ops.export_scene.fbx(
    filepath=".../AltAssets/drogoz_unity.fbx",
    use_selection=True,
    add_leaf_bones=False,
    bake_anim=True,
    bake_anim_use_nla_strips=True,
    bake_anim_use_all_actions=False,
)
```

With these 4 objects selected:

- `skl_pc_drogoz_skin00a_3p`
- `skl_pc_drogoz_skin00a_3p.001`
- `40_MICWEPDrogozV2_1_0_0`
- `7_MICGlass_1_0_0`

Rules:

- `use_selection=True` is what keeps the flame out of the FBX.
- `bake_anim_use_all_actions` must be `False`. Blender 5 does not export loose actions.
- The 78 NLA tracks are the source of the 78 clips. All must be present, unmuted and not soloed.
- Clear the active action before export, or Blender may add one extra take.
- `add_leaf_bones=False` keeps the bone count at 254. Unity does not need tip bones.

## 9.6 Re-export after a change

1. Change the blend.
2. Clear the active action: `arm.animation_data.action = None`.
3. Check that all 78 tracks are unmuted and not soloed.
4. Select the 4 objects. Make the armature active.
5. Run the export call above.
6. Expect **4 to 6 minutes** and about **102 MB**. The MCP call will time out. That is normal. Watch the file size until it stops growing.
7. Copy the blend to `AltAssets/drogoz_psk_psa.blend`.

---

# 10. Open items

| # | Item | Where | What to do |
| --- | --- | --- | --- |
| 1 | Glass material | blend + Unity | Alpha is 0.35 in Blender. In Unity, make it a transparent material. Standard shader, Rendering Mode = Transparent, or a URP Lit material with Surface Type = Transparent. |
| 2 | Textures are not linked | Unity | Drag each PNG onto its material. Table in section 7. |
| 3 | Booster flame texture is 64x64 | blend | The full-size copy is missing from the game files. The cache file `automated.tfc` does not exist in this Paladins copy. Do not chase it. Use particles. |
| 4 | No walk clips | animset | The game has run only. Add a walk tier if the game needs one. |
| 5 | `ability_03_loop` unused | animset | Keep it, do not play it. |
| 6 | `turn_com_l90` / `turn_com_r90` | animset | Not needed for RoR2. RoR2 turns by code, not by clip. |
| 7 | Clip name prefix | Unity | 78 clips arrive as `skl_pc_drogoz_skin00a_3p|name`. Use the renamer script in section 8. |

## Materials as they stand in the blend

| Material | Used by | Blend | Textures |
| --- | --- | --- | --- |
| `mic_pc_drogoz_id1_skin00a` | body | opaque | `drogoz_body.png` + normal, 2048 |
| `mic_pc_drogoz_id2_skin00a` | body | opaque | `drogoz_head.png` + normal, 1024 |
| `40_MICWEPDrogozV2_1_0_0` | launcher | opaque | `drogoz_weapon.png` + normal, 1024 |
| `7_MICGlass_1_0_0` | glass | transparent | `drogoz_weapon.png` + normal, alpha 0.35 |
| `mic_drogozwings_a` | flame (hidden) | transparent, emissive 12 | `t_drogoxwing_a.tga`, 64 |

Blender 5.3 reports the opaque materials as `HASHED`. That is the new EEVEE naming for opaque. Ignore it. The blend mode does not travel to Unity anyway.

---

# 11. Warning: the C# in this repo came before this model work

The code under `Characters/Survivors/Drogoz/` was written against an earlier Animator Controller. It is **not** a description of the controller in this guide.

The old code expects these names:

**Animator parameters**

```
MoveX, MoveY      float
Moving            bool
Grounded          bool
VerticalSpeed     float
```

**States on layer `Gesture, Override`**

```
Shoot, Reload, EnterReload, FireSpit
```

**States on layer `FullBody, Override`**

```
SalvoArm, Thrust
```

**Extra parameter**

```
Reload.playbackRate
```

If the new controller keeps these names, the old code still works. If it does not, both the controller and the C# must change together.

Suggested mapping from the old names to the clips in this set:

| Old state name | Layer | Clip to use |
| --- | --- | --- |
| `Shoot` | Gesture, Override | `fire` |
| `Reload` | Gesture, Override | `reload` |
| `EnterReload` | Gesture, Override | first 6 frames of `reload`, or a new short clip |
| `FireSpit` | Gesture, Override | `ability_02` |
| `SalvoArm` | FullBody, Override | `ability_04_preload` |
| `Thrust` | FullBody, Override | `ability_03_jetpack` |

The old code also replays `Run` by hand:

```csharp
animator.Play("Run", 0, 0f);
```

That comment says imported clips hold their last pose. This animset does **not** have that problem any more. The loops were trimmed in the blend file. That workaround can be removed once the new controller is in place.

RoR2 calls animations by **state name on a named layer**, not by blend tree position. So the movement blend tree in section 2 is only useful if your own code drives `MoveX` and `MoveY`. Keep that in mind before you build it.
