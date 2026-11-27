# 12 — Builder

**P12 historical demo.** This page describes the original implementation. The course target is to assemble a robot in a 3D desktop simulation and reject incomplete configurations. [Pattern catalog](../MasterRoadmap.md#subject-02) · [Module status](../ModuleStatus.md)

## Problem

Some objects are not defined by one constructor choice.

A robot may require several independent construction steps:

- Chassis
- Locomotion
- Tool
- Optional sensor
- Battery
- Name and final configuration

Large constructors make those steps difficult to read and easy to misuse.

Different standard robot recipes may also repeat the same sequence of construction calls across many callers.

## Naive Solution

A caller could construct every robot directly:

```text
new Robot(
    name,
    chassis,
    locomotion,
    tool,
    sensor,
    battery)
```

This becomes harder to understand as the product grows.

Recipe logic also leaks into callers:

```text
Scout -> light + legs + blaster + long-range sensor + 70 battery
Worker -> utility + wheels + repair arm + no sensor + 110 battery
Guardian -> heavy + tracks + shield + proximity sensor + 180 battery
```

## Pattern Solution

Builder separates the construction process from the final product.

This module uses:

```text
IRobotBuilder
├── Reset
├── SetName
├── BuildChassis
├── BuildLocomotion
├── BuildTool
├── BuildSensor
├── BuildBattery
└── GetResult

RobotBlueprintBuilder
└── concrete construction state

RobotAssemblyDirector
└── reusable Scout / Worker / Guardian recipes

RobotBlueprint
└── completed product
```

The same builder can create many configurations.

The director is optional. A caller may use the builder directly for a custom robot.

## Demo

Run:

`Unity Design Patterns > Build Demos > 12 - Builder`

The builder creates:

`Assets/_Project/Demos/Scenes/P12_Builder/BuilderDemo.unity`

### Controls

- `1` — Build Scout recipe
- `2` — Build Worker recipe
- `3` — Build Guardian recipe
- `C` — Clear built robots

### Behaviour

The scene is a single industrial robot assembly workshop.

A parts rack sits beside one assembly turntable.

Each completed robot appears in an output slot.

Its primitive parts are revealed sequentially to make the construction steps visible.

The recipes produce:

```text
Scout
Light chassis + Legs + Pulse Blaster + Long Range Sensor + 70 battery

Worker
Utility chassis + Wheels + Repair Arm + no sensor + 110 battery

Guardian
Heavy chassis + Tracks + Shield Emitter + Proximity Sensor + 180 battery
```

## Structure

Pure C#:

```text
RobotAssemblyDirector
        |
        v
   IRobotBuilder
        ^
        |
RobotBlueprintBuilder
        |
        v
  RobotBlueprint
```

Unity presentation:

```text
RobotAssemblyWorkshop
├── asks director to construct a recipe
├── creates presenter
└── manages output capacity

RobotAssemblyPresenter
├── reads RobotBlueprint
├── creates primitive parts
└── reveals parts sequentially

BuilderDemoControls
└── selects recipes

BuilderDemoHud
└── displays completed configuration
```

## How It Works

### 1. Builder owns construction state

`RobotBlueprintBuilder` stores partial values until construction is complete.

### 2. Construction happens step by step

The builder exposes focused operations for the different parts.

This makes the construction process explicit instead of hiding it inside a long constructor call.

### 3. GetResult validates required parts

The builder rejects incomplete products.

Name, chassis, locomotion, tool and battery are mandatory.

Sensor is optional and defaults to `None`.

### 4. Director stores common recipes

`RobotAssemblyDirector` knows the order and values for Scout, Worker and Guardian.

It resets the builder before each recipe.

### 5. Director is optional

Custom callers can use `RobotBlueprintBuilder` directly.

The pattern therefore separates:

- How a product is built
- Which recipe should be built

### 6. Unity visualizes the completed product

The pure C# builder does not create GameObjects.

The presenter reads the final `RobotBlueprint` and translates it into primitives.

## Pure C# Logic

These types have no Unity dependency:

- `RobotRecipe`
- `RobotChassis`
- `RobotLocomotion`
- `RobotTool`
- `RobotSensor`
- `RobotBlueprint`
- `IRobotBuilder`
- `RobotBlueprintBuilder`
- `RobotAssemblyDirector`

## Unity Feature Coverage

The demo uses:

- Runtime primitive creation and destruction
- Coroutines for staged part reveal
- Point and directional lights
- TextMesh section labels
- Input System
- IMGUI HUD
- Built-in materials and primitives

No new package is required.

## Error Handling

### RobotBlueprint

Rejects:

- Empty name
- Unsupported enum values
- Non-positive battery

### RobotBlueprintBuilder

Rejects invalid enum values and invalid battery capacity.

`GetResult` throws `InvalidOperationException` when required construction steps are missing.

### RobotAssemblyDirector

Rejects null builders and unsupported recipes.

### RobotAssemblyWorkshop

Requires an output origin and positive capacity.

Invalid scene configuration logs an error and disables the workshop.

Capacity exhaustion is an expected runtime state and returns `false`.

## Tests

### EditMode

Tests verify:

- Scout recipe
- Worker recipe and optional sensor omission
- Guardian recipe
- Direct custom builder usage
- Director resets builder between recipes
- Incomplete result rejection
- Null builder rejection
- Invalid recipe rejection
- Invalid battery rejection

### PlayMode

Tests verify:

- Workshop creates a configured presenter
- Different recipes create different visual products
- Capacity returns `false`
- Missing output origin logs an error and disables
- Saved demo scene loads controls, HUD and workshop
- Saved demo scene builds all three recipes

## Builder vs Factory Patterns

Factories usually answer which object or family should be created.

Builder focuses on how one product is assembled through multiple construction steps.

Abstract Factory creates related product families.

Builder incrementally constructs one product representation.

## When to Use

Use Builder when:

- Construction has many steps or options
- Some parts are optional
- Several reusable recipes share one construction process
- A long constructor is difficult to read
- The final product should be created only after validation

Common Unity examples include:

- Procedural weapon configuration
- Character loadout construction
- UI screen composition
- Level chunk configuration
- Runtime request/message construction

## When Not to Use

Avoid Builder when:

- Construction is already simple
- There are only one or two obvious constructor arguments
- A factory better represents the problem
- Runtime data assets are clearer than procedural construction steps
- The builder adds ceremony without improving readability

## Related Patterns

- Abstract Factory
- Factory Method
- Prototype
- Composite
- Fluent Interface
