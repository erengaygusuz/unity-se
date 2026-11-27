# Architecture — Existing Pattern Baseline

For the expanded project structure, module boundaries and new package profiles see [Engineering Standards](EngineeringStandards.md). Existing architecture is a baseline, not a constraint against approved redesign.

## Overview

Unity Design Patterns is structured as a collection of independent pattern demonstrations inside a single Unity project.

The architecture intentionally separates pattern logic from Unity presentation whenever practical.

## Main Areas

### Runtime/Core

Contains genuinely shared infrastructure used by multiple modules.

Shared code should remain minimal.

Pattern-specific logic must not be moved into Core merely to reduce duplication.

### Runtime/Patterns

Contains the implementation of individual design patterns.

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

Contains Unity-facing demonstration scenes and presentation behaviour.

Visual demos use Unity built-in primitives and systems rather than external art assets.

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

The project initially uses three main assemblies:

```text
Fotbiler.UnityDesignPatterns.Runtime

Fotbiler.UnityDesignPatterns.Tests.EditMode

Fotbiler.UnityDesignPatterns.Tests.PlayMode
```

This keeps compilation boundaries useful without creating unnecessary assembly-definition fragmentation for every individual pattern.

## Namespace Structure

Root namespace:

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
