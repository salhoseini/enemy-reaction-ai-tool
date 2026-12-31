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

## Expected Behaviour

- There is one base enemy prefab in the project, and prefab variants can be created from it with different visuals and settings.
- In the scene, the enemy appears as a capsule with a visor, and the visor makes it clear which way it is facing. The visuals are a child of the main game object.
- In Play mode, in a scene with a floor and a baked NavMesh, the enemy stays on the floor and does not fall through it.
- When an object with a collider on the target layer is within the search radius, the enemy finds it, turns to face it and moves towards it.
- The enemy goes around obstacles that are part of the NavMesh bake and does not pass through them. Other physics objects collide with it.
- The enemy stops at the configured distance from the target and keeps facing it. If the target moves away, the enemy follows and stops at the same distance again.
- The search radius, target layers, turn speed and stopping distance can be changed in the Inspector, on the base prefab or per variant.
- With no target in range, the enemy stands still and the Console shows no errors.
