# Drogoz transitions and state flow

How Paladins itself moves between animation states: airborne, shooting, and reloading.

This file answers three questions:

1. Does Thrust use the normal idle and run, or a separate set?
2. How does reload get back to aim or idle?
3. Where exactly do the blends go?

Everything here was measured from the clips, not guessed. The method is at the end so it can be repeated.

---

## 1. Short answers

| Question | Answer |
| --- | --- |
| Does mid-air use `idle_com` / `run_com_*`? | **No.** A separate `booster_*` set exists for the air. |
| Does reload blend back to aim? | **No blend.** The clip ends on the aim pose. |
| Does Fire Spit blend back to aim? | **Yes, briefly.** Its body ends 12.2 from the aim pose, not on it. |
| Where is the blend then? | On the way **into** reload and fire, and on the way **out of** Fire Spit, melee and Dragon Punch. |

---

## 2. The airborne set (Thrust)

Paladins has a complete parallel family for flight:

| Clip | Frames | Role |
| --- | --- | --- |
| `ability_03_jetpack` | 29 | ignition burst, lift-off |
| `booster_idle` | 33 | hover in place |
| `booster_run_f/b/l/r/fl/fr/bl/br` | 33 each | flying in 8 directions |
| `booster_aim_*` (9 poses) | 1 each | aiming while flying |
| `booster_fire` | 28 | firing while flying |

### Why this is a separate set and not a variant

Measured pose distances:

| Comparison | Distance |
| --- | --- |
| `booster_idle[0]` vs `run_com_f[0]` | 673 |
| `booster_idle[0]` vs `idle_com[0]` | 687 |
| `booster_idle[0]` vs `booster_run_f[0]` | 474 |

The hover pose sits about 675 away from both ground poses. It is closer to its own run. So the air is its own pose space.

### The aim set settles it

There are **9 booster aim poses**. If the game reused the ground idle or run in the air, a separate booster aim set would have no purpose. Paladins ships one, so the air has its own locomotion and its own aim.

### Sequence

```
ground            ignition            air
run/idle  ---->  ability_03_jetpack  ---->  booster_idle  or  booster_run_*
                        (29f)                (33f loop)      (33f loop)
```

`ability_03_jetpack` ends **942** away from `booster_idle[0]`. So even that step needs a real blend. It cannot be cut.

### `ability_03_loop` is not part of this

That clip is unused. Its first frame matches `ability_03_jetpack` frame 10 (distance 2.52), so it is the tail of the burst, not a loop. See `ANIMATION_BINDINGS.md`, section 4.3.

---

## 3. Weapon actions end on the aim pose

I compared the **last frame** of each weapon clip to the base poses.

| From | To | Distance | Verdict |
| --- | --- | --- | --- |
| `reload[end]` | `aim_com_cc[0]` | **1.9** | same pose |
| `reload[end]` | `idle_com[0]` | 43.7 | close, not same |
| `reload[end]` | `reload[0]` | 164.6 | very different |
| `reload[end]` | `fire[0]` | 178.2 | very different |
| `fire[end]` | `aim_com_cc[0]` | **0.0** | identical |

`fire` ends on the aim pose **exactly**. `reload` ends 1.9 away, which is brow and chain helper bones, not visible body.

**Conclusion:** every weapon action is authored to land on the neutral aim pose. The controller then returns to the base state with **no blend at all**. The pose already matches.

That is why reloading feels so snappy in game.

---

## 4. Entering is where the blend is

| From | To | Distance |
| --- | --- | --- |
| `reload[0]` | `aim_com_cc[0]` | **166.5** |
| `reload[0]` | `idle_com[0]` | 208.3 |

Reload **starts** far from the base pose. So the crossfade belongs on entry, not on exit.

```
            blend IN            (clip)            blend OUT
aim/idle  ---------->  reload  ---------->  aim pose  --------->  aim/idle
            ~0.15 s                       none, pose matches

aim/idle  ---------->  fire    ---------->  aim pose  --------->  aim/idle
            ~0.10 s                       none, pose matches
```

---

