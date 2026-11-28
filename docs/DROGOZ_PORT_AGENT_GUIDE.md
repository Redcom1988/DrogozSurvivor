# Drogoz Port: Agent Guide

Read `PALADINS_TO_ROR2_PORTING_NOTES.md` first for project history. This file tells you how to work, in what order, and what counts as done.

## 0. Rules of engagement

1. **Measure before you change.** Never tune a bone, offset or rotation by hand until a numeric comparison shows where the error is.
2. **One variable at a time.** Change one thing, rebuild, re-measure, log the result.
3. **Do not apply the RiskofDeadlock glTF to Unity conversion to our FBX path.** Our Blender FBX exporter already applies an axis conversion. Only verify the final Unity result.
4. **Keep five renderers, one material each.** `DrogozBody`, `DrogozHead`, `DrogozWings`, `DrogozWeaponMain`, `DrogozWeaponGlass`. Never merge into a multi-material renderer.
5. **Keep one combined FBX** (254-bone rig, weapon welded to `r_wep_root_bn`). Never reintroduce a separate weapon FBX or Unity-side weapon offsets.
6. **Do not disable `CharacterModel`** to hide errors.
7. **Report suspicious results instead of accepting them.** If a number looks too good, or a fix "works" without an explanation, say so and verify it a second way.
8. **Log everything** to `docs/port-log.md`: what you changed, the measurement before and after, and the conclusion.

## 1. Current goal

Fix the twisted head and feet/lower legs in Unity while the root stays upright. The source `idle_com` in Blender looks correct. The imported Unity `idle_com` does not.

Likely causes, in the order to test them:

1. Bone axis/roll mismatch from the Blender FBX export (armature node type, primary/secondary bone axis, armature scale/rotation).
2. Quaternion sign flips or wrong component order in imported curves.
3. UE3 PSA per-bone translation data applied where the bind-pose translation should be kept.
4. A root or pelvis rotation folded differently in Unity.
5. `AimAnimator` adding rotation on top of the clip.

## 2. Step-by-step plan

### Step 1: Isolate `AimAnimator`

- Disable `AimAnimator` on the model (leave `CharacterModel` enabled).
- Play `idle_com` and screenshot head and feet.
- Result A: pose is correct, so the animation import is fine and the aim rig is the problem. Go to Phase E of the notes.
- Result B: pose is still twisted, so continue to Step 2.

### Step 2: Validate the bind pose (no animation)

- Instantiate the model with no Animator controller playing.
- Dump each bone's Unity `localRotation` and `localPosition` for the bones listed in Step 3.
- Dump the same bones' rest-pose local transforms from Blender.
- Pass criterion: the rotation difference per bone is a fixed, explainable axis conversion (see Step 4), not random per bone.
- If the bind pose is wrong, fix the FBX export root or armature settings first. Do not touch animation yet.

### Step 3: Dump Blender source data

Bones to check: `pelvis`, `neck`, `neck1`, `head`, `l_calf`, `r_calf`, `l_foot`, `r_foot`, plus `r_wep_root_bn`.

Frames to check for `idle_com`: first, middle, last.

For each bone and frame, store:

- Rest local rotation (relative to parent).
- Posed local rotation (relative to parent).
- The **delta** = `rest_local.inverted() @ posed_local`.
- The delta's rotation **angle** in degrees.

Reference snippet (run inside Blender with the armature selected):

```python
import bpy, json, math
arm = bpy.context.object
act = bpy.data.actions["idle_com"]
arm.animation_data.action = act
bones = ["pelvis","neck","neck1","head","l_calf","r_calf","l_foot","r_foot"]
f0, f1 = int(act.frame_range[0]), int(act.frame_range[1])
frames = [f0, (f0+f1)//2, f1]
out = {}

def local_mat(pb):
    if pb.parent:
        return pb.parent.matrix.inverted() @ pb.matrix
    return pb.matrix

def rest_local(b):
    if b.parent:
        return b.parent.matrix_local.inverted() @ b.matrix_local
    return b.matrix_local

for fr in frames:
    bpy.context.scene.frame_set(fr)
    for name in bones:
        pb = arm.pose.bones[name]
        rl = rest_local(pb.bone).to_quaternion()
        pl = local_mat(pb).to_quaternion()
        d = rl.inverted() @ pl
        out.setdefault(name, {})[fr] = {
            "delta_wxyz": [d.w, d.x, d.y, d.z],
            "delta_angle_deg": math.degrees(d.angle),
        }
json.dump(out, open("blender_idle_com_deltas.json","w"), indent=2)
```

