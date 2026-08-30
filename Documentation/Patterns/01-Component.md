# 01 — Component Pattern

## Problem

A common early Unity design places every responsibility inside one large `MonoBehaviour`.

A single actor script may handle input, movement, health, damage, visual feedback, audio and UI.

This becomes difficult to test, reuse and maintain as behaviour grows.

## Pattern Solution

The Component pattern favors composing an object from small objects with focused responsibilities.

The demo actor is composed from:

- `Rigidbody`
- `ActorMovement`
- `ActorHealth`
- `ActorDamageVisual`
- `ActorHealthResetInput`

The damage area has its own `DamageZone` component.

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

## Pure C# Logic

`Health` is a plain C# class and owns:

- Maximum health
- Current health
- Damage rules
- Restore behaviour
- Health normalization

## Error Handling

- Invalid maximum health throws `ArgumentOutOfRangeException`
- Negative damage throws `ArgumentOutOfRangeException`
- `ActorMovement` requires `Rigidbody`
- `ActorDamageVisual` requires `ActorHealth` and `Renderer`
- `ActorHealthResetInput` requires `ActorHealth`
- `DamageZone` requires a trigger `Collider`
- `ComponentDemoHud` requires an `ActorHealth` reference

## Tests

### EditMode

Tests cover valid construction, invalid health, normal damage, lethal damage, overkill, zero damage, negative damage and restore behaviour.

### PlayMode

Tests verify component initialization, required `Rigidbody`, damage visual changes and trigger-based damage.

## Why No Observer Yet?

`ActorDamageVisual` reads `ActorHealth` directly.

This is intentional so the Component pattern stays isolated. The Observer module will revisit this communication later.

## When to Use

Use components for meaningful independent capabilities such as movement, health, interaction, weapons and visual feedback.

## When Not to Use

Do not split every tiny line of code into a separate `MonoBehaviour`. A component should represent a meaningful responsibility.

## Related Patterns

- Observer
- State
- Strategy
- Decorator
- Dependency Injection
