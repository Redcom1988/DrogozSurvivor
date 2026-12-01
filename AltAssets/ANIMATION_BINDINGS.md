# Drogoz animation bindings

Every clip in `drogoz_psk_psa.blend`. Clip count: **78**.

All clips run at **30 frames per second**. The "Frames" column is the clip length in frames. To get seconds, divide by 30.

## Champion kit reference

These are the four abilities, in the game's internal order.

| Game ability | Internal name | What it does |
| --- | --- | --- |
| Ultimate | `ability_01` | **Dragon Punch** — flies up and punches down |
| Ability 2 | `ability_02` | **Fire Spit** — spits an explosive loogie |
| Ability 3 (movement) | `ability_03` | **Thrust** — the booster jet that lifts him |
| Ability 4 | `ability_04` | **Salvo** — fires all remaining rockets at once |
| Primary fire | `fire` | **Rocket Launcher** — one rocket per shot |

## Naming rules

- `_f` = forward
- `_b` = backward
- `_l` = left
- `_r` = right
- `_fl` / `_fr` / `_bl` / `_br` = the four diagonals
- Two letters at the end of an aim clip = row then column. Example: `cu` = center row, up column.

---

## 1. Ground movement (loops)

| Clip | Frames | Read as |
| --- | --- | --- |
| `idle_com` | 95 | Standing still, breathing and tail sway |
| `idle_com_var_01` | 95 | Second idle, different weight shift |
| `run_com_f` | 27 | Running forward |
| `run_com_fr` | 27 | Running forward and to the right |
| `run_com_r` | 27 | Running to the right, no forward or back |
| `run_com_br` | 27 | Running backward and to the right |
| `run_com_b` | 27 | Running backward, facing forward |
| `run_com_bl` | 27 | Running backward and to the left |
| `run_com_l` | 27 | Running to the left, no forward or back |
| `run_com_fl` | 27 | Running forward and to the left |

Use these 8 run clips in one blend tree. See `UNITY_ANIMATION_SETUP.md`.

There are **no walk clips** in this animset.

While airborne the game switches to the `booster_*` set in section 2, not this one. See `TRANSITIONS_AND_STATE_FLOW.md`.

---

## 2. Thrust flight — while airborne (`booster_*`)

These are the clips for while Thrust has him in the air.

| Clip | Frames | Read as |
| --- | --- | --- |
| `booster_idle` | 33 | Hovering in place on the thrusters |
| `booster_run_f` | 33 | Flying forward |
| `booster_run_fr` | 33 | Flying forward and to the right |
| `booster_run_r` | 33 | Flying right |
| `booster_run_br` | 33 | Flying backward and to the right |
| `booster_run_b` | 33 | Flying backward |
| `booster_run_bl` | 33 | Flying backward and to the left |
| `booster_run_l` | 33 | Flying left |
| `booster_run_fl` | 33 | Flying forward and to the left |
| `booster_fire` | 28 | Firing the rocket launcher while flying |

Example: `booster_run_bl` = the player is on Thrust and holds the backward-left direction.

---

## 3. Aim poses (1 frame each, full body)

Each aim clip is a **single held pose**. It is not a motion. Turn `Loop Time` off.

The grid has 3 rows and 3 columns. 9 poses per set.

- First letter: `c` = center, `l` = left, `r` = right
- Second letter: `u` = up, `c` = center, `d` = down

### 3.1 `aim_com_*` — normal aim, standing

| Clip | Read as |
| --- | --- |
| `aim_com_cc` | Aiming straight ahead |
| `aim_com_cu` | Aiming up |
| `aim_com_cd` | Aiming down |
| `aim_com_lc` | Aiming to the left |
| `aim_com_lu` | Aiming up and to the left |
| `aim_com_ld` | Aiming down and to the left |
| `aim_com_rc` | Aiming to the right |
| `aim_com_ru` | Aiming up and to the right |
| `aim_com_rd` | Aiming down and to the right |

### 3.2 `ability_01_aim_*` — Dragon Punch aim

The aim set used while the ultimate is selected or targeting. Same 9 directions.

| Clip | Read as |
| --- | --- |
| `ability_01_aim_cc` | Dragon Punch aim, straight ahead |
| `ability_01_aim_cu` | Dragon Punch aim, up |
| `ability_01_aim_cd` | Dragon Punch aim, down |
| `ability_01_aim_lc` | Dragon Punch aim, left |
| `ability_01_aim_lu` | Dragon Punch aim, up and left |
| `ability_01_aim_ld` | Dragon Punch aim, down and left |
| `ability_01_aim_rc` | Dragon Punch aim, right |
| `ability_01_aim_ru` | Dragon Punch aim, up and right |
| `ability_01_aim_rd` | Dragon Punch aim, down and right |

### 3.3 `booster_aim_*` — aiming while flying

Same 9 directions, while airborne on Thrust.

| Clip | Read as |
| --- | --- |
| `booster_aim_cc` | Flight aim, straight ahead |
| `booster_aim_cu` | Flight aim, up |
| `booster_aim_cd` | Flight aim, down |
| `booster_aim_lc` | Flight aim, left |
| `booster_aim_lu` | Flight aim, up and left |
| `booster_aim_ld` | Flight aim, down and left |
| `booster_aim_rc` | Flight aim, right |
| `booster_aim_ru` | Flight aim, up and right |
| `booster_aim_rd` | Flight aim, down and right |

