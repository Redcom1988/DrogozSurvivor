# Drogoz Paladins animation map for RoR2

This map comes from the decoded `at_pc_drogoz_3p` controller.
Use it to choose clips. It does not prove that every source clip looks good in RoR2.

## Main state chain

`AnimTree` -> `TurnInPlaceRotator` -> `FullBody` slot -> `BlendByPosture` -> `BlendBySpeed` -> `TurnInPlace` -> `BlendByPaladinsCharacter`

The character-state node exposes these branches:

- `idle_0`
- `fire inhand_1`
- `fire alt_2`
- `fire ability_3`
- `fire movement_4`
- `fire ult_5`
- `reload_6`
- `retrieve_7`
- `emote_8`
- `fire supporting device_9`

## Suggested RoR2 mapping

| RoR2 state | Paladins clip or node |
|---|---|
| Idle | `idle_com` |
| Run forward/back/left/right | `run_com_f/b/l/r` |
| Run diagonals | `run_com_fr/fl/br/bl` |
| Jump start | `jump_com_prejump` |
| Jump up | `jump_com_upstate` |
| Jump down | `jump_com_downstate` |
| Land | `jump_com_land` |
| Booster idle | `booster_idle` |
| Booster directional flight | `booster_run_f/b/l/r/fr/fl/br/bl` |
| Rocket fire | `fire` |
| Fire Spit | `ability_02` |
| Thrust start | `ability_03_jetpack` |
| Thrust loop | `ability_03_loop` |
| Salvo arm | `ability_04_preload` |
| Salvo fire | `ability_04_fire` |
| Salvo last rocket | `ability_04_fire_last_round` |
| Reload | `reload` |
| Stun | `stunned` |
| Fear | `feared` |
| Hook pull | `hookedpull` |
| Turn right | `turn_com_r90` |

## Aim poses

Ground aim node: `aim_com_lu/lc/ld/cu/cc/cd/ru/rc/rd`.
Booster aim node: `booster_aim_lu/lc/ld/cu/cc/cd/ru/rc/rd`.

The suffix means left/center/right plus up/center/down.

## Directional blend order

The directional nodes store clips in this order:

1. forward
2. back
3. left
4. right
5. forward-right
6. forward-left
7. back-right
8. back-left

## Clip coverage

Exported Blender actions: 78 (includes helper actions)
Unique clip names referenced by controller: 83
Exported actions referenced by controller: 67

Controller clips missing from the current export:

- `emote`
- `emote_loop`
- `emote_loop_still`
- `emote_roaming_intro`
- `emote_roaming_loop`
- `emote_roaming_still`
- `mount_idle`
- `mount_jump_downstate`
- `mount_jump_land`
- `mount_jump_prejump`
- `mount_jump_preland`
- `mount_jump_upstate`
- `mount_run_b`
- `mount_run_f`
- `mount_run_l`
- `mount_run_r`

Exported actions not referenced by this controller:

- `ability_03_loop`
- `booster_blend_temp`
- `booster_fire`
- `booster_run_blend_temp`
- `death`
- `idle_com_blend_temp`
- `idle_com_var_01`
- `intro`
- `melee`
- `mountsummon`
- `run_com_blend_temp`
