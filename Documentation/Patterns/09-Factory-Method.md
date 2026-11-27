# 09 — Factory Method

**P09 historical demo.** This page describes the original implementation. The course target is to introduce a specialized spawner that preserves the creator contract in a 3D desktop shooter. [Pattern catalog](../MasterRoadmap.md#subject-02) · [Module status](../ModuleStatus.md)

## Problem

A creation workflow may be mostly identical while the concrete product it creates must vary by creator subtype.

For an enemy deployment system, every deployment may need the same high-level steps:

1. Validate the deployment request.
2. Create an enemy product.
3. Build a deployment receipt.
4. Return the result to the caller.

The concrete enemy, however, may depend on which specialized creator is performing the deployment.

If the base creator contains a type switch, creation becomes centralized again and the design collapses toward Simple Factory.

## Naive Solution

A base deployment class might accept an enemy type and switch directly:

```text
Deploy(type)
├── validate
├── if Scout -> new ScoutEnemy()
├── if Brute -> new BruteEnemy()
├── if Drone -> new DroneEnemy()
└── build receipt
```

This works, but the base creator must know every concrete product.

Adding a new creator/product pair requires modifying that central conditional.

That is the problem module 08 solved with a Simple Factory, but Factory Method uses a different extension mechanism.

## Pattern Solution

Factory Method defines a creation operation in a base creator and lets subclasses override that operation.

This module uses:

```text
EnemyDeploymentCreator
├── Deploy()
└── CreateEnemy()  <-- factory method

ScoutDeploymentCreator
└── CreateEnemy() -> ScoutEnemy

BruteDeploymentCreator
└── CreateEnemy() -> BruteEnemy

DroneDeploymentCreator
└── CreateEnemy() -> DroneEnemy
```

`Deploy()` is shared.

`CreateEnemy()` varies polymorphically.

There is no central `EnemyType -> concrete class` switch in the core creation logic.

## Demo

Run:

`Unity Design Patterns > Build Demos > 09 - Factory Method`

The builder creates:

`Assets/_Project/Demos/Scenes/P09_FactoryMethod/FactoryMethodDemo.unity`

### Controls

- `1` — Deploy from Scout Creator
- `2` — Deploy from Brute Creator
- `3` — Deploy from Drone Creator
- `R` — Clear currently active products

### Behaviour

The scene contains three independent creator bays.

Each bay stores a different concrete `EnemyDeploymentCreator`.

Pressing a key asks that creator station to run the same deployment workflow.

The base `Deploy()` method calls the creator's overridden `CreateEnemy()` factory method.

The product then appears above its creator bay, rises, rotates, pulses and disappears after a short lifetime.

A station cannot deploy a second product while its current product is active.

The HUD shows whether each creator is ready or busy and how many successful deployments it has produced.

## Structure

Pure C#:

```text
EnemyDeploymentCreator
├── Deploy(sequence)
└── CreateEnemy() abstract
          ^
          |
   +------+------+
   |             |
ScoutCreator  BruteCreator  DroneCreator
   |             |             |
ScoutEnemy    BruteEnemy    DroneEnemy
```

Shared product abstraction:

```text
IEnemyProduct
├── ScoutEnemy
├── BruteEnemy
└── DroneEnemy
```

Unity presentation:

```text
FactoryMethodCreatorStation
├── [SerializeReference] EnemyDeploymentCreator
├── launch point
├── product material
├── station light
└── runtime product presenter

FactoryMethodDemoControls
└── chooses a creator station

FactoryMethodProductPresenter
└── visualizes the returned product
```

## How It Works

### 1. Deploy is defined once

`EnemyDeploymentCreator.Deploy` owns the common creation workflow.

It validates the sequence, calls `CreateEnemy()`, validates the result and creates a `DeploymentReceipt`.

### 2. CreateEnemy is the Factory Method

`CreateEnemy()` is protected and abstract.

The base creator deliberately does not know which concrete enemy should be instantiated.

### 3. Subclasses decide the concrete product

Each creator subclass overrides the Factory Method:

```text
ScoutDeploymentCreator.CreateEnemy()
    -> new ScoutEnemy()

BruteDeploymentCreator.CreateEnemy()
    -> new BruteEnemy()

DroneDeploymentCreator.CreateEnemy()
    -> new DroneEnemy()
```

Adding another creator/product pair does not require adding another branch to `EnemyDeploymentCreator.Deploy`.

### 4. The caller works with the creator abstraction

The high-level deployment workflow depends on `EnemyDeploymentCreator`, not on one concrete creator's construction details.

### 5. Unity preserves the polymorphic creator

`FactoryMethodCreatorStation` stores:

```csharp
[SerializeReference]
EnemyDeploymentCreator creator;
```

This lets the demo scene serialize different concrete pure C# creator objects without introducing a runtime creation switch.

The Unity station is presentation and lifecycle glue; the Factory Method itself remains in the pure C# creator hierarchy.

### 6. Product presentation is separate

The Unity layer maps `EnemyVisualStyle` to a primitive shape.

That presentation switch is not the product-creation decision.

The core creator hierarchy has already created the concrete product before Unity chooses how to visualize it.

## Pure C# Logic

These types do not depend on Unity:

- `EnemyVisualStyle`
- `IEnemyProduct`
- `ScoutEnemy`
- `BruteEnemy`
- `DroneEnemy`
- `DeploymentReceipt`
- `EnemyDeploymentCreator`
- `ScoutDeploymentCreator`
- `BruteDeploymentCreator`
- `DroneDeploymentCreator`

The central Factory Method relationship can therefore be tested in EditMode without GameObjects or scenes.

## Unity Feature Coverage

The demo uses:

- Runtime primitive creation and destruction
- `[SerializeReference]` for polymorphic pure C# creator serialization
- Point `Light` feedback per creator station
- `TextMesh` in-world explanation
- Transform rise, rotation and pulse presentation
- Input System
- IMGUI status HUD
- Built-in materials and primitives

No new package is required.

The most important Unity-specific addition is `[SerializeReference]`, which allows the scene to preserve concrete creator subclasses while the field is typed as the abstract creator.

## Error Handling

### EnemyDeploymentCreator

`Deploy` rejects non-positive sequence values with `ArgumentOutOfRangeException`.

A concrete factory method returning `null` is a broken creator contract and throws `InvalidOperationException`.

### DeploymentReceipt

Rejects:

- Non-positive sequence
- Empty creator name
- Null product

### FactoryMethodProductPresenter

Rejects:

- Null product
- Non-positive lifetime
- Non-finite lifetime

### FactoryMethodCreatorStation

Requires:

- A concrete serialized creator
- A launch point
- A positive finite product lifetime

Invalid configuration logs a contextual error and disables the station.

A busy station is an expected runtime condition.

`TryDeploy` returns `false` instead of throwing or logging an error.

The product material and station light are optional presentation dependencies.

## Tests

### EditMode

Tests verify:

- Scout creator produces Scout
- Brute creator produces Brute
- Drone creator produces Drone
- Creator name and sequence are preserved in the receipt
- Repeated deployment creates independent product instances
- Invalid sequence is rejected
- A broken factory method returning null is rejected
- Receipt null-product validation
- Receipt creator-name validation

### PlayMode

Tests verify:

- Scout creator station creates a Capsule product
- Three concrete creators create three different primitive shapes
- Busy station returns `false`
- Product lifetime completes and station becomes ready again
- Missing creator logs an error and disables the station
- Missing launch point logs an error and disables the station

## Factory Method vs Simple Factory

### Simple Factory — Module 08

One centralized factory decides which concrete product to create:

```text
EnemyFactory.Create(type)
        |
        +-- switch(type)
```

The caller selects a product category.

### Factory Method — Module 09

The creator subtype determines which product is created:

```text
EnemyDeploymentCreator
└── CreateEnemy() abstract
        ^
        |
Concrete Creator override
```

There is no product-type switch in the core creation workflow.

### Key distinction

Simple Factory centralizes creation selection.

Factory Method delegates creation to subclasses through polymorphism.

## Factory Method vs Abstract Factory

Factory Method normally varies one product-creation operation through inheritance.

Abstract Factory, demonstrated next in module 10, focuses on creating families of related products through a factory abstraction.

A Factory Method can even be used internally by an Abstract Factory implementation, but their primary intents are different.

## When to Use

Factory Method is useful when:

- A base workflow should remain stable.
- Subclasses should decide which concrete product is created.
- New creator/product pairs should be added through polymorphism.
- The base creator should not know every concrete product.
- Creation is naturally tied to creator specialization.

Common Unity examples include:

- Specialized enemy spawners
- Platform-specific resource creators
- Ability or projectile creators
- Scene-specific object creators
- Tool/editor creation workflows

## When Not to Use

Avoid Factory Method when:

- One small centralized factory is clearer.
- There is only one product.
- Subclassing exists only to choose a constructor and adds no real extension value.
- Runtime data should select from many product definitions.
- Related product families are the real requirement.

For a small centralized type-to-product mapping, Simple Factory is often simpler.

For families of related products, Abstract Factory is a better fit.

## Related Patterns

- Simple Factory
- Abstract Factory
- Template Method
- Prototype
- Builder
- Object Pool
- Dependency Injection
