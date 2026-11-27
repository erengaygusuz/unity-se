# 02 — Singleton Pattern

**P02 historical demo.** This page describes the original implementation. The course target is to keep one game clock across scene reloads in a 3D desktop racing demo and reject duplicate clocks. [Pattern catalog](../MasterRoadmap.md#subject-01) · [Module status](../ModuleStatus.md)

## Problem

Some systems represent a concept that should have exactly one active instance and must be reachable from many unrelated parts of an application.

Examples can include a global clock, application configuration, a platform bridge or a process-wide service.

Without a clear ownership rule, multiple copies may be created accidentally and unrelated consumers may disagree about which instance is authoritative.

## Naive Solution

One naive approach is to let every consumer own or search for its own clock:

```text
Rotating Cube
└── Local timer

Pulsing Sphere
└── Local timer

HUD
└── Find GameClock in scene
```

This creates several problems:

- Separate timers can drift or be reset independently.
- Consumers may repeatedly search the scene.
- There is no explicit rule guaranteeing one authoritative clock.
- Duplicate global systems can silently coexist.
- Object ownership becomes unclear.

Another naive approach is to place unrelated global values in arbitrary static fields. That provides global access but does not provide clear lifetime or duplicate-instance rules for Unity objects.

## Pattern Solution

The Singleton pattern provides:

1. A single authoritative instance.
2. A globally accessible access point.
3. A rule that prevents additional active instances.

The demo uses:

`GameClock.Instance`

as the single global Unity clock.

The first valid `GameClock` becomes the singleton instance.

A duplicate `GameClock` reports a configuration error and destroys itself.

## Demo

Run:

`Unity Design Patterns > Build Demos > 02 - Singleton Pattern`

The builder creates:

`Assets/_Project/Demos/Scenes/P02_Singleton/SingletonDemo.unity`

### Controls

- `R` — Reset the global clock
- `Space` — Pause or resume the global clock

### Behaviour

The scene contains one global `GameClock`.

A blue Cube rotates according to:

`GameClock.Instance.ElapsedSeconds`

An orange Sphere pulses according to the same global clock.

The HUD also reads that same instance.

Resetting or pausing the clock affects all consumers at once.

## Structure

```text
Game Clock
└── GameClock

Clock Consumer - Rotating Cube
├── MeshRenderer
└── ClockRotator

Clock Consumer - Pulsing Sphere
├── MeshRenderer
└── ClockPulse

Demo Systems
├── SingletonDemoControls
└── SingletonDemoHud
```

Core timing rules are separated from the Unity singleton:

```text
GameClock (MonoBehaviour Singleton)
             ↓
SimulationClock (pure C#)
```

## How It Works

### 1. The first instance claims ownership

During `Awake`, `GameClock` checks the static `Instance` property.

If no instance exists:

```text
Instance = this
```

The clock becomes the globally accessible authoritative instance.

### 2. The singleton owns a pure C# clock

`GameClock` creates a `SimulationClock`.

`SimulationClock` owns:

- Elapsed time
- Time scale
- Tick rules
- Reset rules
- Validation

This keeps timing behaviour independently testable.

### 3. Consumers access the same object

`ClockRotator`, `ClockPulse`, `SingletonDemoControls` and `SingletonDemoHud` use:

`GameClock.Instance`

They do not receive separate clock objects.

This demonstrates the primary convenience of Singleton: easy global access to one shared instance.

### 4. Duplicate instances are rejected

If another `GameClock` reaches `Awake` while an instance already exists:

- A contextual error is logged.
- The duplicate is disabled.
- The duplicate GameObject is destroyed.
- The original instance remains authoritative.

### 5. Lifetime is explicit

The valid singleton calls `DontDestroyOnLoad`.

When the authoritative `GameClock` is destroyed, `OnDestroy` clears the static `Instance` reference.

This prevents the static property from intentionally retaining a destroyed Unity object.

## Error Handling

### SimulationClock

Rejects:

- Negative initial time scale
- Negative delta time
- Negative new time scale

These are API contract violations and throw `ArgumentOutOfRangeException`.

### GameClock

A duplicate instance is a Unity configuration/programmer error.

It logs:

`[GameClock] Duplicate singleton detected. Only one GameClock may exist.`

and destroys the duplicate.

### Consumers

A consumer that starts without `GameClock.Instance` reports a contextual configuration error and disables itself.

The normal demo scene contains one valid clock, so these errors are not produced during correct use.

## Tests

### EditMode

Tests verify:

- Default clock initialization
- Invalid constructor time scale
- Normal ticking
- Scaled ticking
- Zero delta time
- Invalid negative delta time
- Pausing with zero time scale
- Invalid negative time scale update
- Reset behaviour

### PlayMode

Tests verify:

- The first `GameClock` becomes `Instance`.
- A duplicate logs the expected error and is destroyed.
- Destroying the singleton clears `Instance`.
- A consumer without a singleton logs an expected error and disables itself.
- Multiple consumers remain enabled while sharing the same singleton.

## Global State Trade-off

Singleton solves access and uniqueness, but it introduces global state.

This has costs:

- Dependencies become less visible in constructors or Inspector fields.
- Tests may affect each other if static state is not cleaned up.
- Systems can become strongly coupled to the singleton.
- Replacing the implementation can become harder.
- Initialization order can matter.
- Excessive singleton use can turn an architecture into a collection of global variables.

For this reason, Singleton should be used deliberately rather than as the default way to access every manager.

## When to Use

Singleton can be appropriate when all of the following are true:

- Exactly one instance is a real application invariant.
- The lifetime of that instance is clearly defined.
- Global access provides meaningful value.
- Consumers genuinely should share the same authoritative object.

Possible examples include carefully designed application-level services or platform bridges.

## When Not to Use

Avoid Singleton when:

- Multiple instances may eventually be useful.
- The dependency should be explicit.
- Per-scene or per-player instances are required.
- Tests need easy replacement of the dependency.
- The class is being made global only to avoid passing references.

In many production systems, Dependency Injection or explicit references provide clearer dependencies.

## Related Patterns

- Service Locator
- Dependency Injection
- Facade
- Observer
