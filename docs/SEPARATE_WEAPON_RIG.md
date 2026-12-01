# Separate Drogoz weapon rig

## Current source status

- Character rig: 254 bones.
- Weapon rig: 30 bones.
- Character actions: 74.
- Weapon actions: none. SourceIO imports one empty action.
- The weapon can follow the hand, but recoil and internal weapon motion must be authored or procedural.

## Blender preview

Open:

`ExtractedPaladins/drogoz_separate_weapon_preview.blend`

It contains both rigs. The weapon armature is parented to `r_wep_root_bn`.

1. Select `skl_pc_drogoz_skin00a_3p`.
2. Open the Action Editor.
3. Choose a character action.
4. Press Space. The weapon follows the hand.
5. To author weapon motion, select `Drogoz_Weapon_ARM`.
6. Create a new action and keyframe its bones.

Both armatures can play their own actions at the same time.

## Unity files

- Weapon prefab: `DrogozSurvivorUnityProject/Assets/DrogozAssets/mdlDrogozWeapon.prefab`
- Attachment component: `Components/DrogozSeparateWeaponRig.cs`

The component:

- Finds `r_wep_root_bn`.
- Instantiates the weapon prefab under the hand.
- Cancels the FBX armature root rotation.
- Restores the Paladins weapon source scale.
- Disables the baked `DrogozWeaponMain` and `DrogozWeaponGlass` renderers to avoid two weapons.
- Can synchronize weapon clips with character states.

## Unity editor preview

1. Open `DrogozSurvivorUnityProject`.
2. Create an empty test scene.
3. Place `mdlDrogoz.prefab` in the scene.
4. Add `DrogozSeparateWeaponRig` to the model root.
5. Assign `mdlDrogozWeapon.prefab` to `weaponPrefab`.
6. Keep `sourceScale` at `0.3202380755`.
7. Enter Play Mode.
8. Use the Animator window to test Idle, Run, Jump, and BoosterFlight.

## Weapon animation mapping

The source weapon has no clips. Create clips such as:

- `WeaponFire`
- `WeaponReload`
- `WeaponIdle`

Then set:

```text
syncedCharacterStates:
Fire
Shoot
Reload

syncedWeaponClips:
WeaponFire
WeaponFire
WeaponReload
```

For manual triggers, call:

```csharp
GetComponent<DrogozSeparateWeaponRig>().PlayWeaponClip("WeaponFire");
```

## Export rule

Do not export both armatures in one FBX. Blender and Unity can disagree about bone names and root transforms.

Use:

- Character-only FBX for the body.
- Separate weapon FBX for the weapon.
- Runtime or editor attachment through `r_wep_root_bn`.
