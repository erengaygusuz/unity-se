# 08 — Simple Factory

**P08 historical demo.** This page describes the original implementation. The course target is to create enemies through one creation API and reject an unsupported type in a 2D Web survival demo. [Pattern catalog](../MasterRoadmap.md#subject-02) · [Module status](../ModuleStatus.md)

## Problem

A spawning system often needs to create several concrete product types behind one high-level request.

For example, an enemy deployment system may create:

- Scout
- Brute
- Drone

A naive caller can easily become responsible for knowing every concrete class and every construction rule.

As the product set grows, creation logic spreads across input, spawners, tests and gameplay systems.

## Naive Solution

A tightly coupled caller might contain:

```text
if Scout
    new ScoutEnemy()
else if Brute
    new BruteEnemy()
else if Drone
    new DroneEnemy()
```

The same selection logic may then appear in several callers.

This creates problems:

- Callers know concrete product classes.
- Creation rules are duplicated.
- Adding a product requires changing multiple callers.
- Tests must know concrete construction details.
- The creation boundary is unclear.

## Pattern Solution

Simple Factory moves the concrete-construction decision into one centralized object.

This module uses:

- `EnemyFactory`
- `IEnemyProduct`
- `ScoutEnemy`
- `BruteEnemy`
- `DroneEnemy`

Callers ask:

```text
factory.Create(EnemyType.Scout)
```

They do not directly construct `ScoutEnemy`.

The factory decides which concrete product represents the requested `EnemyType`.

Simple Factory is a practical creational idiom. It is intentionally separate from the GoF Factory Method and Abstract Factory patterns demonstrated by modules 09 and 10.

## Demo

Run:

`Unity Design Patterns > Build Demos > 08 - Simple Factory`

The builder creates:

`Assets/_Project/Demos/Scenes/P08_SimpleFactory/SimpleFactoryDemo.unity`

### Controls

- `1` — Create Scout
- `2` — Create Brute
- `3` — Create Drone
- `Space` — Create a deterministic random enemy type
- `C` — Clear active products

### Behaviour

The scene is a three-lane deployment line.

The same `SimpleFactorySpawner` receives every creation request.

It asks one `EnemyFactory` to create the pure C# product.

The resulting product determines its presentation:

- Scout — fast Capsule
- Brute — slower large Cube
- Drone — medium-speed Sphere

Spawned products move down their lanes and are removed shortly after reaching the arrival marker.

## Structure

Pure C#:

```text
SimpleFactorySpawner
        |
        | asks for EnemyType
        v
   EnemyFactory
    /    |    \
Scout  Brute  Drone
  \      |      /
   IEnemyProduct
```

Unity presentation:

```text
SimpleFactorySpawner
├── EnemyFactory
├── creates primitive GameObjects
├── assigns presentation from product data
└── tracks active presenters

SimpleFactoryEnemyPresenter
├── reads IEnemyProduct
└── moves the visual product

SimpleFactoryDemoControls
└── converts keyboard input into creation requests

SimpleFactoryDemoHud
└── displays controls and factory state
```

## How It Works

### 1. Caller requests a product category

Input chooses an `EnemyType`.

The caller does not instantiate a concrete product class.

### 2. EnemyFactory owns concrete selection

`EnemyFactory.Create` contains the centralized mapping:

```text
Scout -> ScoutEnemy
Brute -> BruteEnemy
Drone -> DroneEnemy
```

This is the defining Simple Factory decision in the module.

### 3. Products share one contract

All concrete products implement `IEnemyProduct`.

The caller can therefore read common data without switching on concrete C# types.

### 4. Unity presentation is separate

The pure product does not create GameObjects.

`SimpleFactorySpawner` translates product presentation data into a Unity primitive.

This keeps the creational pattern testable without entering Play Mode.

### 5. Expected capacity failure is graceful

When the active-product limit is reached, `TrySpawn` returns `false`.

Capacity exhaustion is an expected runtime condition, not an exception.

## Pure C# Logic

These types have no Unity dependency:

- `EnemyType`
- `EnemyVisualStyle`
- `IEnemyProduct`
- `ScoutEnemy`
- `BruteEnemy`
- `DroneEnemy`
- `EnemyFactory`

The central creation decision is therefore covered by fast EditMode tests.

## Unity Feature Coverage

This demo focuses on runtime object creation and destruction.

It uses:

- `GameObject.CreatePrimitive`
- Runtime `AddComponent`
- Runtime `Destroy`
- Built-in primitive colliders
- Materials
- Transform movement
- Input System
- IMGUI demo HUD
- Scene builder generated entirely from built-in Unity content

No new package is required.

## Error Handling

### EnemyFactory

An unsupported `EnemyType` violates the factory contract.

`Create` throws `ArgumentOutOfRangeException`.

### SimpleFactoryEnemyPresenter

`Configure` rejects:

- Null product
- Non-finite destination
- Destination behind the starting position
- Negative or non-finite arrival hold duration

### SimpleFactorySpawner

The component requires:

- A spawn point
- Positive maximum active-product capacity
- A finite destination in front of the spawn point

Invalid configuration logs a contextual error and disables the component.

Reaching active capacity is expected runtime behaviour and returns `false` without logging an error.

Materials are optional so PlayMode tests and minimal scenes can use Unity's default primitive material.

## Tests

### EditMode

Tests verify:

- Scout creation
- Brute creation
- Drone creation
- Product metadata
- Correct concrete type
- Independent instances for repeated creation
- Invalid enemy type rejection

### PlayMode

Tests verify:

- Spawning a Scout creates a Scout presenter
- Different products use different primitive collider shapes
- Capacity returns `false` without an error
- Clear destroys active products
- Missing spawn point logs an error and disables the spawner
- Invalid maximum capacity logs an error and disables the spawner

## Simple Factory vs Factory Method

These are intentionally separate modules.

### Simple Factory — Module 08

One central object contains the product-selection decision:

```text
EnemyFactory.Create(type)
```

Adding a new product commonly requires editing that factory.

### Factory Method — Module 09

A base creator defines a creation operation while subclasses decide which concrete product to create.

The creation decision is polymorphic rather than one centralized `switch`.

### Abstract Factory — Module 10

A factory interface creates families of related products that should be used together.

The three modules are adjacent so their different intents can be compared directly.

## When to Use

Simple Factory is useful when:

- Several concrete products share one useful abstraction.
- Callers should not know concrete constructors.
- Creation selection is small and centralized.
- A single creation boundary is clearer than duplicated conditionals.
- Full Factory Method polymorphism would add unnecessary complexity.

Common Unity examples include:

- Enemy archetype creation
- Pickup creation
- UI widget creation
- Projectile configuration
- Small runtime content factories

## When Not to Use

Avoid Simple Factory when:

- There is only one product.
- Callers already know exactly which concrete class they need.
- Product creation requires independently extensible creator subclasses.
- Related product families are the real problem.
- A large switch becomes a maintenance bottleneck.

When subclass-driven creation is required, Factory Method is a better fit.

When families of related products must vary together, Abstract Factory is a better fit.

## Related Patterns

- Factory Method
- Abstract Factory
- Prototype
- Builder
- Object Pool
- Strategy
