# Enemy

The base template for enemies: `Assets/Upstairs Studio/Runtime/Prefabs/Enemy.prefab`. Create prefab variants from it for other enemies.

## Prefab

```mermaid
graph TD
    Enemy["Enemy (root, pivot at the feet)<br/>CapsuleCollider, kinematic Rigidbody, NavMeshAgent,<br/>EnemyTargeting, EnemyMovement, NavMeshModifier"]
    Enemy --> Visuals
    Visuals --> Body["Body (capsule mesh)"]
    Visuals --> Visor["Visor (shows forward, +Z)"]
```

- The root holds all gameplay components. `Visuals` holds only meshes, so a variant can replace them without touching the root.
- Only the `NavMeshAgent` changes the position. The Rigidbody is kinematic, so other physics objects collide with the enemy without moving it.
- The `NavMeshModifier` removes the enemy and all its children from NavMesh bakes. Without it, the meshes under `Visuals` leave a hole in the NavMesh, because a `NavMeshSurface` only ignores the geometry on the same game object as the `NavMeshAgent`.

## Components

```mermaid
classDiagram
    class EnemyTargeting {
        +Collider Target
        -float searchRadius
        -LayerMask targetLayers
        -float turnSpeed
    }
    class EnemyMovement {
        -float stoppingDistance
    }
    EnemyTargeting --> NavMeshAgent : turns off its rotation
    EnemyMovement --> EnemyTargeting : reads Target
    EnemyMovement --> NavMeshAgent : sets path and stopping distance
```

- **EnemyTargeting** finds the nearest non-trigger collider on `targetLayers` within `searchRadius`, ignoring the enemy's own colliders, and turns the enemy to face it around the vertical axis. `Target` is null when nothing is in range.
- **EnemyMovement** sends the `NavMeshAgent` to `Target` and stops at `stoppingDistance` from its center, measured in a straight line, also when an obstacle is in between. The path is refreshed five times per second, so the enemy follows a moving target. Without a target, or without a complete path to it, the enemy stops. It overrides the agent's own stopping distance.
