# Architecture

The Unity project is in `NPC_AI_Driven_Reaction_System`. The code of the tool is in `Assets/Upstairs Studio/Runtime`.

## Modules

| Module | Purpose |
| --- | --- |
| [Enemy](enemy.md) | The base enemy prefab and the components that drive it. |

## Overview

```mermaid
graph LR
    subgraph Enemy
        EnemyMovement --> EnemyTargeting
    end
    EnemyMovement --> NavMeshAgent
    EnemyMovement --> NavMesh[Unity NavMesh]
    EnemyTargeting --> Physics[Unity Physics]
    EnemyTargeting --> NavMeshAgent[Unity NavMeshAgent]
```