---

## 4. Abilities

### 4.1 Dragon Punch — ultimate (`ability_01_*`)

| Clip | Frames | Read as |
| --- | --- | --- |
| `ability_01_prehit` | 60 | Dragon Punch wind-up, standing on the ground |
| `ability_01_prehit_midair` | 60 | Dragon Punch wind-up, already airborne |
| `ability_01_posthit` | 15 | Dragon Punch recovery after the impact |
| `ability_01_moving` | 39 | Dragon Punch started while running |
| `ability_01_aim_*` | 1 each | Targeting poses, 9 directions (see 3.2) |

Suggested order: `ability_01_prehit` → (`ability_01_prehit_midair`) → `ability_01_posthit`.

### 4.2 Fire Spit (`ability_02`)

| Clip | Frames | Read as |
| --- | --- | --- |
| `ability_02` | 16 | Fire Spit, the spit itself |

The loogie projectile is a separate mesh. This clip is only the body motion.

### 4.3 Thrust — booster (`ability_03_*`)

| Clip | Frames | Read as |
| --- | --- | --- |
| `ability_03_jetpack` | 29 | Thrust ignition, the burst that lifts him off the ground |
| `ability_03_loop` | 19 | Tail of the burst, a subtle hover. **Likely unused** — see note below |

**Note on `ability_03_loop`.** Thrust is a burst, not a hold, so this clip never plays in the real game. I checked the data. Its first frame matches `ability_03_jetpack` frame 10, so it is a continuation of the burst, not a separate loop. Only the helper bones move inside it. Keep it for reference, but do not put it in your controller.

Suggested order: `ability_03_jetpack` → `booster_idle` or `booster_run_*`.

### 4.4 Salvo (`ability_04_*`)

| Clip | Frames | Read as |
| --- | --- | --- |
| `ability_04_preload` | 38 | Salvo wind-up, spin up before the burst |
| `ability_04_fire` | 6 | One rocket of the salvo |
| `ability_04_fire_last_round` | 61 | The final rocket, with the long recoil and recovery |

Suggested order: `ability_04_preload` → `ability_04_fire` (repeat) → `ability_04_fire_last_round`.

---

## 5. Primary fire and melee

| Clip | Frames | Read as |
| --- | --- | --- |
| `fire` | 28 | Rocket Launcher, one rocket |
| `reload` | 52 | Rocket Launcher reload, drum swap |
| `melee` | 11 | Melee swing |

---

## 6. Reactions and states

| Clip | Frames | Read as |
| --- | --- | --- |
| `death` | 33 | Death, collapse |
| `stunned` | 107 | Stunned, dizzy loop |
| `feared` | 22 | Feared, panic recoil |
| `stasis` | 28 | Held in stasis, frozen in place |
| `hookedgrab` | 12 | Grabbed by an enemy hook |
| `hookedpull` | 1 | Pose while being pulled by a hook |
| `intro` | 59 | Spawn or match intro |
| `mountsummon` | 95 | Summoning the mount |

---

## 7. Jump and turn

| Clip | Frames | Read as |
| --- | --- | --- |
| `jump_com_prejump` | 3 | Jump crouch, the push-off |
| `jump_com_upstate` | 28 | Rising loop in the air |
| `jump_com_downstate` | 29 | Falling loop in the air |
| `jump_com_land` | 4 | Landing impact |
| `turn_com_l90` | 19 | Turn 90 degrees to the left |
| `turn_com_r90` | 19 | Turn 90 degrees to the right |

---

## 8. Empty placeholders (ignore)

These 4 actions have **0 frames**. They are leftovers from the game's own blend setup. Do not use them. Do not delete them if you re-export.

| Clip | Frames |
| --- | --- |
| `booster_blend_temp` | 0 |
| `booster_run_blend_temp` | 0 |
| `idle_com_blend_temp` | 0 |
| `run_com_blend_temp` | 0 |

---

## Quick reference: control to clip

| Player action | Clip or set |
| --- | --- |
| Stand still | `idle_com`, `idle_com_var_01` |
| Run on the ground | `run_com_*` (8 directions) |
| Jump up | `jump_com_prejump` then `jump_com_upstate` |
| Fall | `jump_com_downstate` |
| Land | `jump_com_land` |
| Ultimate: Dragon Punch | `ability_01_prehit` / `_midair` then `ability_01_posthit` |
| Ability 2: Fire Spit | `ability_02` |
| Ability 3: Thrust | `ability_03_jetpack` then `booster_run_*` |
| Fly in a direction | `booster_run_*` (8 directions) |
| Ability 4: Salvo | `ability_04_preload`, `ability_04_fire`, `ability_04_fire_last_round` |
| Shoot | `fire` |
| Reload | `reload` |
| Melee | `melee` |
| Aim | `aim_com_*` (9 poses) |
| Aim while flying | `booster_aim_*` (9 poses) |
| Die | `death` |
| Get stunned | `stunned` |
