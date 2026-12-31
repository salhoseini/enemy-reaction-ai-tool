# Enemy

The base template for enemies: `Assets/Upstairs Studio/Runtime/Prefabs/Enemy.prefab`. Create prefab variants from it for other enemies.

## Prefab

```mermaid
graph TD
    Enemy["Enemy (root, pivot at the feet)<br/>CapsuleCollider, kinematic Rigidbody, NavMeshAgent,<br/>EnemyTargeting"]
    Enemy --> Visuals
    Visuals --> Body["Body (capsule mesh)"]
    Visuals --> Visor["Visor (shows forward, +Z)"]
```

- The root holds all gameplay components. `Visuals` holds only meshes, so a variant can replace them without touching the root.
- Only the `NavMeshAgent` changes the position. The Rigidbody is kinematic, so other physics objects collide with the enemy without moving it.

## Components

```mermaid
classDiagram
    class EnemyTargeting {
        +Collider Target
        -float searchRadius
        -LayerMask targetLayers
        -float turnSpeed
    }
    EnemyTargeting --> NavMeshAgent : turns off its rotation
```

- **EnemyTargeting** finds the nearest non-trigger collider on `targetLayers` within `searchRadius`, ignoring the enemy's own colliders, and turns the enemy to face it around the vertical axis. `Target` is null when nothing is in range.
