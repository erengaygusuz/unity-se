# 06 — Strategy Pattern

**P06 historical demo.** This page describes the original implementation. The course target is to switch a turret's targeting algorithm in a 2.5D Android tower defense demo without changing its caller. [Pattern catalog](../MasterRoadmap.md#subject-01) · [Module status](../ModuleStatus.md)

## Problem

A weapon can perform the same high-level action — fire — using different algorithms.

Examples include:

- One accurate projectile
- A simultaneous spread
- A timed burst

A naive weapon controller often stores every firing algorithm inside one large conditional block.

As more firing modes appear, the weapon becomes responsible for selecting, calculating and executing every algorithm.

## Naive Solution

A tightly coupled implementation might look like:

```text
Fire()
├── if precision
│   └── spawn one projectile
├── else if spread
│   ├── calculate angles
│   └── spawn five projectiles
└── else if burst
    ├── manage timing
    └── spawn repeated projectiles
```

This creates several problems:

- The weapon knows every algorithm.
- Adding a new algorithm requires editing the weapon.
- Algorithm rules are difficult to test independently.
- Runtime switching becomes coupled to a large conditional.
- Unity spawning code and firing mathematics become mixed together.

## Pattern Solution

The Strategy pattern extracts interchangeable algorithms behind one contract.

This module uses:

- `IFiringStrategy`
- `PrecisionFiringStrategy`
- `SpreadFiringStrategy`
- `BurstFiringStrategy`
- `FiringStrategyContext`

Every strategy produces a `FiringPlan`.

The Unity weapon executes that plan without knowing how the algorithm created it.

## Demo

Run:

`Unity Design Patterns > Build Demos > 06 - Strategy Pattern`

The builder creates:

`Assets/_Project/Demos/Scenes/P06_Strategy/StrategyDemo.unity`

### Controls

- `1` — Precision strategy
- `2` — Spread strategy
- `3` — Burst strategy
- `Space` — Fire
- `R` — Reset physics targets

### Behaviour

#### Precision

Creates one centered projectile immediately.

#### Spread

Creates five simultaneous projectiles with symmetric angular offsets.

#### Burst

Creates three centered projectiles over time.

All strategies use the same weapon, muzzle and projectile implementation.

Only the firing algorithm changes.

## Structure

Pure C#:

```text
FiringStrategyContext
        |
        v
 IFiringStrategy
 /      |       \
Precision Spread Burst
        |
        v
   FiringPlan
        |
        v
ShotInstruction[]
```

`ShotInstruction` contains:

```text
AngleOffset
Delay
```

Unity layer:

```text
StrategyWeaponController
├── FiringStrategyContext
├── Coroutine plan execution
├── projectile spawning
└── runtime strategy switching

StrategyProjectile
├── Rigidbody
├── Collider
├── velocity
└── lifetime cleanup

StrategyWeaponVisuals
├── Animator
└── recoil trigger

StrategyTargetResetter
└── restores Rigidbody targets
```

## How It Works

### 1. Strategies calculate plans

Strategies do not instantiate GameObjects.

They only describe what should happen.

Precision:

```text
0 degrees at 0 seconds
```

Spread:

```text
-18 degrees
 -9 degrees
  0 degrees
 +9 degrees
+18 degrees
```

Burst:

```text
0 degrees at 0.00 seconds
0 degrees at 0.12 seconds
0 degrees at 0.24 seconds
```

### 2. Context stores the selected algorithm

`FiringStrategyContext` owns the active `IFiringStrategy`.

The context can replace that strategy at runtime.

The caller then asks the context for a `FiringPlan`.

### 3. Unity executes the plan

`StrategyWeaponController` interprets the plan.

Angle offsets rotate the muzzle direction.

Delay values are executed with a coroutine.

This means the pure strategy algorithm does not depend on Unity coroutines or frame timing.

### 4. Projectiles use physics

Each spawned projectile has:

- `Rigidbody`
- Collider
- `StrategyProjectile`

`StrategyProjectile.Initialize` applies velocity through the Rigidbody.

Targets are dynamic Rigidbodies, so collisions physically push and rotate them.

### 5. Animator provides recoil presentation

