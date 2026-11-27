# 01 — Component Pattern

**P01 historical demo.** This page describes the original implementation. The course target is to disable one ability on a 2D Web platformer actor and show that the others still work. [Pattern catalog](../MasterRoadmap.md#subject-01) · [Module status](../ModuleStatus.md)

## Problem

A common early Unity design places every responsibility inside one large `MonoBehaviour`.

A single actor script may handle input, movement, health, damage, visual feedback, audio and UI.

As the object grows, unrelated responsibilities become coupled. A small change to movement can affect a class that also owns health and presentation, while testing one behaviour may require setting up everything else.

## Naive Solution

A naive implementation might place all actor behaviour in one script:

```text
PlayerController
├── Read input
├── Move Rigidbody
├── Store current health
├── Apply damage
├── Restore health
├── Change renderer color
├── Update HUD
└── Handle reset input
```

This initially appears convenient because all behaviour is in one place.

The problems become clearer as the actor grows:

- The class has many reasons to change.
- Movement cannot be reused independently from health.
- Visual feedback is tightly coupled to game rules.
- Tests require unrelated setup.
- Removing one capability can require modifying the entire controller.
- Multiple developers working on different actor capabilities would frequently touch the same file.

## Pattern Solution

The Component pattern favors composing an object from small objects with focused responsibilities.

The demo actor is composed from:

- `Rigidbody`
- `ActorMovement`
- `ActorHealth`
- `ActorDamageVisual`
- `ActorHealthResetInput`

The damage area has its own `DamageZone` component.

No single script owns every behaviour.

## Demo

Run:

`Unity Design Patterns > Build Demos > 01 - Component Pattern`

The builder creates:

`Assets/_Project/Demos/Scenes/P01_Component/ComponentDemo.unity`

### Controls

- `W`, `A`, `S`, `D` — Move the actor
- `R` — Restore health to maximum

### Behaviour

A Capsule represents the actor.

A red Cube trigger represents the damage zone.

Each time the actor enters the red zone, it loses 25 health.

The actor color moves from green toward red as health decreases.

The HUD displays health and controls.

## Structure

```text
Demo Actor
├── Transform
├── CapsuleCollider
├── MeshRenderer
├── Rigidbody
├── ActorMovement
├── ActorHealth
├── ActorDamageVisual
└── ActorHealthResetInput

Damage Zone
├── Transform
├── BoxCollider (Trigger)
├── MeshRenderer
└── DamageZone

Demo HUD
└── ComponentDemoHud
```

The pure C# health model sits behind the Unity-facing `ActorHealth` component:

```text
ActorHealth (MonoBehaviour)
        ↓
Health (pure C#)
```

## How It Works

### 1. Movement is isolated

`ActorMovement` reads WASD input and changes only the actor's `Rigidbody` velocity.

It does not know how health, damage or visual feedback work.

### 2. Health rules are isolated

`ActorHealth` exposes Unity-facing health behaviour while delegating the actual health rules to the pure C# `Health` class.

`Health` owns:

- Maximum health
- Current health
- Damage rules
- Restore behaviour
- Normalized health

### 3. Damage generation is isolated

`DamageZone` does not own an actor's health.

When another collider enters the trigger, it checks whether that object has an `ActorHealth` component.

If it does, the zone applies damage.

If it does not, nothing exceptional has happened; the object simply is not damageable.

### 4. Visual feedback is isolated

`ActorDamageVisual` owns only the actor's color feedback.

It reads normalized health and updates the renderer with a `MaterialPropertyBlock`.

For this module it checks the current health value directly so Observer is not introduced before its own dedicated module.

### 5. Demo reset input is isolated

`ActorHealthResetInput` handles only the `R` key and delegates restoration to `ActorHealth`.

### 6. HUD presentation is isolated

`ComponentDemoHud` displays instructions and current health.

It does not modify movement or health rules.

The result is one GameObject composed from multiple focused capabilities rather than one monolithic controller.

## Pure C# Logic

`Health` is a plain C# class.

It does not inherit from `MonoBehaviour` and does not depend on Unity APIs.

This keeps the core rules fast and deterministic to test.

## Error Handling

### Pure C# contract validation

`Health` rejects:

- Maximum health less than or equal to zero
- Negative damage

These are API contract violations and throw `ArgumentOutOfRangeException`.

### Unity component validation

- `ActorMovement` requires `Rigidbody`.
- `ActorDamageVisual` requires `ActorHealth` and `Renderer`.
- `ActorHealthResetInput` requires `ActorHealth`.
- `DamageZone` requires a `Collider`.
- `ComponentDemoHud` requires an `ActorHealth` reference.

`DamageZone` also validates that its collider is configured as a trigger.

If the collider is not a trigger, the component emits a contextual error and disables itself instead of repeatedly failing during gameplay.

`ActorHealth` validates its serialized maximum health during initialization. An invalid value produces a contextual error and disables the component.

## Tests

### EditMode

Tests verify:

- Valid construction
- Zero maximum health is rejected
- Negative maximum health is rejected
- Normal damage
- Exact lethal damage
- Overkill damage clamps to zero
- Zero damage
- Negative damage is rejected
- Restore after damage
- Restore while already full

### PlayMode

Tests verify:

- `ActorHealth` initializes correctly on a `GameObject`.
- `ActorMovement` receives its required `Rigidbody`.
- Damage changes visual state.
- Entering a valid damage trigger reduces health.
- Invalid `ActorHealth` serialized configuration logs an error and disables the component.
- A `DamageZone` whose collider is not a trigger logs an error and disables itself.

## Why No Observer Yet?

`ActorDamageVisual` currently checks the health value and refreshes when it changes.

This is intentional.

Using events here would introduce Observer before its dedicated module and make the Component example less isolated.

The Observer module will revisit this communication explicitly.

## When to Use

Component-style composition is useful when an object has meaningful independent capabilities such as:

- Movement
- Health
- Interaction
- Weapons
- Inventory
- Visual feedback

It is especially natural in Unity because `GameObject` behaviour is already built around components.

## When Not to Use

Do not split every tiny line of code into a separate `MonoBehaviour`.

A component should represent a meaningful responsibility.

Too many microscopic components can make behaviour harder to trace than a small cohesive class.

## Related Patterns

- Observer
- State
- Strategy
- Decorator
- Dependency Injection