## 5. Abilities do not all land on the aim pose

Fire Spit is the case that breaks the pattern.

The raw total says `ability_02[end]` is 100.9 from the aim pose. But most of that is helper bones, not visible geometry. Splitting the measurement by bone type gives the real picture.

### Fire Spit (`ability_02`)

| Target | Visible body | Helper bones | Worst visible bone |
| --- | --- | --- | --- |
| `aim_com_cc[0]` | **12.2** | 88.7 | 0.85 `fx_cso_cog_bn` |
| `idle_com[0]` | **13.9** | 131.0 | 0.85 `fx_cso_cog_bn` |

The body ends **close** to the aim pose, but not on it. The gap is spread over many bones with a largest single difference of 0.85. That reads as a small settle, not a wrong pose.

### All abilities against `aim_com_cc[0]`

| Clip | End frame | Visible body | Helper bones | Verdict |
| --- | --- | --- | --- | --- |
| `fire` | 28 | 0.0 | 0.0 | identical, cut out |
| `ability_04_fire_last_round` | 61 | 0.0 | 0.0 | identical, cut out |
| `reload` | 52 | 0.9 | 1.0 | identical, cut out |
| `ability_04_preload` | 38 | 0.9 | 1.0 | identical, cut out |
| `ability_02` Fire Spit | 16 | 12.2 | 88.7 | close, short blend out |
| `melee` | 11 | 14.3 | 299.3 | close, short blend out |
| `ability_01_posthit` | 15 | 30.3 | 75.1 | noticeable, longer blend out |

### What this means

- Shots, reload and Salvo land on the aim pose. **Cut out** of them.
- Fire Spit and melee settle near the aim pose. **Blend out briefly**, about 0.08 to 0.12 s.
- Dragon Punch recovery is the furthest at 30.3 with one bone at 8.25. **Blend out** about 0.15 s.

---

## 6. Full measurement table

Distances are the sum of absolute keyframe deltas across all 1764 curves. They mix location (centimetres) and rotation (quaternion units), so only compare them with each other.

| A | Frame | B | Frame | Total | Worst bone |
| --- | --- | --- | --- | --- | --- |
| `reload` | end | `reload` | 0 | 164.6 | `secondhandik_bn` |
| `reload` | end | `idle_com` | 0 | 43.7 | `ammochain04_01_bn` |
| `reload` | end | `aim_com_cc` | 0 | 1.9 | `l_brow_02_bn` |
| `reload` | end | `fire` | 0 | 178.2 | `secondhandik_bn` |
| `reload` | 0 | `idle_com` | 0 | 208.3 | `ammochain04_01_bn` |
| `reload` | 0 | `aim_com_cc` | 0 | 166.5 | `secondhandik_bn` |
| `fire` | end | `aim_com_cc` | 0 | 0.0 | — |
| `fire` | end | `idle_com` | 0 | 44.0 | `ammochain04_01_bn` |
| `ability_03_jetpack` | end | `booster_idle` | 0 | 942.4 | `r_wingfx_03_bn` |
| `ability_03_jetpack` | end | `booster_run_f` | 0 | 1033.0 | `r_footstrike_ex` |
| `ability_03_jetpack` | end | `run_com_f` | 0 | 786.9 | `r_wingfx_03_bn` |
| `ability_03_jetpack` | end | `idle_com` | 0 | 610.9 | `r_wingfx_03_bn` |
| `booster_idle` | 0 | `run_com_f` | 0 | 673.2 | `r_footstrike_ex` |
| `booster_idle` | 0 | `idle_com` | 0 | 686.7 | `r_footstrike_ex` |
| `booster_idle` | 0 | `booster_run_f` | 0 | 474.0 | `l_footstrike_ex` |
| `booster_run_f` | 0 | `booster_aim_cc` | 0 | 473.9 | `l_footstrike_ex` |
| `booster_run_f` | 0 | `aim_com_cc` | 0 | 656.9 | `r_footstrike_ex` |

---

## 7. Rules for the mod

### Weapon states