The demo builder generates a small recoil `AnimationClip` and `AnimatorController`.

Every projectile spawn triggers the same recoil presentation.

The firing strategy remains unrelated to the Animator.

## Pure C# Logic

The strategy calculation is independent from Unity.

Pure C# types include:

- `FiringStrategyId`
- `ShotInstruction`
- `FiringPlan`
- `IFiringStrategy`
- `PrecisionFiringStrategy`
- `SpreadFiringStrategy`
- `BurstFiringStrategy`
- `FiringStrategyContext`

These types can be tested without creating GameObjects or entering Play Mode.

The Unity layer only executes the resulting instructions.

## Unity Feature Coverage

This demo intentionally introduces Unity features that were not central to the State example:

- `Rigidbody` projectile movement
- Physics collisions
- Dynamic Rigidbody targets
- Coroutines for delayed burst execution
- Animator
- Runtime-generated `AnimationClip`
- Runtime projectile instantiation
- Runtime projectile destruction
- Input System
- Perspective firing-range presentation

No additional package is required.

The Unity features reinforce the algorithm differences rather than being added only for spectacle.

## Error Handling

### ShotInstruction

Rejects:

- Non-finite angle offsets
- Negative delay
- Non-finite delay

### FiringPlan

Rejects:

- Null instruction arrays
- Empty instruction arrays

The plan defensively copies its instruction array.

### SpreadFiringStrategy

Requires:

- An odd projectile count of at least three
- A total spread angle greater than zero and at most 180 degrees

### BurstFiringStrategy

Requires:

- At least two shots
- A positive finite interval

### FiringStrategyContext

Rejects null strategies.

Selecting the same strategy object is an expected no-op and returns `false`.

### StrategyProjectile

Rejects:

- Zero direction
- Non-positive speed
- Non-positive lifetime

### StrategyWeaponController

Missing required Unity dependencies log contextual configuration errors and disable the controller.

## Tests

### EditMode

Tests verify:

- Precision plan
- Spread count
- Spread symmetry
- Spread center projectile
- Invalid spread counts
- Invalid spread angles
- Burst count
- Burst timing
- Invalid burst counts
- Invalid burst interval
- Context initial strategy
- Runtime strategy switching
- Null strategies
- Same-strategy no-op
- Invalid shot delay
- Empty plan
- Defensive plan copying

### PlayMode

Tests verify:

- Precision creates one projectile
- Spread creates five simultaneous projectiles
- Burst creates projectiles over time
- Runtime switching works
- Firing triggers recoil presentation
- Projectile Rigidbody receives velocity
- Projectile collision moves a dynamic target
- Projectile lifetime destroys the projectile
- Missing muzzle logs an error and disables the weapon
- Missing controls dependency logs an error and disables the controls

## Strategy vs State

State and Strategy can look structurally similar because both delegate behaviour to objects behind an interface.

Their intent is different.

### State

State represents the object's current mode.

Transitions are often driven by internal or environmental conditions.

Example:

```text
Patrol -> Chase -> Attack
```

### Strategy

Strategy represents a replaceable algorithm chosen by a caller or configuration.

Example:

```text
Weapon
├── Precision
├── Spread
└── Burst
```

The weapon is not entering a lifecycle mode because it selected Spread.

It is choosing which algorithm should perform the same high-level operation.

## When to Use

Strategy is useful when:

- Several algorithms perform the same responsibility.
- Algorithms should be interchangeable.
- Large conditionals select between behaviours.
- Algorithms need independent testing.
- Runtime configuration should replace behaviour.

Common Unity examples include:

- Weapon firing modes
- Movement algorithms
- Target selection
- Path scoring
- Damage calculations
- AI decision policies
- Camera behaviours
- Sorting or filtering rules

## When Not to Use

Avoid Strategy when:

- There is only one algorithm.
- Two tiny branches are clearer as a conditional.
- Strategies require so much shared mutable state that extraction makes the design harder to understand.
- The real problem is lifecycle state rather than interchangeable algorithms.

Do not create strategy classes only to remove every `if` statement.

## Related Patterns

- State
- Command
- Factory
- Bridge
- Type Object
- Dependency Injection
