# 11 — Prototype

**P11 historical demo.** This page describes the original implementation. The course target is to clone configured vehicles in a 3D desktop racing demo and demonstrate independent mutable data. [Pattern catalog](../MasterRoadmap.md#subject-02) · [Module status](../ModuleStatus.md)

## Problem

Creating an object can require more than choosing its concrete class.

A configured combat drone may already contain:

- A model name
- A frame style
- Visual scale
- Maximum integrity
- Multiple configured modules

Rebuilding that configuration every time scatters setup knowledge across callers.

The caller may also need several objects that begin with the same configuration but can change independently afterward.

## Naive Solution

A caller could repeat every constructor argument:

```text
new Drone(
    "Swift Scout",
    Capsule,
    0.82,
    70,
    Pulse Drive 18,
    Recon Lens 12)
```

Repeating this configuration creates several risks:

- Values drift between call sites
- Adding a field requires changing every caller
- Complex nested objects are rebuilt manually
- A shallow copy may accidentally share mutable modules

The last problem is especially subtle.

If two drones share the same mutable module instance, upgrading one drone silently changes the other.

## Pattern Solution

Prototype creates new objects by copying an already configured object.

This module defines:

```text
IPrototype<T>
└── Clone()
```

`CombatDronePrototype` implements the contract.

Its `Clone()` operation copies both the drone values and every nested `PrototypeModule`.

The result starts with the same configuration but owns independent mutable module objects.

## Demo

Run:

`Unity Design Patterns > Build Demos > 11 - Prototype`

The builder creates:

`Assets/_Project/Demos/Scenes/P11_Prototype/PrototypeDemo.unity`

It also creates two ScriptableObject prototype assets:

```text
DA_SwiftScout.asset
DA_BulwarkGuardian.asset
```

### Controls

- `1` — Clone the configured Swift Scout prototype
- `2` — Clone the configured Bulwark Guardian prototype
- `U` — Upgrade the latest clone's first module by five
- `C` — Clear all runtime clones

### Behaviour

The two source prototypes remain visible at the back of the laboratory.

Every clone begins with its source's:

- Frame style
- Scale
- Integrity configuration
- Module names
- Module power values

Pressing `U` changes only the latest clone.

The source prototype and earlier clones retain their original module values.

That independent mutation is the visible proof that nested modules were deep-copied.

The lab has a fixed capacity. Reaching capacity is an expected runtime state and returns `false` without logging an error.

## Structure

Pure C# Prototype contract:

```text
IPrototype<T>
└── Clone()
```

Pure C# domain objects:

```text
CombatDronePrototype
├── model configuration
├── frame configuration
├── integrity configuration
├── List<PrototypeModule>
├── Clone()
├── Rename()
└── UpgradeModule()

PrototypeModule
├── display name
├── mutable power
├── Clone()
└── Upgrade()
```

Unity configuration:

```text
DronePrototypeAsset : ScriptableObject
└── creates a configured CombatDronePrototype
```

Unity presentation:

```text
PrototypeCloneLab
├── owns the two source prototypes
├── clones the requested source
├── tracks capacity and the latest clone
└── clears runtime clones

PrototypeDronePresenter
├── builds primitive visuals
├── displays module power
└── refreshes after clone mutation

PrototypeDemoControls
└── maps keyboard input to lab operations

PrototypeDemoHud
└── shows source and latest-clone values
```

## How It Works

### 1. Configuration is prepared once

The demo stores two configurations as `DronePrototypeAsset` objects.

Each asset describes a fully configured drone and its nested modules.

### 2. Unity configuration becomes pure C# state

`DronePrototypeAsset.CreateRuntimePrototype()` converts serialized Unity data into a `CombatDronePrototype`.

The pattern logic does not depend on `ScriptableObject`, `GameObject` or `MonoBehaviour`.

### 3. The prototype clones itself

The caller does not reconstruct the drone field by field.

It asks the configured source:

```text
clone = source.Clone()
```

### 4. Nested modules are deep-copied

`CombatDronePrototype.Clone()` constructs a new module collection.

Each `PrototypeModule` also implements `Clone()`.

The source and clone therefore share values, not mutable references.

### 5. The clone can diverge safely

The lab gives each runtime clone a serial name.

Upgrading a clone changes only that clone's module.

The source remains reusable for later clones.

### 6. Unity presentation remains separate

`PrototypeDronePresenter` receives a completed pure C# clone and visualizes it with built-in primitives.

The presenter does not implement the cloning algorithm.

## Pure C# Logic

These types have no Unity dependency:

- `IPrototype<T>`
- `PrototypeFrameStyle`
- `PrototypeSource`
- `PrototypeModule`
- `CombatDronePrototype`

Their cloning and mutation behaviour is covered by EditMode tests.

`PrototypeModuleConfiguration` and `DronePrototypeAsset` form the Unity serialization boundary.

## Unity Feature Coverage

The demo uses:

- ScriptableObject assets for reusable prototype configuration
- Runtime primitive creation and destruction
- Input System
- TextMesh world labels
- IMGUI status HUD
- Directional and point lights
- Gizmos for clone-slot layout
- Built-In Render Pipeline materials

No new package is required.

## Error Handling

### PrototypeModule

Rejects:

- Empty display names
- Non-positive initial power
- Non-positive upgrade amounts
- Integer overflow during upgrades

### CombatDronePrototype

Rejects:

- Empty model names
- Unsupported frame styles
- Non-positive or non-finite visual scale
- Non-positive maximum integrity
- Null, empty or partially null module collections
- Invalid module indexes

### DronePrototypeAsset

Rejects missing or invalid serialized module configuration while creating the runtime prototype.

### PrototypeCloneLab

Requires:

- Two prototype assets
- A clone origin
- Positive clone capacity
- Valid prototype asset contents

Invalid scene configuration logs a contextual error and disables the lab.

Capacity exhaustion and upgrading before a clone exists are expected runtime states. They return `false` without logging errors.

## Tests

### EditMode

Tests verify:

- Clones preserve configured values
- The clone object is a distinct instance
- Nested modules are deep-copied
- Clone mutation does not change the source
- Clone rename does not change the source
- Caller-owned input modules are defensively copied
- Invalid names, styles, scale, collections and indexes are rejected
- ScriptableObject assets create independent runtime prototypes

### PlayMode

Tests verify:

- The lab creates primitive presenters from configured prototypes
- Nested module references remain independent
- Upgrading the latest clone does not change its source or an earlier clone
- Capacity exhaustion returns `false` without logging
- Clear removes all clones
- Upgrade without a clone returns `false`
- Missing prototype assets log a contextual error and disable the lab
- The saved demo scene loads both ScriptableObject prototypes, controls and HUD
- The saved demo scene clones both prototype types without unexpected logs

## Prototype vs Factory Patterns

### Simple Factory — Module 08

Chooses a concrete product from a requested type.

```text
factory.Create(type)
```

### Factory Method — Module 09

Lets a creator subclass decide which product participates in a shared workflow.

### Abstract Factory — Module 10

Creates compatible families of different product categories.

### Prototype — Module 11

Starts from an existing configured object and copies it.

The caller does not need to know how to reconstruct that configuration.

## Prototype in Unity

Unity's `Object.Instantiate` is itself a prototype-style operation for Unity objects.

This module uses an explicit pure C# clone to make two concerns visible:

- Domain cloning can exist without a GameObject
- Nested mutable data requires an intentional deep-copy policy

In production, `Instantiate`, ScriptableObject configuration and domain-level prototypes may be used together depending on ownership and lifecycle needs.

## When to Use

Use Prototype when:

- New objects should begin from a configured example
- Construction requires many values or nested objects
- Callers should not depend on concrete reconstruction steps
- Runtime variants need independent copies of common starting data
- A registry of reusable templates is clearer than many constructor call sites

## When Not to Use

Avoid Prototype when:

- Construction is already simple and explicit
- Object identity must remain unique and cannot be copied
- Ownership rules for nested references are unclear
- Copying a large object graph would be expensive
- A factory or builder communicates the creation process more clearly

Do not use a shallow copy when mutable nested state must be independent.

## Related Patterns

- Simple Factory
- Factory Method
- Abstract Factory
- Builder
- Memento
- Flyweight
- Object Pool
