# Architecture of the historical pattern examples

P01–P13 share one Unity project. Their layouts, namespaces and Editor menus retain the original Unity Design Patterns names. Use this guide to trace the checked-in examples. For a new module, select the category folder, namespace and assembly boundaries from the [engineering standards](EngineeringStandards.md).

## Main Areas

### Runtime/Core

The checkout retains `Runtime/Core.meta`. It contains no shared C# implementation under that path. Introduce shared code only when several modules actually need the same behaviour.

### Runtime/Patterns

Contains each pattern's domain code and its Unity presenters and controllers. For example, the Command robot presenter translates a logical pose into a scene transform. [CommandRobotPresenter.cs](../Assets/_Project/Runtime/Patterns/P07_Command/CommandRobotPresenter.cs)

Each pattern receives its own directory.

Example:

```text
Runtime/Patterns/
├── P01_Component/
├── P02_Singleton/
├── P03_Observer/
└── ...
```

### Demos

Contains the scenes and their animation, data and material assets. The historical demos use built-in Unity primitives and systems. The scripts that construct the scenes live under `Assets/_Project/Editor/PXX_PatternName/` and register commands in the Editor's **Unity Design Patterns > Build Demos** menu.

### Tests/EditMode

Contains fast tests for pure C# and editor-compatible logic.

### Tests/PlayMode

Contains tests requiring actual Unity runtime behaviour.

## Dependency Direction

Preferred dependency direction:

```text
Demo / Unity Presentation
          ↓
Pattern Implementation
          ↓
Pure C# Logic
```

Tests may depend on runtime code.

Runtime code must never depend on test assemblies.

## Pure C# First

Pattern logic should be implemented as plain C# whenever Unity-specific functionality is unnecessary.

Benefits include:

- Faster tests
- Deterministic behaviour
- Lower coupling
- Easier reasoning
- Clearer pattern demonstrations
- Easier reuse of the core concept outside MonoBehaviour

## MonoBehaviour Responsibilities

MonoBehaviour is appropriate for:

- Unity lifecycle
- Inspector configuration
- GameObject behaviour
- Transform manipulation
- Physics
- Runtime visualisation
- Scene integration
- Input integration

It should not automatically become the home of all application logic.

## Pattern Independence

A pattern demo should not require another pattern implementation to demonstrate its core idea.

For example:

- State must remain understandable without Event Bus
- Command must remain understandable without Dependency Injection
- Object Pool must remain understandable without Factory
- Observer must remain understandable without Service Locator

Patterns may later be combined in advanced examples, but the core modules remain independent.

## Assembly Structure

The four project assembly definitions under `Assets/_Project` give the examples these boundaries.

| Assembly definition | Responsibilities and references |
|---|---|
| [Fotbiler.UnityDesignPatterns.Runtime](../Assets/_Project/Runtime/Fotbiler.UnityDesignPatterns.Runtime.asmdef) | Domain logic and Unity presenters. References the Input System and UniTask. |
| [Fotbiler.UnityDesignPatterns.Editor](../Assets/_Project/Editor/Fotbiler.UnityDesignPatterns.Editor.asmdef) | Scene builders. Compiles for the Editor and references Runtime. |
| [Fotbiler.UnityDesignPatterns.Tests.EditMode](../Assets/_Project/Tests/EditMode/Fotbiler.UnityDesignPatterns.Tests.EditMode.asmdef) | EditMode tests. Compiles for the Editor and references Runtime. |
| [Fotbiler.UnityDesignPatterns.Tests.PlayMode](../Assets/_Project/Tests/PlayMode/Fotbiler.UnityDesignPatterns.Tests.PlayMode.asmdef) | PlayMode tests. References Runtime. |

## Namespace Structure

The historical assemblies use this root namespace:

```text
Fotbiler.UnityDesignPatterns
```

Pattern namespace:

```text
Fotbiler.UnityDesignPatterns.<PatternName>
```

Test namespace:

```text
Fotbiler.UnityDesignPatterns.Tests.<PatternName>
```

For new course code the preferred namespace is `Fotbiler.UnitySoftwareEngineering.<Category>.<Module>`. Existing namespace and asset migrations require a reference review. [Engineering standards](EngineeringStandards.md)

## Folder Convention

Pattern runtime code:

```text
Assets/_Project/Runtime/Patterns/PXX_PatternName/
```

Pattern EditMode tests:

```text
Assets/_Project/Tests/EditMode/PXX_PatternName/
```

Pattern PlayMode tests:

```text
Assets/_Project/Tests/PlayMode/PXX_PatternName/
```

Demo scenes:

```text
Assets/_Project/Demos/Scenes/
```

## Dependency Guidelines

Avoid hidden dependencies.

Prefer dependencies that are:

- Passed explicitly
- Serialized intentionally
- Required through RequireComponent where appropriate
- Validated during initialization

Do not use GameObject.Find, FindFirstObjectByType, static global access or service location simply because they are convenient.

A pattern module may intentionally demonstrate such an approach only when that mechanism is itself the subject of the module.

## Educational Clarity

Production sophistication must not hide the pattern being taught.

Implementations should be:

- Correct
- Small enough to understand
- Testable
- Explicit
- Representative of real Unity development

If a production-grade abstraction makes the pattern harder to understand without adding educational value, prefer the smaller implementation and document the trade-off.