Check that the printed angle uses the shortest path (`abs` of the signed angle can exceed 180). Normalize the quaternion so `w >= 0` before measuring.

### Step 4: Dump Unity data and compare

In an Editor script:

1. Instantiate the model prefab.
2. Cache each bone's bind `localRotation` with no clip applied.
3. Call `clip.SampleAnimation(go, time)` at the same three normalized times.
4. For each bone compute `delta = Quaternion.Inverse(bindLocal) * sampledLocal` and its angle.
5. Write `unity_idle_com_deltas.json` in the same shape as the Blender file.

Compare the two JSON files:

| Observation | Meaning | Next action |
|---|---|---|
| Delta **angles match**, axes differ by a constant conjugation | Axis conversion issue in export | Fix FBX export axis/bone settings or add the explicit conversion |
| Delta **angles match**, quaternions differ only in sign | Sign continuity issue | Enforce `w >= 0` and continuity when building curves |
| Delta **angles differ** for head/feet only | Wrong bone axes or translation retargeting | Check bone roll in the FBX, check PSA translation handling |
| Delta angles differ **everywhere** | Wrong frame sampling or wrong clip | Verify clip name, fps, and sample times |

Do not guess. State which row applies, with numbers.

### Step 5: Fix at the source

- Preferred: fix the **export** (Blender side), not the Unity side.
- If FBX import cannot be made correct, switch to the **sampled-clip pipeline**:
  1. Sample every action in Blender at 30 fps (per-bone local position and quaternion).
  2. Convert to Unity space with an explicit matrix, covered by a unit test.
  3. Write legacy `AnimationClip` curves in Unity with quaternion continuity.
  4. Remove root motion.
  5. Keep source clip names.
- Never patch single bones with manual offsets as a final fix.

### Step 6: Re-validate

Re-run Steps 3 and 4 for these clips: `idle_com`, `run_com_f`, `run_com_b`, `run_com_l`, `run_com_r`, `booster_idle`, `booster_run_f`, `fire`, `reload`, `ability_03_jetpack`, `ability_03_loop`.

### Step 7: Aim and weapon (only after poses match)

Follow Phase E of the notes. Measure the hand-to-muzzle vector in hand space. Do not trust the weapon bind direction.

## 3. Acceptance criteria

The task is done only when all of these hold:

- [ ] `AimAnimator` disabled: `idle_com` head and feet match Blender within a small tolerance (state the tolerance, suggest 2 degrees).
- [ ] Delta angles match across all bones listed in Step 3 for all three sampled frames.
- [ ] Display root and body root local rotation are identity.
- [ ] Model faces Unity `+Z` and up is `+Y`.
- [ ] Weapon bounds sit within a set distance of `r_wep_root_bn`.
- [ ] Automated checks from section 9 of the notes pass.
- [ ] In-game screenshots of loadout and gameplay match the Blender reference render.

## 4. Do not do

- Do not merge renderers.
- Do not disable `CharacterModel`.
- Do not use global affix guard hooks.
- Do not hand-tune head or feet rotations before the comparison in Step 4.
- Do not declare success from a single screenshot.
- Do not redistribute extracted Paladins assets without checking the rights situation. Ask the user before packaging anything for public release.

## 5. Output format for your reports

For each investigation round, reply with:

1. **What I changed** (one line).
2. **Measurement** (table of before/after delta angles).
3. **Conclusion** (which row of the Step 4 table, and why).
4. **Next step** (one action).
5. **Doubts** (anything that looks suspicious or unverified).
