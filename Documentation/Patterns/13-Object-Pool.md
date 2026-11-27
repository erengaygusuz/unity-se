# 13 — Object Pool

**P13 historical demo.** This page describes the original implementation. The course target is to reuse and reset projectiles in a 2D Android arcade shooter and observe exhaustion with a fixed creation count. [Pattern catalog](../MasterRoadmap.md#subject-02) · [Module status](../ModuleStatus.md)

## Problem

Frequently creating and destroying short-lived objects can generate unnecessary allocation, initialization and destruction work.

Projectiles are a classic example.

A rapid-fire weapon may repeatedly:

```text
Instantiate projectile
use projectile briefly
Destroy projectile
Instantiate another projectile
...
```

The object structure is often identical every time.

## Naive Solution

The simplest Unity implementation creates a new projectile for every shot and destroys it after impact or timeout.

That is easy to understand, but a high-frequency system may repeatedly pay for:

- GameObject creation
- Component initialization
- Memory allocation
- Destruction
- Garbage collection pressure

## Pattern Solution

Object Pool creates a fixed group of reusable objects up front.

This module uses:

```text
FixedObjectPool<T>
├── prewarms capacity
├── TryAcquire
├── Release
├── ActiveCount
├── AvailableCount
└── PeakActiveCount
```

Unity wraps the pure C# pool with:

```text
ProjectilePoolController2D
├── prewarms projectile GameObjects
├── launches acquired projectiles
└── returns them instead of destroying them
```

The pool has a fixed capacity.

When exhausted, `TryAcquire` returns `false`.

## Demo

Run:

`Unity Design Patterns > Build Demos > 13 - Object Pool`

The builder creates:

`Assets/_Project/Demos/Scenes/P13_ObjectPool/ObjectPoolDemo.unity`

### Controls

- `F` — Fire one pooled projectile
- `Space` — Fire a burst of six
- `R` — Return all active projectiles immediately

### Behaviour

The scene is a 2D orthographic projectile range.

The controller prewarms 18 projectile objects.

Projectiles move from left to right with `Rigidbody2D`.

A green recycle gate uses a `Collider2D` trigger to return them to the pool.

The HUD shows:

- Created object count
- Active count
- Available count
- Acquisition count
- Return count
- Peak active count
- Last used pool slot

Repeated bursts increase acquisitions while the created-object count remains fixed.

That is the visible proof of reuse.

## Structure

Pure C#:

```text
FixedObjectPool<T>
├── Queue<T> available
├── HashSet<T> active
├── TryAcquire
└── Release
```

Unity:

```text
ProjectilePoolController2D
├── FixedObjectPool<PooledProjectile2D>
├── scene projectile template
├── spawn point
└── launch / return lifecycle

PooledProjectile2D
├── Rigidbody2D movement
├── lifetime
└── return callback

ProjectileRecycleZone2D
└── trigger-based recycle boundary
```

## How It Works

### 1. Pool prewarms once

The pool calls its factory exactly `capacity` times during construction.

Those objects begin available.

### 2. Acquire transfers ownership to the caller

`TryAcquire` moves one object from available to active state.

If none are available, it returns `false`.

### 3. Release returns the same instance

The object is not recreated.

`Release` moves the exact instance back to the available queue.

### 4. Invalid ownership fails fast

The pool rejects:

- Foreign objects
- Double release
- Null release
- Duplicate instances returned by the factory

### 5. Unity projectile lifecycle uses the pool

The Unity controller activates a prewarmed GameObject, launches it and later deactivates it when returned.

No projectile GameObject is destroyed during normal firing.

### 6. Trigger and lifetime both recycle

Projectiles return when:

- They enter the recycle trigger
- Their lifetime expires
- The user presses `R`

## Pure C# Logic

`FixedObjectPool<T>` has no Unity dependency.

Its ownership, exhaustion and reuse behaviour is covered by EditMode tests.

## Unity Feature Coverage

This is intentionally a 2D example.

It uses:

- Orthographic Camera
- Rigidbody2D
- BoxCollider2D
- Trigger callbacks
- Runtime activation/deactivation
- Prewarmed scene-template cloning
- Input System
- IMGUI HUD
- Built-in Quad meshes and materials

No new package is required.

## Error Handling

### FixedObjectPool

Rejects:

- Non-positive capacity
- Null factory
- Factory returning null
- Factory returning duplicate object references
- Foreign release
- Double release
- Null release

Pool exhaustion is expected and returns `false`.

### PooledProjectile2D

Rejects:

- Missing configuration before launch
- Invalid lifetime
- Non-finite velocity
- Invalid pool slot
- Null return callback

### ProjectilePoolController2D

Requires:

- Projectile template
- Spawn point
- Positive pool capacity
- Positive finite projectile speed
- Positive finite projectile lifetime

Invalid configuration logs an error and disables the controller.

## Tests

### EditMode

Tests verify:

- Full prewarm
- Acquire and release reuse the same object
- Exhaustion returns `false`
- Foreign release rejection
- Double release rejection
- Invalid capacity
- Null factory
- Null factory result
- Duplicate factory instance rejection
- Peak active tracking

### PlayMode

Tests verify:

- Unity controller prewarms fixed capacity
- Returned projectile slot is reused
- Pool exhaustion returns `false`
- Lifetime returns a projectile
- Missing template logs an error and disables
- Saved demo scene loads
- Repeated bursts reuse the same prewarmed capacity

## Object Pool vs Factory

A factory creates products.

An object pool manages the lifecycle of already created reusable products.

A production system may use a factory to create pooled instances during prewarm, then use the pool for repeated acquire/release operations.

The patterns solve different problems.

## When to Use

Use Object Pool when:

- Objects are created and destroyed frequently
- Reinitialization is cheaper than reconstruction
- A predictable maximum active count exists
- Allocation spikes matter
- Objects share a reusable lifecycle

Common Unity examples include:

- Projectiles
- Particles
- Damage numbers
- Enemies
- UI list rows
- Audio emitters

## When Not to Use

Avoid Object Pool when:

- Objects are created rarely
- Object state is difficult to reset safely
- The maximum pool size would waste significant memory
- The pooled object is very cheap and allocation is not a problem
- Pool ownership makes the system harder to reason about than direct creation

Do not pool by default without measuring or having a clear lifecycle reason.

## Related Patterns

- Factory Method
- Simple Factory
- Flyweight
- Prototype
- Object lifecycle management
