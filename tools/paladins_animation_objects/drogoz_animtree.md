# Drogoz Paladins AnimTree dump

Package: `C:\Personal\projects\DrogozSurvivor\tools\ueexplorer_output\unpacked\DROGOZ_ASSETS_SF.upk`
Controller: `at_pc_drogoz_3p` (index 1321, 1765 bytes)
Nodes: 113

## Root children

- `child` -> `tganimturninplace_rotator` (index 19963, weight 1.0000000)

## Animation groups

- `mountidle` rate 1.0000000 nodes []
- `mountrun` rate 1.0000000 nodes []

## Skeleton controls

- Bone `spine1` -> `tgskelcon_hitreaction`
- Bone `spine` -> `tgskelcon_hitreaction_10`
- Bone `neck` -> `tgskelcon_hitreaction_11`
- Bone `head` -> `tgskelcon_hitreaction_12`
- Bone `pelvis` -> `tgskelcon_hitreaction_13`
- Bone `prop1` -> `tgskelcontrolsinglebone`
- Bone `l_hand` -> `19423`
- Bone `r_wep_root_bn` -> `tgskelcontrolsinglebone_2`
- Bone `acc_jaw_scale_bn` -> `tgskelcon_skingate_1`
- Bone `acc_head_scale_bn` -> `tgskelcon_skingate_1`
- Bone `root` -> `tgskelcon_mirrorfromothermesh_19`

## Nodes in evaluation order

### 1. `at_pc_drogoz_3p` — at_pc_drogoz_3p

- Object: `at_pc_drogoz_3p` (index 1321)
- Children:
  - `child` -> `tganimturninplace_rotator` (index 19963, weight 1.0000000)

### 2. `tganimturninplace_rotator` — tganimturninplace_rotator

- Object: `tganimturninplace_rotator` (index 19963)
- Children:
  - `input` -> `fullbody` (index 19860, weight 1.0000000)

### 3. `fullbody` — TgAnimNodeSlot

- Object: `tganimnodeslot_5` (index 19860)
- Target weights: [1.0, 0.0, 0.0]
- Children:
  - `source` -> `tganimblendbyposture` (index 19747, weight 1.0000000)
  - `channel  0` -> `None` (index 0, weight 0.0000000)
  - `channel  1` -> `None` (index 0, weight 0.0000000)

### 4. `tganimblendbyposture` — tganimblendbyposture

