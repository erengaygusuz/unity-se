# 05 — State Pattern

**P05 historical demo.** This page describes the original implementation. The course target is to demonstrate valid transitions between patrol, chase and attack in a 3D desktop stealth demo. [Pattern catalog](../MasterRoadmap.md#subject-01) · [Module status](../ModuleStatus.md)

## Problem

An enemy often behaves differently depending on its current mode.

A security drone may:

- Wait in an idle state.
- Patrol between waypoints.
- Chase a detected target.
- Attack a nearby target.

A naive controller commonly puts all of these behaviours and transitions into one large `Update` method.

As the number of states grows, the controller becomes difficult to read, test and extend.

## Naive Solution

A tightly coupled controller might contain logic like:

```text
Update()
├── if attacking ...
├── else if chasing ...
├── else if patrolling ...
├── else if idle ...
├── movement
├── attack cooldown
├── effects
├── state transition conditions
└── state-specific setup and cleanup
```

This causes several problems:

- State-specific rules are mixed together.
- Enter and exit behaviour becomes implicit.
- Adding a state requires editing a large conditional block.
- Invalid transitions are harder to reason about.
- Core state rules become difficult to test without a scene.

## Pattern Solution

The State pattern represents each behaviour mode as an object behind a shared contract.

This module uses:

- `IEnemyState`
- `IdleState`
- `PatrolState`
- `ChaseState`
- `AttackState`
- `EnemyStateMachine`

The state machine owns the currently active state.

Each state decides whether the current input requires a transition.

Unity presentation and movement remain outside the pure C# state objects.

## Demo

Run:

`Unity Design Patterns > Build Demos > 05 - State Pattern`

The builder creates:

`Assets/_Project/Demos/Scenes/P05_State/StateDemo.unity`

### Controls

- `WASD` — Move the player target
- `R` — Reset player and drone

### Behaviour

The drone begins in `Idle`.

After a short delay it enters `Patrol` and moves between visible waypoints.

Moving the player into detection range causes:

`Patrol -> Chase`

Moving closer causes:

`Chase -> Attack`

Moving away causes the drone to fall back through the appropriate states.

State changes are visible through:

- Drone body color
- Point light color and pulse
- Chase trail
- Attack particle burst
- HUD state text
- Patrol `LineRenderer`

The Scene view also shows detection and attack ranges through Gizmos.

## Structure

Pure C#:

```text
EnemyStateMachine
        |
        v
   IEnemyState
   /   |    |    \
Idle Patrol Chase Attack

EnemyStateInput
├── HasTarget
├── DistanceToTarget
├── DetectionRange
├── AttackRange
└── PatrolAvailable
```

Unity layer:

```text
StateEnemyController
├── EnemyStateMachine
├── CharacterController
├── target distance
├── patrol movement
├── chase movement
└── attack timing

StateEnemyVisuals
├── AnimationCurve hover
├── Light
├── TrailRenderer
└── ParticleSystem

PatrolRoute
├── waypoints
├── LineRenderer
└── Gizmos

StateDemoPlayerController
├── Input System
└── CharacterController
```

## How It Works

### 1. State objects own transition rules

Each state receives an `EnemyStateInput`.

For example, `ChaseState` can transition to:

- `Attack` when the target enters attack range.
- `Patrol` when the target leaves detection range.

The state does not move Transforms or play effects.

### 2. The state machine owns lifecycle

`EnemyStateMachine`:

1. Calls `Exit` on the previous state.
2. Changes `CurrentState`.
3. Calls `Enter` on the new state.

Changing to the already active state is treated as a no-op.

### 3. Unity controller applies behaviour

`StateEnemyController` converts scene information into `EnemyStateInput`.

After the pure state machine has evaluated transitions, the controller performs the Unity behaviour appropriate to the current state.

Movement is applied through `CharacterController.Move` rather than directly assigning `Transform.position`. This allows the player and drone to respect the arena's colliders while keeping physics concerns outside the pure C# state objects.

This keeps pattern logic separate from engine presentation.

### 4. Visuals react to the active state

`StateEnemyVisuals` maps state to presentation:

- Idle: blue
- Patrol: green
- Chase: amber with TrailRenderer
- Attack: red with ParticleSystem bursts

An `AnimationCurve` creates a continuous hovering and light pulse effect.

### 5. Patrol route is visible

`PatrolRoute` stores waypoint Transforms and uses a `LineRenderer` to make the patrol loop visible in Game view.

Gizmos provide additional editor-only spatial information.

## Pure C# Logic

The core State implementation has no dependency on Unity.

These types are pure C#:

- `EnemyStateId`
- `EnemyStateInput`
- `IEnemyState`
- `EnemyStateMachine`
- `IdleState`
- `PatrolState`
- `ChaseState`
- `AttackState`

This allows transition behaviour, lifecycle and invalid input to be tested with fast EditMode tests.

Unity-specific systems are contained in controller and presentation classes.

## Unity Feature Coverage

This demo intentionally differs from the previous modules.

It introduces several built-in Unity capabilities:

- `LineRenderer` for patrol visualization
- `TrailRenderer` for chase feedback
- `ParticleSystem` for attack feedback
- `Light` for state feedback
- `AnimationCurve` for hover and pulse animation
- Gizmos for detection and attack ranges
- Input System for player movement
- `CharacterController` for collision-aware movement
- Colliders for arena boundaries

No extra package is required for this module.

These features are used because they make state changes spatially and visually obvious, not merely for spectacle.

## Error Handling

### EnemyStateMachine

Rejects:

- Null state collections
- Null entries
- Duplicate state ids
- Missing initial state
- Negative delta time
- Transition requests to unregistered states

### IdleState

Rejects negative idle duration.

### StateEnemyController

A controller cannot operate without:

- A target
- A patrol route
- State visuals
- Valid detection and attack ranges

Invalid Unity configuration logs a contextual error and disables the component.

### PatrolRoute

Requires:

- At least two waypoints
- No missing waypoint entries
- A `LineRenderer`

Invalid configuration logs a contextual error and disables the component.

## Tests

### EditMode

Tests verify:

- Initial state entry
- Null state collection
- Null state entries
- Duplicate ids
- Missing initial state
- Enter and exit lifecycle
- Same-state no-op
- Unknown state
- Negative delta time
- Idle to Patrol
- Idle to Chase
- Idle to Attack
- Patrol to Chase
- Chase to Attack
- Chase to Patrol
- Attack to Chase
- Invalid idle duration

### PlayMode

Tests verify:

- Detection changes the drone to Chase
- Attack range changes the drone to Attack
- Chase enables TrailRenderer emission
- Attack visual emits particles
- Reset restores Idle and initial position
- Player movement is blocked by arena walls
- Chase movement is blocked by arena walls
- Missing target logs an error and disables the controller
- Invalid patrol route logs an error and disables itself

## Why Not Use Animator as the State Machine?

Unity Animator can represent animation states, but this module demonstrates a gameplay State pattern.

Gameplay state should not be forced into Animator simply because Animator also contains a state machine.

The gameplay state decides what the drone is doing.

Animator can later become a presentation consumer of that gameplay state in a more animation-heavy example.

Keeping these responsibilities separate avoids coupling gameplay rules to animation assets.

## When to Use

State is useful when:

- One object has several distinct behaviour modes.
- Behaviour changes substantially with current mode.
- State transitions have clear rules.
- Enter and exit behaviour matters.
- Large conditional blocks are becoming difficult to maintain.

Common Unity examples include:

- Enemy AI
- Character locomotion
- Game flow
- Weapons
- Doors and interactables
- Boss phases
- UI screens

## When Not to Use

Avoid State when:

- There are only one or two trivial boolean conditions.
- Behaviour differences are tiny.
- A simple conditional remains clearer.
- The state graph becomes so large that a different hierarchical or data-driven architecture is needed.

Do not create state classes only to replace every `if` statement.

## Related Patterns

- Strategy
- Command
- Observer
- Event Bus
- State Machine
- Flyweight
- Type Object
