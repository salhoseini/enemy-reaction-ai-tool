# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project status

This project aims to create and manage an AI Unity Editor tool. The tool is used to hand off the AI behavior of the Enemy to an LLM AI instead of scripting code.

## Project description

The idea is not just let AI do the game combat in runtime.
The idea at a high level is this:
1- This is an editor tool.
2- The editor tool spawns the "Room" that the enemy NPC will spawn in.
3- Based on the NPCs position in the world, the tool creates a json file representing the NPC positional data and its relation too all the objects in the room (Desk, Trash can, column, door, window, etc.) and their transform data (position, rotation, scale, bounding box, etc.)
4- The json file is sent to the LLM (whether local or external but most likely local)
5- Based on the json data, the LLM returns another json file that contains all the ways the enemy NPC can use the objects in the room as cover/escape locations in response to the player entering the room.
6- this data is then stored in an ScriptableObject.
7- On runtime, when the player enters the room, the Enemy NPC uses the json file to respond to the player

I am aiming to create a product that other developers can download and use

## Workflow


Scan the room. Iterate all objects tagged/layered as "interactable geometry" (desk, column, trash can, etc.), pull transform + bounding box (Renderer.bounds or a Collider).
Generate candidate cover points around each object. For each obstacle, sample points around its perimeter (e.g., every 45–90° around the bounding box edge, offset outward by the NPC's capsule radius). This is standard practice — same idea used in Killzone-style cover systems.
Validate each candidate point:
Is it on the NavMesh (NavMesh.SamplePosition)?
Raycast from the point toward a representative set of "player entry positions" (usually the door(s)) — does the obstacle actually occlude line-of-sight? If yes → it's real cover.
Raycast to check the point isn't inside another object or outside room bounds.
Score/tag each surviving point with objective data your code can compute: distance to nearest door, exposure angle, cover height (full/partial — e.g., raycast at knee-height vs. head-height to see what's blocked), distance to other cover points (for chaining/flanking).

Output of this stage: a clean list of validated, numbered candidate points, each with factual metadata. No LLM involved yet — this is the part that has to be bulletproof, so it's 100% deterministic code.

json
{
  "room_id": "office_01",
  "entry_points": [{"id": "door_A", "position": [0,0,5]}],
  "cover_candidates": [
    {
      "id": "cover_01",
      "position": [2.1, 0, 3.4],
      "anchor_object": "Desk_03",
      "cover_type": "partial_low",
      "blocks_los_from": ["door_A"],
      "exposure_angle_deg": 40,
      "distance_to_door_A": 4.2,
      "nearby_cover": ["cover_02", "cover_05"]
    },
    {
      "id": "cover_02",
      "position": [-1.5, 0, 2.0],
      "anchor_object": "Column_01",
      "cover_type": "full",
      "blocks_los_from": ["door_A"],
      "exposure_angle_deg": 10,
      "distance_to_door_A": 3.1,
      "nearby_cover": ["cover_01"]
    }
  ]
}
Stage 2 — Build the LLM request

Send the candidate list (not raw scene geometry) plus whatever design intent you want it to reason about — enemy personality/archetype, difficulty, room "mood."

json
{
  "npc_archetype": "aggressive_flanker",
  "room_summary": "small office, one entry door, moderate cover density",
  "cover_candidates": [ /* the validated list above, ids only need enough context */ ]
}

Prompt instructs the LLM explicitly: "You may only reference cover_ids from the provided list. Do not invent positions. Return a prioritized tactical sequence." This constraint is the whole trick — it turns a geometry problem (bad for LLMs) into a selection/reasoning problem (good for LLMs).

Stage 3 — LLM response
json
{
  "tactic_name": "flank_and_suppress",
  "sequence": [
    {"step": 1, "cover_id": "cover_02", "reason": "full cover, close to entry, ambush position"},
    {"step": 2, "cover_id": "cover_01", "reason": "partial cover, lateral movement to flank player"}
  ],
  "fallback_cover_id": "cover_02",
  "notes": "Prioritizes aggressive repositioning over camping."
}
Stage 4 — Validation pass (critical, and cheap since it's just lookups)

Before anything touches a ScriptableObject:

Every cover_id referenced must exist in the original candidate list (reject/regenerate if not — pure string matching, no re-raycasting needed since you already validated these points in Stage 1).
Schema check (required fields present, correct types).
Optional: sanity thresholds (e.g., reject a sequence where every step is the same point, or flag if fallback_cover_id is missing).

Since the LLM can only reference IDs from an already-geometrically-validated set, this validation is trivial and fast — you're not re-doing physics, just checking references resolve. This is the payoff of the "LLM selects, doesn't invent" constraint.

Stage 5 — Bake to ScriptableObject

Store the resolved tactic (with full position data pulled back from the candidate list by ID) so runtime never needs the LLM, the JSON, or any inference at all — just data lookups.

Stage 6 — Runtime

Enemy's behavior tree/state machine reads the ScriptableObject like any other designer-authored data: "on player-enters-room, execute tactic sequence." Completely deterministic, testable, no dependency on network/model availability at play time.
