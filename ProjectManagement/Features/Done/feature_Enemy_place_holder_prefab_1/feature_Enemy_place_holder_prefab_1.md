---
description: |-
  We want to create our Unity game object prefab that will be the base template for other enemy prefab variants.
  This enemy prefab has a visual representation with a Capsule mesh and a visor to show which direction its facing.
  The visual part of the game object is a child of the main game object.
  We need to scaffolding for the enemy game object to be able to:
  1- Not fall through the floor.
  2- Move on NavMesh.
  3- Collide with obstacle objects.
  4- Find a target and rotate to face it
  5- Move towards the object and stop at X distance from the object.
approved: true
---

## Tasks

- Create the base enemy prefab. The root game object holds the gameplay components and has no mesh of its own. A child game object holds the visuals: a Capsule mesh and a visor on its forward (+Z) side that shows the facing direction. The visuals have no colliders, and the root's pivot is at the feet, so variants can replace the visuals without touching the root.
- Add physics and NavMesh movement to the prefab root: a capsule collider and a kinematic Rigidbody that match the size of the visual capsule, and a NavMeshAgent for the existing Humanoid agent type (radius 0.5, height 2). The enemy stands on the floor without sinking or falling through, moves only on the NavMesh, and is solid to obstacle objects. Movement goes through the NavMeshAgent only, so that it and the physics don't fight over the position.
- Add a component to the prefab that finds a target and rotates the enemy to face it. It picks the nearest collider within a configurable search radius and on a configurable layer mask (default: the existing `Player` layer), and ignores the enemy's own colliders. The enemy turns around the vertical axis only, at a configurable speed. Without a target it does nothing and logs no errors.
- Add movement towards the found target, using the NavMeshAgent. The stopping distance (the X in the description) is editable in the Inspector. The enemy stops at that distance, keeps facing the target, and follows again when the target moves further away. If the target is lost or can't be reached, it stops without errors.
- Keep the enemy out of the NavMesh bake. When the enemy is in the scene while a NavMesh surface is baked, it currently leaves a hole in the NavMesh where there is no obstacle. The enemy and all its children, including visuals replaced in a variant, must be ignored by the bake.

## Expected Behaviour

- There is one base enemy prefab in the project, and prefab variants can be created from it with different visuals and settings.
- In the scene, the enemy appears as a capsule with a visor, and the visor makes it clear which way it is facing. The visuals are a child of the main game object.
- In Play mode, in a scene with a floor and a baked NavMesh, the enemy stays on the floor and does not fall through it.
- When an object with a collider on the target layer is within the search radius, the enemy finds it, turns to face it and moves towards it.
- The enemy goes around obstacles that are part of the NavMesh bake and does not pass through them. Other physics objects collide with it.
- The enemy stops at the configured distance from the target and keeps facing it. If the target moves away, the enemy follows and stops at the same distance again.
- The search radius, target layers, turn speed and stopping distance can be changed in the Inspector, on the base prefab or per variant.
- With no target in range, the enemy stands still and the Console shows no errors.

## How to Test

For this rework, only the build and code reviews were done. No NavMesh was baked and nothing was run in Play mode.

To check that the enemy no longer makes a hole in the NavMesh:

1. Open `Assets/Upstairs Studio/Examples/DemoScene.unity`. Its saved NavMesh was baked before the fix, so it can still show the old hole.
2. Select the game object with the `NavMeshSurface` (named `GameObject`) and press **Bake** with the enemy in the scene. There is no hole under the enemy, and the holes around the `Obs` cubes are still there. The `Capsule` target still makes its own hole, because it isn't an enemy.
3. Move the enemy, set **Use Geometry** on the `NavMeshSurface` to **Physics Colliders** and bake again. There is still no hole under the enemy. Set it back to **Render Meshes** afterwards.
4. Bake once more, then save and commit the scene and its NavMesh.

To check the whole feature:

1. Create a new scene with a Plane as the floor and a few Cubes on it as obstacles. Add an empty game object with a `NavMeshSurface` component and press **Bake**. The blue NavMesh covers the floor, with holes around the cubes.
2. Drag `Assets/Upstairs Studio/Runtime/Prefabs/Enemy.prefab` onto the floor. You should see a red capsule standing on the floor, with a dark visor on its forward (blue arrow) side. The meshes are under the `Visuals` child.
3. Press Play without a target. The enemy stands still, stays on the floor, and the Console shows no errors.
4. Stop, then add a Capsule on the floor, about 8 m from the enemy and behind an obstacle. Set its layer to `Player`. Add it after the bake, so that it makes no hole in the NavMesh.
5. Press Play. The enemy turns to the capsule, walks around the obstacle and stops 2 m from the capsule's center (it also stops at 2 m if an obstacle is still in between).
6. In the Scene view, move the capsule around. The enemy keeps facing it, follows when it is more than 2 m away, and stops at 2 m again.
7. Move the capsule more than 10 m away, or delete it. The enemy stops, without errors.
8. Move the capsule to a separate floor that isn't connected on the NavMesh, within 10 m. The enemy faces it but doesn't move, without errors.
9. Place a Cube with a Rigidbody in the enemy's way after baking. The enemy pushes it instead of passing through it.
10. Right-click the prefab and choose **Create > Prefab Variant**. In the variant, change the search radius, target layers and turn speed on `EnemyTargeting`, the stopping distance on `EnemyMovement`, and the meshes under `Visuals`. The changes apply only to the variant.

If you test in `DemoScene` or with `Room1`: the `NPC` capsule in `Room1` is on the `Player` layer, so the enemy treats it as a target.

## Should Fix

- `NPC_AI_Driven_Reaction_System/Assets/Upstairs Studio/Runtime/Scripts/EnemyMovement.cs:47`: if the target is lost while the enemy crosses an off-mesh link, its path is reset halfway. Check `isOnOffMeshLink` before checking for a missing target.
- `NPC_AI_Driven_Reaction_System/Assets/Upstairs Studio/Runtime/Scripts/EnemyMovement.cs:16`: the tooltip, and `Docs/architecture/enemy.md`, say the stopping distance is measured from the center of the target. It is measured from the bottom center of the target's bounds to the enemy's feet.
- `NPC_AI_Driven_Reaction_System/Assets/Upstairs Studio/Runtime/Scripts/EnemyTargeting.cs:80`: the nearest target is measured to the bounding box of a collider, not to its surface, so a rotated or long collider can win from a nearer one. Use `Collider.ClosestPoint` where it is supported.
- `NPC_AI_Driven_Reaction_System/Assets/Upstairs Studio/Runtime/Scripts/EnemyTargeting.cs:31`: the `Player` default is only set when the component is added in the Inspector. With `AddComponent` from code, or in a project without a `Player` layer, the mask is empty and no target is found. Mention this in the tooltip or in `Docs/architecture/enemy.md`.
- `NPC_AI_Driven_Reaction_System/Assets/Upstairs Studio/Examples/DemoScene.unity:369`: the saved NavMesh was baked before the enemy was excluded from bakes. Bake it again and commit the result.
- `Docs/architecture/enemy.md:17`: mention the two cases in which a variant's visuals are still baked: the enemy root is on a layer that the surface excludes while the visuals are on an included one, or the visuals have a `NavMeshModifier` of their own.
- `Docs/architecture/enemy.md:17`: mention that the prefab needs the `com.unity.ai.navigation` package. Without it, the `NavMeshModifier` is a missing script and the hole returns.