| Transition | Crossfade |
| --- | --- |
| into `Shoot` | 0.10 s |
| into `Reload` | 0.15 s |
| out of `Shoot` | 0.02 s, or none |
| out of `Reload` | 0.02 s, or none |
| out of `Fire Spit` (`ability_02`) | 0.10 s |
| out of `Melee` | 0.10 s |
| out of Dragon Punch (`ability_01_posthit`) | 0.15 s |

A long fade out of reload would only smear a pose that already matches.

### Airborne

| Transition | Crossfade |
| --- | --- |
| ground to `ability_03_jetpack` | 0.10 s |
| `ability_03_jetpack` to `booster_idle` / `booster_run_*` | 0.15 to 0.20 s |
| `booster_idle` to `booster_run_*` | 0.10 s, they blend well |
| air to ground (`jump_com_land`) | 0.10 s |

### Which clip in the air

| Action | Ground clip | Air clip |
| --- | --- | --- |
| move | `run_com_*` | `booster_run_*` |
| idle | `idle_com` | `booster_idle` |
| aim | `aim_com_*` | `booster_aim_*` |
| shoot | `fire` | `booster_fire` |

**Do not** blend `fire` onto a flying body. Use `booster_fire`.

### Loops

The `booster_run_*` clips are 33 frames and the ground `run_com_*` are 27. They are not the same length, so never blend one into the other mid-stride. Switch sets with a crossfade at the moment `Grounded` changes.

---

## 8. Caveats

The totals include helper and IK bones:

- `r_wingfx_01..03_bn` and `l_wingfx_01..03_bn` — flame emitters
- `r_footstrike_ex` and `l_footstrike_ex` — foot plant helpers
- `ammochain04_01_bn`, `secondhandik_bn`, `l_brow_02_bn` — detail bones

These are not visible geometry, so they inflate the numbers.

For reload and fire this does not matter. Distances of 0.0 and 1.9 across all 1764 curves mean the whole pose matches, helpers included.

For the airborne numbers, treat them as relative only: air versus ground is roughly 675 apart, air versus air roughly 474.

Section 5 splits the measure into visible body and helper bones. That is the honest way to judge an ability. The helper set used there is any bone whose name contains:

```
_sc  _ex  prop  ammochain  secondhandik  wingfx  brow  fang  teeth  tongue
```

A raw total of 100 can still mean a visually near-identical pose once those are removed.

---

## 9. How to re-measure

Run this on the blend file. It prints the same table.

```python
import bpy

def fcurves_of(act):
    for layer in act.layers:
        for strip in layer.strips:
            for slot in act.slots:
                cb = strip.channelbag(slot)
                if cb is None:
                    continue
                for fc in cb.fcurves:
                    yield fc

def pose(act, f):
    return {(fc.data_path, fc.array_index): fc.evaluate(float(f)) for fc in fcurves_of(act)}

def dist(a, b):
    total = 0.0
    worst = (0.0, "")
    for k in set(a) | set(b):
        d = abs(a.get(k, 0.0) - b.get(k, 0.0))
        total += d
        if d > worst[0]:
            worst = (d, k[0])
    return total, worst

def show(a_name, a_f, b_name, b_f):
    total, (mx, path) = dist(pose(bpy.data.actions[a_name], a_f),
                             pose(bpy.data.actions[b_name], b_f))
    bone = path.split('"')[1] if path.startswith('pose.bones["') else path
    print("%-26s -> %-26s total=%8.1f worst=%7.2f %s" % (a_name, b_name, total, mx, bone))

show("reload", 52, "aim_com_cc", 0)
show("fire", 28, "aim_com_cc", 0)
show("booster_idle", 0, "idle_com", 0)
```

Use the last frame of each clip. `frame_range[1]` gives it.

---

## 10. See also

| Topic | File |
| --- | --- |
| Clip names and meanings | `ANIMATION_BINDINGS.md` |
| Unity setup, masks, blend trees | `UNITY_ANIMATION_SETUP.md` |
| Rocket, Fire Spit, thruster FX | `VFX_AND_PROJECTILES.md` |