- Object: `tganimblendbyposture` (index 19747)
- Active child: 2
- Target weights: [0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `transition` -> `tganimblendbyposture_player_1` (index 19748, weight 0.0000000)
  - `default` -> `tganimnodeblendbydrogozflying_15` (index 19804, weight 0.0000000)
  - `genericfire1` -> `tganimnodeblendbydrogozflying_15` (index 19804, weight 1.0000000)
  - `mount` -> `mount` (index 19740, weight 0.0000000)
  - `stunned` -> `tganimnodesequence_18` (index 19832, weight 0.0000000)
  - `scared` -> `tganimnodesequence_26` (index 19837, weight 0.0000000)
  - `pulled` -> `tganimnodesequence_31` (index 19839, weight 0.0000000)
  - `fearlift` -> `tganimnodesequence_32` (index 19840, weight 0.0000000)
  - `shootwhilepull` -> `tganimblendperbone` (index 19756, weight 0.0000000)
  - `child10` -> `None` (index 0, weight 0.0000000)

### 5. `tganimblendbyposture_player_1` — tganimblendbyposture_player

- Object: `tganimblendbyposture_player_1` (index 19748)

### 6. `tganimnodeblendbydrogozflying_15` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_15` (index 19804)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimblendperbone_15` (index 19757, weight 1.0000000)
  - `flying` -> `tganimblendperbone_15` (index 19757, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 7. `tganimblendperbone_15` — tganimblendperbone

- Object: `tganimblendperbone_15` (index 19757)
- Children:
  - `source` -> `tganimblendbynodename` (index 19741, weight 1.0000000)
  - `target` -> `tganimblendperbone_3` (index 19758, weight 1.0000000)

### 8. `tganimblendbynodename` — tganimblendbynodename

- Object: `tganimblendbynodename` (index 19741)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `tganimblendbyspeed_1` (index 19750, weight 1.0000000)
  - `child2` -> `tganimblendbypaladinscharacter_3` (index 19745, weight 0.0000000)

### 9. `tganimblendbyspeed_1` — tganimblendbyspeed

- Object: `tganimblendbyspeed_1` (index 19750)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `tganimnodeblendbydrogozflying_13` (index 19801, weight 1.0000000)
  - `child2` -> `tganimblendbypaladinscharacter_1` (index 19744, weight 0.0000000)

### 10. `tganimnodeblendbydrogozflying_13` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_13` (index 19801)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimblendbynodename_1` (index 19742, weight 1.0000000)
  - `flying` -> `tganimblendbypaladinscharacter_1` (index 19744, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 11. `tganimblendbynodename_1` — tganimblendbynodename

- Object: `tganimblendbynodename_1` (index 19742)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `tganimturninplace` (index 19961, weight 1.0000000)
  - `child2` -> `tganimblendbypaladinscharacter_3` (index 19745, weight 0.0000000)

### 12. `tganimturninplace` — tganimturninplace

- Object: `tganimturninplace` (index 19961)
- Children:
  - `source` -> `tganimblendbypaladinscharacter_3` (index 19745, weight 1.0000000)
  - `turntransition` -> `tganimturninplace_player` (index 19962, weight 0.0000000)

### 13. `tganimturninplace_player` — tganimturninplace_player

- Object: `tganimturninplace_player` (index 19962)
- Sequence: `turn_com_r90`

### 14. `tganimblendbypaladinscharacter_1` — tganimblendbypaladinscharacter

- Object: `tganimblendbypaladinscharacter_1` (index 19744)
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `idle_0` -> `tganimnodeblendbydrogozflying_148` (index 19803, weight 1.0000000)
  - `fire inhand_1` -> `None` (index 0, weight 0.0000000)
  - `fire alt_2` -> `None` (index 0, weight 0.0000000)
  - `fire ability_3` -> `None` (index 0, weight 0.0000000)
  - `fire movement_4` -> `tganimnodeblendbydrogozflying_12` (index 19800, weight 0.0000000)
  - `fire ult_5` -> `tganimnodeblendbydrogozflying_18` (index 19807, weight 0.0000000)
  - `reload_6` -> `None` (index 0, weight 0.0000000)
  - `retrieve_7` -> `None` (index 0, weight 0.0000000)
  - `emote_8` -> `tganimblendbyemote_8` (index 19736, weight 0.0000000)
  - `fire supporting device_9` -> `None` (index 0, weight 0.0000000)

### 15. `tganimblendperbone_3` — tganimblendperbone

- Object: `tganimblendperbone_3` (index 19758)
- Children:
  - `source` -> `tganimblendbypaladinscharacter_3` (index 19745, weight 1.0000000)
  - `target` -> `tganimblendbypaladinscharacter_5` (index 19746, weight 1.0000000)

### 16. `tganimblendbypaladinscharacter_5` — tganimblendbypaladinscharacter

- Object: `tganimblendbypaladinscharacter_5` (index 19746)
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `idle_0` -> `tganimnodeblendbydrogozflying_148` (index 19803, weight 1.0000000)
  - `fire inhand_1` -> `None` (index 0, weight 0.0000000)
  - `fire alt_2` -> `None` (index 0, weight 0.0000000)
  - `fire ability_3` -> `None` (index 0, weight 0.0000000)
  - `fire movement_4` -> `tganimnodeblendbydrogozflying_17` (index 19806, weight 0.0000000)
  - `fire ult_5` -> `tganimnodeblendbydrogozflying_18` (index 19807, weight 0.0000000)
  - `reload_6` -> `None` (index 0, weight 0.0000000)
  - `retrieve_7` -> `None` (index 0, weight 0.0000000)
  - `emote_8` -> `tganimblendbyemote_8` (index 19736, weight 0.0000000)
  - `fire supporting device_9` -> `None` (index 0, weight 0.0000000)

### 17. `tganimnodeblendbydrogozflying_17` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_17` (index 19806)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodeaimoffset_11` (index 19780, weight 1.0000000)
  - `flying` -> `tganimnodeaimoffset_12` (index 19781, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 18. `tganimnodeaimoffset_11` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_11` (index 19780)
- Children:
  - `input` -> `tganimnodesequence_2358` (index 19834, weight 1.0000000)

### 19. `tganimnodesequence_2358` — TgAnimNodeSequence

- Object: `tganimnodesequence_2358` (index 19834)
- Sequence: `booster_idle`

### 20. `tganimnodeaimoffset_12` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_12` (index 19781)
- Children:
  - `input` -> `tganimnodesequence_3477` (index 19843, weight 1.0000000)

### 21. `tganimnodesequence_3477` — TgAnimNodeSequence

- Object: `tganimnodesequence_3477` (index 19843)
- Sequence: `ability_03_jetpack`

### 22. `mount` — tganimblendbymountskin

- Object: `tganimblendbymountskin_12` (index 19740)
- Target weights: [1.0, 0.0, 0.0]
- Children:
  - `child1` -> `tganimblendbynodename_74` (index 19743, weight 1.0000000)
  - `child2` -> `mounted` (index 19755, weight 0.0000000)
  - `child3` -> `mounted` (index 19752, weight 0.0000000)

### 23. `tganimblendbynodename_74` — tganimblendbynodename

- Object: `tganimblendbynodename_74` (index 19743)
- Active child: 1
- Target weights: [0.0, 1.0]
- Children:
  - `child1` -> `mount_leans` (index 19794, weight 0.0000000)
  - `child2` -> `mount` (index 19738, weight 1.0000000)

### 24. `mount_leans` — TgAnimNodeAimOffsetCharge

- Object: `tganimnodeaimoffset_charge_14` (index 19794)
- Children:
  - `input` -> `mount` (index 19738, weight 1.0000000)

### 25. `mount` — tganimblendbyfall

- Object: `tganimblendbyfall_1` (index 19738)
- Active child: 6
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `up` -> `tganimnodesequence_33` (index 19841, weight 0.0000000)
  - `uploop` -> `tganimnodesequence_35` (index 19844, weight 0.0000000)
  - `down` -> `tganimnodesequence_36` (index 19845, weight 0.0000000)
  - `pre-land` -> `tganimnodesequence_42` (index 19846, weight 0.0000000)
  - `land` -> `tganimnodesequence_43` (index 19847, weight 0.0000000)
  - `jump` -> `None` (index 0, weight 0.0000000)
  - `none` -> `mounted` (index 19751, weight 1.0000000)

### 26. `tganimnodesequence_33` — TgAnimNodeSequence

- Object: `tganimnodesequence_33` (index 19841)
- Sequence: `mount_jump_prejump`

### 27. `tganimnodesequence_35` — TgAnimNodeSequence

- Object: `tganimnodesequence_35` (index 19844)
- Sequence: `mount_jump_upstate`

### 28. `tganimnodesequence_36` — TgAnimNodeSequence

- Object: `tganimnodesequence_36` (index 19845)
- Sequence: `mount_jump_downstate`

### 29. `tganimnodesequence_42` — TgAnimNodeSequence

- Object: `tganimnodesequence_42` (index 19846)
- Sequence: `mount_jump_preland`

### 30. `tganimnodesequence_43` — TgAnimNodeSequence

- Object: `tganimnodesequence_43` (index 19847)
- Sequence: `mount_jump_land`

### 31. `mounted` — tganimblendbyspeed

- Object: `tganimblendbyspeed_3` (index 19751)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `mount_idle` (index 19848, weight 1.0000000)
  - `child2` -> `mounted` (index 19856, weight 0.0000000)

### 32. `mount_idle` — TgAnimNodeSequence

- Object: `tganimnodesequence_44` (index 19848)
- Sequence: `mount_idle`

### 33. `mounted` — TgAnimNodeSequence

- Object: `tganimnodesequence_606` (index 19856)
- Sequence: `mount_run_f`

### 34. `mounted` — tganimblendbyspeed

- Object: `tganimblendbyspeed_8` (index 19755)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `mounted` (index 19828, weight 1.0000000)
  - `child2` -> `tganimnodeblendanimsbydirection_5` (index 19797, weight 0.0000000)

### 35. `mounted` — TgAnimNodeSequence

- Object: `tganimnodesequence_14` (index 19828)
- Sequence: `mount_idle`

### 36. `tganimnodeblendanimsbydirection_5` — TgAnimNodeBlendAnimsByDirection

- Object: `tganimnodeblendanimsbydirection_5` (index 19797)
- Sequence: `mount_run_f`
- Directional animations:
  - `mount_run_f` direction forward weight None
  - `mount_run_b` direction back weight None
  - `mount_run_l` direction left weight None
  - `mount_run_r` direction right weight None
  - `mount_run_r` direction forward_right weight None
  - `mount_run_l` direction forward_left weight None
  - `mount_run_r` direction back_right weight None
  - `mount_run_l` direction back_left weight None

### 37. `mounted` — tganimblendbyspeed

- Object: `tganimblendbyspeed_5` (index 19752)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `mounted` (index 19824, weight 1.0000000)
  - `child2` -> `tganimnodesequence_2` (index 19833, weight 0.0000000)

### 38. `mounted` — TgAnimNodeSequence

- Object: `tganimnodesequence_1021` (index 19824)
- Sequence: `mount_idle`

### 39. `tganimnodesequence_2` — TgAnimNodeSequence

- Object: `tganimnodesequence_2` (index 19833)
- Sequence: `mount_run_f`

### 40. `tganimnodesequence_18` — TgAnimNodeSequence

- Object: `tganimnodesequence_18` (index 19832)
- Sequence: `stunned`

### 41. `tganimnodesequence_26` — TgAnimNodeSequence

- Object: `tganimnodesequence_26` (index 19837)
- Sequence: `feared`

### 42. `tganimnodesequence_31` — TgAnimNodeSequence

- Object: `tganimnodesequence_31` (index 19839)
- Sequence: `hookedpull`

### 43. `tganimnodesequence_32` — TgAnimNodeSequence

- Object: `tganimnodesequence_32` (index 19840)
- Sequence: `stasis`

### 44. `tganimblendperbone` — tganimblendperbone

- Object: `tganimblendperbone` (index 19756)
- Children:
  - `source` -> `tganimnodesequence_7` (index 19857, weight 1.0000000)
  - `target` -> `tganimblendbypaladinscharacter_3` (index 19745, weight 1.0000000)

### 45. `tganimnodesequence_7` — TgAnimNodeSequence

- Object: `tganimnodesequence_7` (index 19857)
- Sequence: `jump_com_downstate`

### 46. `tganimblendbypaladinscharacter_3` — tganimblendbypaladinscharacter

- Object: `tganimblendbypaladinscharacter_3` (index 19745)
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `idle_0` -> `tganimnodeblendbydrogozflying_148` (index 19803, weight 1.0000000)
  - `fire inhand_1` -> `tganimnodeblendbydrogozflying_65` (index 19809, weight 0.0000000)
  - `fire alt_2` -> `tganimnodeblendbydrogozflying_14` (index 19802, weight 0.0000000)
  - `fire ability_3` -> `tganimnodeblendbydrogozflying_16` (index 19805, weight 0.0000000)
  - `fire movement_4` -> `tganimnodeblendbydrogozflying_12` (index 19800, weight 0.0000000)
  - `fire ult_5` -> `tganimnodeblendbydrogozflying_18` (index 19807, weight 0.0000000)
  - `reload_6` -> `tganimnodeblendbydrogozflying_19` (index 19808, weight 0.0000000)
  - `retrieve_7` -> `None` (index 0, weight 0.0000000)
  - `emote_8` -> `tganimblendbyemote_8` (index 19736, weight 0.0000000)
  - `fire supporting device_9` -> `None` (index 0, weight 0.0000000)

### 47. `tganimnodeblendbydrogozflying_148` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_148` (index 19803)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodeaimoffset` (index 19778, weight 1.0000000)
  - `flying` -> `tganimnodeaimoffset_2` (index 19785, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 48. `tganimnodeaimoffset` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset` (index 19778)
- Children:
  - `input` -> `tganimblendbyfall` (index 19737, weight 1.0000000)

### 49. `tganimnodeaimoffset_2` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_2` (index 19785)
- Children:
  - `input` -> `tganimblendbyfall` (index 19737, weight 1.0000000)

### 50. `tganimblendbyfall` — tganimblendbyfall

- Object: `tganimblendbyfall` (index 19737)
- Active child: 6
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `up` -> `tganimnodesequence_9` (index 19859, weight 0.0000000)
  - `uploop` -> `tganimnodesequence_2648` (index 19838, weight 0.0000000)
  - `down` -> `tganimnodesequence_45` (index 19849, weight 0.0000000)
  - `pre-land` -> `None` (index 0, weight 0.0000000)
  - `land` -> `tganimnodesequence_8` (index 19858, weight 0.0000000)
  - `jump` -> `None` (index 0, weight 0.0000000)
  - `none` -> `tganimblendbyspeed` (index 19749, weight 1.0000000)

### 51. `tganimnodesequence_9` — TgAnimNodeSequence

- Object: `tganimnodesequence_9` (index 19859)
- Sequence: `jump_com_prejump`

### 52. `tganimnodesequence_2648` — TgAnimNodeSequence

- Object: `tganimnodesequence_2648` (index 19838)
- Sequence: `jump_com_upstate`

### 53. `tganimnodesequence_45` — TgAnimNodeSequence

- Object: `tganimnodesequence_45` (index 19849)
- Sequence: `jump_com_downstate`

### 54. `tganimnodesequence_8` — TgAnimNodeSequence

- Object: `tganimnodesequence_8` (index 19858)
- Sequence: `jump_com_land`

### 55. `tganimblendbyspeed` — tganimblendbyspeed

- Object: `tganimblendbyspeed` (index 19749)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `tganimnodeblendbydrogozflying_66` (index 19810, weight 1.0000000)
  - `child2` -> `tganimnodeblendbydrogozflying_11` (index 19799, weight 0.0000000)

### 56. `tganimnodeblendbydrogozflying_66` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_66` (index 19810)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodesequence_2405` (index 19835, weight 1.0000000)
  - `flying` -> `tganimnodesequence_2406` (index 19836, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 57. `tganimnodesequence_2405` — TgAnimNodeSequence

- Object: `tganimnodesequence_2405` (index 19835)
- Sequence: `idle_com`

### 58. `tganimnodesequence_2406` — TgAnimNodeSequence

- Object: `tganimnodesequence_2406` (index 19836)
- Sequence: `booster_idle`

### 59. `tganimnodeblendbydrogozflying_11` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_11` (index 19799)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodeblendanimsbydirection` (index 19795, weight 1.0000000)
  - `flying` -> `tganimnodeblendanimsbydirection_146` (index 19796, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 60. `tganimnodeblendanimsbydirection` — TgAnimNodeBlendAnimsByDirection

- Object: `tganimnodeblendanimsbydirection` (index 19795)
- Sequence: `run_com_f`
- Directional animations:
  - `run_com_f` direction forward weight None
  - `run_com_b` direction back weight None
  - `run_com_l` direction left weight None
  - `run_com_r` direction right weight None
  - `run_com_fr` direction forward_right weight None
  - `run_com_fl` direction forward_left weight None
  - `run_com_br` direction back_right weight None
  - `run_com_bl` direction back_left weight None

### 61. `tganimnodeblendanimsbydirection_146` — TgAnimNodeBlendAnimsByDirection

- Object: `tganimnodeblendanimsbydirection_146` (index 19796)
- Sequence: `booster_run_f`
- Directional animations:
  - `booster_run_f` direction forward weight None
  - `booster_run_b` direction back weight None
  - `booster_run_l` direction left weight None
  - `booster_run_r` direction right weight None
  - `booster_run_fr` direction forward_right weight None
  - `booster_run_fl` direction forward_left weight None
  - `booster_run_br` direction back_right weight None
  - `booster_run_bl` direction back_left weight None

### 62. `tganimnodeblendbydrogozflying_65` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_65` (index 19809)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodeaimoffset_5` (index 19788, weight 1.0000000)
  - `flying` -> `tganimnodeaimoffset_6` (index 19789, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 63. `tganimnodeaimoffset_5` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_5` (index 19788)
- Children:
  - `input` -> `tganimnodefittoduration_1` (index 19821, weight 1.0000000)

### 64. `tganimnodeaimoffset_6` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_6` (index 19789)
- Children:
  - `input` -> `tganimnodefittoduration_1` (index 19821, weight 1.0000000)

### 65. `tganimnodefittoduration_1` — TgAnimNodeFitToDuration

- Object: `tganimnodefittoduration_1` (index 19821)
- Children:
  - `input` -> `tganimblendbyfiremode` (index 19739, weight 1.0000000)

### 66. `tganimblendbyfiremode` — tganimblendbyfiremode

- Object: `tganimblendbyfiremode` (index 19739)
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `fire mode 1` -> `tganimnodesequence_11` (index 19825, weight 1.0000000)
  - `fire mode 2` -> `tganimblendbyammo` (index 19735, weight 0.0000000)
  - `fire mode 3` -> `None` (index 0, weight 0.0000000)
  - `fire mode 4` -> `None` (index 0, weight 0.0000000)
  - `fire mode 5` -> `None` (index 0, weight 0.0000000)

### 67. `tganimnodesequence_11` — TgAnimNodeSequence

- Object: `tganimnodesequence_11` (index 19825)
- Sequence: `fire`
- Rate: 0.9333330

### 68. `tganimblendbyammo` — tganimblendbyammo

- Object: `tganimblendbyammo` (index 19735)
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `child1` -> `tganimnodesequence_10` (index 19823, weight 1.0000000)
  - `child2` -> `tganimnodesequence_12` (index 19826, weight 0.0000000)
  - `child3` -> `tganimnodesequence_13` (index 19827, weight 0.0000000)
  - `child4` -> `tganimnodesequence_15` (index 19829, weight 0.0000000)
  - `child5` -> `tganimnodesequence_16` (index 19830, weight 0.0000000)

### 69. `tganimnodesequence_10` — TgAnimNodeSequence

- Object: `tganimnodesequence_10` (index 19823)
- Sequence: `ability_04_fire`
- Rate: 0.2000000

### 70. `tganimnodesequence_12` — TgAnimNodeSequence

- Object: `tganimnodesequence_12` (index 19826)
- Sequence: `ability_04_fire`
- Rate: 0.2000000

### 71. `tganimnodesequence_13` — TgAnimNodeSequence

- Object: `tganimnodesequence_13` (index 19827)
- Sequence: `ability_04_fire`
- Rate: 0.2000000

### 72. `tganimnodesequence_15` — TgAnimNodeSequence

- Object: `tganimnodesequence_15` (index 19829)
- Sequence: `ability_04_fire`
- Rate: 0.2000000

### 73. `tganimnodesequence_16` — TgAnimNodeSequence

- Object: `tganimnodesequence_16` (index 19830)
- Sequence: `ability_04_fire_last_round`
- Rate: 2.0333331

### 74. `tganimnodeblendbydrogozflying_14` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_14` (index 19802)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodeaimoffset_7` (index 19790, weight 1.0000000)
  - `flying` -> `tganimnodeaimoffset_8` (index 19791, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 75. `tganimnodeaimoffset_7` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_7` (index 19790)
- Children:
  - `input` -> `tganimnodesequence_17` (index 19831, weight 1.0000000)

### 76. `tganimnodeaimoffset_8` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_8` (index 19791)
- Children:
  - `input` -> `tganimnodesequence_17` (index 19831, weight 1.0000000)

### 77. `tganimnodesequence_17` — TgAnimNodeSequence

- Object: `tganimnodesequence_17` (index 19831)
- Sequence: `ability_02`

### 78. `tganimnodeblendbydrogozflying_16` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_16` (index 19805)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodeaimoffset_9` (index 19792, weight 1.0000000)
  - `flying` -> `tganimnodeaimoffset_10` (index 19779, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 79. `tganimnodeaimoffset_9` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_9` (index 19792)
- Children:
  - `input` -> `tganimnodesequence_34` (index 19842, weight 1.0000000)

### 80. `tganimnodeaimoffset_10` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_10` (index 19779)
- Children:
  - `input` -> `tganimnodesequence_34` (index 19842, weight 1.0000000)

### 81. `tganimnodesequence_34` — TgAnimNodeSequence

- Object: `tganimnodesequence_34` (index 19842)
- Sequence: `ability_04_preload`

### 82. `tganimnodeblendbydrogozflying_12` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_12` (index 19800)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `tganimnodeaimoffset_3` (index 19786, weight 1.0000000)
  - `flying` -> `tganimnodeaimoffset_4` (index 19787, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 83. `tganimnodeaimoffset_3` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_3` (index 19786)
- Children:
  - `input` -> `tganimnodechannelfire_2` (index 19811, weight 1.0000000)

### 84. `tganimnodeaimoffset_4` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_4` (index 19787)
- Children:
  - `input` -> `tganimnodechannelfire_2` (index 19811, weight 1.0000000)

### 85. `tganimnodechannelfire_2` — TgAnimNodeChannelFire

- Object: `tganimnodechannelfire_2` (index 19811)
- Active child: 1
- Target weights: [1.0, 0.0, 0.0]
- Children:
  - `start` -> `None` (index 0, weight 0.0000000)
  - `loop` -> `tganimnodesequence_48` (index 19850, weight 1.0000000)
  - `end` -> `None` (index 0, weight 0.0000000)

### 86. `tganimnodesequence_48` — TgAnimNodeSequence

- Object: `tganimnodesequence_48` (index 19850)
- Sequence: `ability_03_jetpack`

### 87. `tganimnodeblendbydrogozflying_18` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_18` (index 19807)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `ult` (index 19782, weight 1.0000000)
  - `flying` -> `tganimnodeblendbyabilitydragonslam` (index 19798, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 88. `ult` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_13` (index 19782)
- Children:
  - `input` -> `tganimnodeblendbyabilitydragonslam` (index 19798, weight 1.0000000)

### 89. `tganimnodeblendbyabilitydragonslam` — TgAnimNodeBlendByAbilityDragonSlam

- Object: `tganimnodeblendbyabilitydragonslam` (index 19798)
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `readyflightfromground` -> `ult` (index 19851, weight 1.0000000)
  - `readyflightfromair` -> `ult` (index 19852, weight 0.0000000)
  - `flying` -> `ult` (index 19793, weight 0.0000000)
  - `punch` -> `ult` (index 19854, weight 0.0000000)
  - `endflight` -> `None` (index 0, weight 0.0000000)

### 90. `ult` — TgAnimNodeSequence

- Object: `tganimnodesequence_49` (index 19851)
- Sequence: `ability_01_prehit`

### 91. `ult` — TgAnimNodeSequence

- Object: `tganimnodesequence_50` (index 19852)
- Sequence: `ability_01_prehit_midair`

### 92. `ult` — TgAnimNodeAimOffsetCharge

- Object: `tganimnodeaimoffset_charge` (index 19793)
- Children:
  - `input` -> `tganimnodesequence_51` (index 19853, weight 1.0000000)

### 93. `tganimnodesequence_51` — TgAnimNodeSequence

- Object: `tganimnodesequence_51` (index 19853)
- Sequence: `ability_01_moving`

### 94. `ult` — TgAnimNodeSequence

- Object: `tganimnodesequence_52` (index 19854)
- Sequence: `ability_01_posthit`

### 95. `tganimnodeblendbydrogozflying_19` — TgAnimNodeBlendByDrogozFlying

- Object: `tganimnodeblendbydrogozflying_19` (index 19808)
- Target weights: [1.0, 0.0, 0.0, 0.0]
- Children:
  - `notflying` -> `ik` (index 19783, weight 1.0000000)
  - `flying` -> `ik` (index 19784, weight 0.0000000)
  - `transitiontonotflying` -> `None` (index 0, weight 0.0000000)
  - `transitiontoflying` -> `None` (index 0, weight 0.0000000)

### 96. `ik` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_14` (index 19783)
- Children:
  - `input` -> `tganimnodefittoduration_2` (index 19822, weight 1.0000000)

### 97. `ik` — TgAnimNodeAimOffset

- Object: `tganimnodeaimoffset_15` (index 19784)
- Children:
  - `input` -> `tganimnodefittoduration_2` (index 19822, weight 1.0000000)

### 98. `tganimnodefittoduration_2` — TgAnimNodeFitToDuration

- Object: `tganimnodefittoduration_2` (index 19822)
- Children:
  - `input` -> `tganimnodesequence_53` (index 19855, weight 1.0000000)

### 99. `tganimnodesequence_53` — TgAnimNodeSequence

- Object: `tganimnodesequence_53` (index 19855)
- Sequence: `reload`
- Rate: 1.7333330

### 100. `tganimblendbyemote_8` — tganimblendbyemote

- Object: `tganimblendbyemote_8` (index 19736)
- Target weights: [1.0, 0.0, 0.0, 0.0, 0.0, 0.0]
- Children:
  - `default` -> `emote` (index 19812, weight 1.0000000)
  - `loop` -> `emote` (index 19813, weight 0.0000000)
  - `roaming` -> `emote` (index 19813, weight 0.0000000)
  - `roaming+intro` -> `tganimsequencechain_16` (index 19959, weight 0.0000000)
  - `roaming+still` -> `emote_loop` (index 19753, weight 0.0000000)
  - `roaming+intro+still` -> `tganimsequencechain_17` (index 19960, weight 0.0000000)

### 101. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_76` (index 19812)
- Directional animations:
  - `emote` direction forward weight None

### 102. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_77` (index 19813)
- Directional animations:
  - `emote_loop` direction forward weight None

### 103. `tganimsequencechain_16` — tganimsequencechain

- Object: `tganimsequencechain_16` (index 19959)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `emote` (index 19814, weight 1.0000000)
  - `child2` -> `emote` (index 19815, weight 0.0000000)

### 104. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_79` (index 19814)
- Directional animations:
  - `emote_roaming_intro` direction forward weight None

### 105. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_80` (index 19815)
- Directional animations:
  - `emote_roaming_loop` direction forward weight None

### 106. `emote_loop` — tganimblendbyspeed

- Object: `tganimblendbyspeed_71` (index 19753)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `emote` (index 19816, weight 1.0000000)
  - `child2` -> `emote` (index 19817, weight 0.0000000)

### 107. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_81` (index 19816)
- Directional animations:
  - `emote_loop_still` direction forward weight None

### 108. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_82` (index 19817)
- Directional animations:
  - `emote_roaming_loop` direction forward weight None

### 109. `tganimsequencechain_17` — tganimsequencechain

- Object: `tganimsequencechain_17` (index 19960)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `emote` (index 19818, weight 1.0000000)
  - `child2` -> `emote_loop` (index 19754, weight 0.0000000)

### 110. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_83` (index 19818)
- Directional animations:
  - `emote_roaming_intro` direction forward weight None

### 111. `emote_loop` — tganimblendbyspeed

- Object: `tganimblendbyspeed_72` (index 19754)
- Target weights: [1.0, 0.0]
- Children:
  - `child1` -> `emote` (index 19819, weight 1.0000000)
  - `child2` -> `emote` (index 19820, weight 0.0000000)

### 112. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_84` (index 19819)
- Directional animations:
  - `emote_roaming_still` direction forward weight None

### 113. `emote` — TgAnimNodeEmoteSequence

- Object: `tganimnodeemotesequence_85` (index 19820)
- Directional animations:
  - `emote_roaming_loop` direction forward weight None
