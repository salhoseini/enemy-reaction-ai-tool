# Expectations: feature_Enemy_place_holder_prefab_1

## Task 1: Base enemy prefab

- There is exactly one base enemy prefab in the project, and it is a regular prefab that variants can be created from.
- The root game object has no mesh filter or renderer of its own.
- A child game object of the root holds all visuals: a Capsule mesh and a visor.
- The visor is on the forward (+Z) side of the capsule and is visually distinct from it, so the facing direction is clear.
- No visual game object has a collider.
- The root's pivot is at the feet: the bottom of the visual capsule is at local y = 0, and the capsule is 2 high with radius 0.5.

## Task 2: Physics and NavMesh movement

- The prefab root has a CapsuleCollider that matches the visual capsule: radius 0.5, height 2, center (0, 1, 0), not a trigger.
- The prefab root has a Rigidbody that is kinematic and doesn't use gravity.
- The prefab root has a NavMeshAgent for the Humanoid agent type (agent type ID 0) with radius 0.5, height 2 and base offset 0, so the enemy stands on the floor without sinking or falling through.
- Nothing except the NavMeshAgent changes the enemy's position: no root motion, no Rigidbody movement and no transform position writes.
- Obstacles in the NavMesh bake are walked around, and non-kinematic physics objects collide with the enemy.

## Task 3: Find a target and face it

- A component on the prefab root finds the nearest collider within a search radius and on a layer mask.
- Search radius, target layers and turn speed are editable in the Inspector, with tooltips and sensible limits.
- The default layer mask on the component and the prefab is the existing `Player` layer.
- The enemy's own colliders, on the root or its children, are never picked as the target.
- The enemy turns around the vertical axis only, at the configured speed, until it faces the target.
- The NavMeshAgent doesn't rotate the enemy at the same time as the component.
- Without a target the enemy does nothing and no errors are logged.

## Task 4: Move to the target and stop

- The enemy moves towards the found target using the NavMeshAgent only.
- The stopping distance is editable in the Inspector, on the base prefab and per variant.
- The enemy stops at the stopping distance from the target and keeps facing it.
- When the target moves further away, the enemy follows and stops at the same distance again.
- When the target is lost, or can't be reached, the enemy stops and no errors are logged.
- When the enemy is not on a NavMesh, no errors are logged by the component.

## Task 5: Keep the enemy out of the NavMesh bake

- Baking a NavMeshSurface while the enemy is in the scene leaves no hole at the enemy's position, with both render meshes and physics colliders as the bake geometry.
- The exclusion is set on the prefab root and applies to all its children and all agent types, so visuals replaced in a variant are excluded too.
- The exclusion is part of the prefab, so no setup per scene or per NavMeshSurface is needed.
- Other objects in the scene are still included in the bake.
