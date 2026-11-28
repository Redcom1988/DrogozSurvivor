# Paladins Drogoz AnimTree decode

Date: 2026-11-28

## What was decoded

The UE3 controller is:

```text
DROGOZ_ASSETS_SF.upk
at_pc_drogoz_3p
index 1321
offset 8513106
size 1765 bytes
```

The parser recovered:

- 113 animation node references.
- Root child graph.
- Parent and child links.
- Blend weights.
- Sequence names.
- Directional animation order.
- Aim-offset clip names.
- Fire-channel nodes.
- Full-body and posture branches.
- Skeleton control bones.

REA was not used. REA does not currently parse UE3 `AnimTree` objects. The decode uses UELib for object metadata and a custom raw UE3 property parser.

## Output files

- `tools/paladins_animation_objects/drogoz_animtree.json`
- `tools/paladins_animation_objects/drogoz_animtree.md`
- `tools/paladins_animation_objects/drogoz_animation_map.md`
- `tools/decompile_paladins_animtree.py`

## Main graph

```text
AnimTree
  -> TurnInPlaceRotator
  -> FullBody slot
  -> BlendByPosture
  -> BlendBySpeed
  -> TurnInPlace
  -> BlendByPaladinsCharacter
```

The character-state node has these branches:

- Idle.
- Fire in hand.
- Fire alternate.
- Fire ability.
- Fire movement.
- Fire ultimate.
- Reload.
- Retrieve.
- Emote.
- Fire supporting device.

## Directional animation order

The directional nodes store clips in this order:

1. Forward.
2. Back.
3. Left.
4. Right.
5. Forward-right.
6. Forward-left.
7. Back-right.
8. Back-left.

This matches `run_com_*` and `booster_run_*`.

## Aim poses

Ground aim:

```text
aim_com_lu, aim_com_lc, aim_com_ld,
aim_com_cu, aim_com_cc, aim_com_cd,
aim_com_ru, aim_com_rc, aim_com_rd
```

Booster aim:

```text
booster_aim_lu, booster_aim_lc, booster_aim_ld,
booster_aim_cu, booster_aim_cc, booster_aim_cd,
booster_aim_ru, booster_aim_rc, booster_aim_rd
```

The first letter is left, center, or right. The second letter is up, center, or down.

## Clip coverage

- Exported Blender actions: 78, including helper actions.
- Unique clip names referenced by the controller: 83.
- Exported actions referenced by the controller: 67.

The controller also references 16 mount and emote clips that are not in the current character export.

Eleven exported actions are not referenced by this controller. These include helper clips, alternate idles, death, intro, melee, and the Booster loop.

## Important result

The controller confirms the main RoR2 mapping:

| RoR2 state | Paladins clip |
|---|---|
| Idle | `idle_com` |
| Run | `run_com_*` |
| Jump | `jump_com_*` |
| Booster flight | `booster_idle`, `booster_run_*` |
| Rocket fire | `fire` |
| Fire Spit | `ability_02` |
| Thrust | `ability_03_jetpack` |
| Salvo arm | `ability_04_preload` |
| Salvo fire | `ability_04_fire` |
| Salvo last rocket | `ability_04_fire_last_round` |
| Reload | `reload` |

The controller does not fix the visual quality of a source clip. `idle_com` is still a crouched Paladins combat pose. A RoR2 standing idle must be selected or authored separately.

## Next step

Use `drogoz_animation_map.md` to build the Unity controller. Keep the decoded state names and directional order. Do not guess the animation mapping again.
