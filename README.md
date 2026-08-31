# Unity Design Patterns

A practical Unity reference project demonstrating software design patterns through small, independent, testable, and visual examples.

The goal of this repository is not only to show how a pattern is implemented, but also to explain why it exists, which problem it solves, when it should be used, when it should be avoided, and how the implementation can be tested and validated safely in Unity.

## Project Goals

- Demonstrate software design patterns with runnable Unity examples
- Keep each pattern module independent and easy to understand
- Use only Unity built-in visuals and primitives
- Avoid third-party art assets
- Prefer clean, readable, and testable code
- Separate pure C# logic from Unity-specific behaviour where practical
- Demonstrate appropriate input and configuration validation
- Demonstrate intentional error handling
- Include EditMode tests
- Include PlayMode tests where Unity runtime behaviour is required
- Keep completed modules free of unexpected Console errors and warnings
- Document when each pattern should and should not be used
- Build a reusable reference project for learning, teaching, and experimentation

## Technology

- Unity 6.3 (`6000.3.21f1`)
- Built-In Render Pipeline
- C#
- Unity Input System `1.20.0`
- Unity Test Framework
- NUnit
- UniTask `2.5.11` where asynchronous Unity presentation provides clear educational value

See [Documentation/TechnologyIndex.md](Documentation/TechnologyIndex.md) for the technology-coverage index and production-library notes.

## No External Art Assets

This repository intentionally avoids third-party art assets.

Visual demonstrations are built with Unity primitives and built-in systems such as:

- Cube
- Sphere
- Capsule
- Cylinder
- Plane
- Quad
- Built-in 2D sprites
- Rigidbody
- Rigidbody2D
- Collider
- Collider2D
- Canvas
- Unity UI
- LineRenderer
- TrailRenderer
- ParticleSystem
- Camera
- Light
- Gizmos

ScriptableObject may also be used where it directly improves the clarity of a pattern example.

Production-oriented code libraries may be used selectively when they add meaningful learning value, but they must not hide the design pattern itself. Third-party art assets remain excluded.

## Project Structure

```text
UnityDesignPatterns/
├── Assets/
│   └── _Project/
│       ├── Runtime/
│       │   ├── Core/
│       │   └── Patterns/
│       ├── Editor/
│       ├── Demos/
│       │   ├── Materials/
│       │   └── Scenes/
│       └── Tests/
│           ├── EditMode/
│           └── PlayMode/
├── Documentation/
│   ├── Patterns/
│   ├── Technologies/
│   ├── Architecture.md
│   ├── Testing.md
│   ├── ErrorHandling.md
│   ├── PatternIndex.md
│   └── TechnologyIndex.md
├── PROJECT_RULES.md
└── README.md
```

## Architecture Philosophy

Pattern logic should be implemented as plain C# whenever Unity-specific functionality is not required.

Preferred dependency direction:

```text
Demo / Unity Presentation
          ↓
Pattern Implementation
          ↓
Pure C# Logic
```

MonoBehaviour should be used for responsibilities that genuinely require Unity features such as:

- Unity lifecycle
- Inspector configuration
- GameObject behaviour
- Transform manipulation
- Physics
- Scene integration
- Runtime visualisation
- Input integration

The project avoids turning every class into a MonoBehaviour by default.

## Module Independence

Every pattern module should remain understandable and runnable independently.

A module should not require another pattern module in order to demonstrate its core idea.

Shared infrastructure is allowed only when it is generic and does not hide the pattern being demonstrated.

For example:

- State should remain understandable without Event Bus
- Command should remain understandable without Dependency Injection
- Object Pool should remain understandable without a factory abstraction
- Observer should remain understandable without Service Locator

Advanced examples may combine patterns later, but the base modules remain independent.

## Educational Structure

Each pattern module should demonstrate:

1. The problem
2. A naive or tightly coupled approach where useful
3. Why that approach becomes difficult to maintain or extend
4. The pattern-based solution
5. A runnable visual demo
6. Input and configuration validation
7. Error handling
8. Automated tests
9. When to use the pattern
10. When not to use the pattern
11. Related patterns

Patterns are not added simply for the sake of using them.

Every pattern should solve a clear problem.

## Module Standard

Every completed pattern module should include:

- Pattern implementation
- Built-in Unity visual demo
- Problem explanation
- Naive solution where educationally useful
- Pattern-based solution
- Pure C# separation where appropriate
- Input validation
- Configuration validation
- Error handling
- Meaningful logging where needed
- EditMode tests
- PlayMode tests where applicable
- Documentation
- Demo controls
- Usage guidance
- Related-pattern references

The complete development standard is defined in [PROJECT_RULES.md](PROJECT_RULES.md).

## Testing Philosophy

The project prefers fast, deterministic, behaviour-focused tests.

Pure C# and pattern logic should normally be covered with EditMode tests.

PlayMode tests should be used only when behaviour genuinely depends on Unity runtime systems.

Typical PlayMode scenarios include:

- GameObject lifecycle
- MonoBehaviour lifecycle
- Rigidbody
- Rigidbody2D
- Collider
- Collider2D
- Trigger interaction
- Physics
- Coroutines
- Runtime component interaction
- Scene behaviour
- Unity object destruction

The goal is meaningful behavioural coverage rather than pursuing 100% line coverage.

### Minimum Test Categories

Each module should consider at least:

- Happy path
- Invalid input
- Boundary cases
- Lifecycle behaviour where applicable

Examples include:

- Null dependencies
- Zero values
- Negative values
- Empty collections
- Maximum values
- Repeated calls
- Subscribe and unsubscribe
- Enter and exit
- Acquire and release
- Enable and disable
- Create and destroy

### Deterministic Tests

Tests should produce repeatable results.

When needed, nondeterministic dependencies should be abstracted.

Examples:

- Random values
- Time
- Input
- External state

## Error Handling Philosophy

The project distinguishes between programmer or configuration errors and expected runtime conditions.

### Programmer or Configuration Errors

Examples:

- Missing required dependency
- Invalid constructor argument
- Unsupported instruction
- Invalid internal state
- Impossible state transition
- Broken object configuration

These should generally fail fast and provide clear diagnostic information.

Typical exception types include:

- `ArgumentNullException`
- `ArgumentOutOfRangeException`
- `InvalidOperationException`

Unity Inspector configuration may also be validated with:

- `RequireComponent`
- `Min`
- `Range`
- `OnValidate`
- Initialization-time checks

### Expected Runtime Conditions

Examples:

- No target is currently available
- No nearby entity was found
- Command history is empty
- An optional object is absent

These should generally be handled gracefully.

Where appropriate, APIs may use forms such as:

- `TryGet...`
- `TryFind...`
- `TryExecute...`

Expected runtime states should not be converted into exceptions unnecessarily.

## Logging Philosophy

Logs should provide useful context.

Use:

- `Debug.Log` for meaningful demo information
- `Debug.LogWarning` for suspicious but recoverable conditions
- `Debug.LogError` when a Unity component cannot operate correctly
- Exceptions for broken API contracts and programmer errors

Temporary logs and meaningless messages should not remain in completed modules.

A completed module should produce:

```text
0 unexpected errors
0 unexpected warnings
```

## Assembly Structure

The project initially uses three main assemblies:

```text
Fotbiler.UnityDesignPatterns.Runtime

Fotbiler.UnityDesignPatterns.Tests.EditMode

Fotbiler.UnityDesignPatterns.Tests.PlayMode
```

Editor-only demo builders live in the separate editor assembly under `Assets/_Project/Editor`.

This gives useful compilation boundaries without creating unnecessary assembly-definition fragmentation for every pattern.

## Namespace Standard

Root namespace:

```text
Fotbiler.UnityDesignPatterns
```

Pattern namespaces:

```text
Fotbiler.UnityDesignPatterns.<PatternName>
```

Test namespaces:

```text
Fotbiler.UnityDesignPatterns.Tests.<PatternName>
```

## Pattern Roadmap

The project currently plans to demonstrate 41 design-pattern and game-architecture examples.

The roadmap intentionally includes classical GoF patterns, game-programming patterns, architectural patterns, and practical Unity/game-development idioms. `08 — Simple Factory` is a practical creational idiom and is intentionally distinct from the GoF `Factory Method` and `Abstract Factory` patterns.

### Phase 1 — Fundamentals

- [x] 01 — Component
- [x] 02 — Singleton
- [x] 03 — Observer
- [x] 04 — Event Bus
- [x] 05 — State
- [x] 06 — Strategy
- [x] 07 — Command

### Phase 2 — Object Creation

- [x] 08 — Simple Factory
- [x] 09 — Factory Method
- [x] 10 — Abstract Factory
- [x] 11 — Prototype
- [x] 12 — Builder
- [x] 13 — Object Pool

### Phase 3 — Structural Patterns

- [ ] 14 — Flyweight
- [ ] 15 — Type Object
- [ ] 16 — Decorator
- [ ] 17 — Adapter
- [ ] 18 — Facade
- [ ] 19 — Proxy
- [ ] 20 — Bridge
- [ ] 21 — Composite

### Phase 4 — Behavioral Patterns

- [ ] 22 — Chain of Responsibility
- [ ] 23 — Mediator
- [ ] 24 — Memento
- [ ] 25 — Iterator
- [ ] 26 — Interpreter
- [ ] 27 — Visitor
- [ ] 28 — Template Method

### Phase 5 — Game Programming and Architecture

- [ ] 29 — Subclass Sandbox
- [ ] 30 — Event Queue
- [ ] 31 — Service Locator
- [ ] 32 — Dependency Injection
- [ ] 33 — MVC
- [ ] 34 — MVP
- [ ] 35 — Dirty Flag
- [ ] 36 — Spatial Partition
- [ ] 37 — Data Locality
- [ ] 38 — Update Method
- [ ] 39 — Game Loop
- [ ] 40 — Double Buffer
- [ ] 41 — Bytecode

## Planned Demo Summary

| # | Pattern | Primary Demo |
|---|---|---|
| 01 | Component | Actor split into movement, health and visual components |
| 02 | Singleton | Global game clock |
| 03 | Observer | Health changes notify independent listeners |
| 04 | Event Bus | Independent systems react to game events |
| 05 | State | Enemy Idle, Patrol, Chase and Attack states |
| 06 | Strategy | Runtime-switchable firing algorithms |
| 07 | Command | Move commands with Undo and Replay |
| 08 | Simple Factory | Primitive enemy creation from one centralized creation API |
| 09 | Factory Method | Specialized primitive spawners |
| 10 | Abstract Factory | Consistent families of primitive objects |
| 11 | Prototype | Clone configured objects |
| 12 | Builder | Construct a robot from primitive parts |
| 13 | Object Pool | Reusable projectile objects |
| 14 | Flyweight | Shared configuration across many objects |
| 15 | Type Object | Data-driven entity types |
| 16 | Decorator | Stackable projectile behaviours |
| 17 | Adapter | Incompatible movement APIs behind one interface |
| 18 | Facade | One battle-start API coordinates multiple systems |
| 19 | Proxy | Controlled access to another object |
| 20 | Bridge | Weapon abstraction separated from firing implementation |
| 21 | Composite | Soldiers and squads share a common operation |
| 22 | Chain of Responsibility | Shield, armor and health damage processing |
| 23 | Mediator | UI controls communicate through a mediator |
| 24 | Memento | Save and restore primitive transforms |
| 25 | Iterator | Custom traversal of entity collections |
| 26 | Interpreter | MOVE, TURN and FIRE command language |
| 27 | Visitor | Operations across multiple unit types |
| 28 | Template Method | Shared AI algorithm skeleton |
| 29 | Subclass Sandbox | Abilities built from protected base operations |
| 30 | Event Queue | Sequential event processing |
| 31 | Service Locator | Services resolved through a registry |
| 32 | Dependency Injection | Controller receives dependencies externally |
| 33 | MVC | Simple health Model, View and Controller |
| 34 | MVP | Simple health Model, View and Presenter |
| 35 | Dirty Flag | Recalculate expensive data only after changes |
| 36 | Spatial Partition | Brute-force versus grid neighbour search |
| 37 | Data Locality | Object-oriented versus contiguous-data simulation |
| 38 | Update Method | Per-object versus centralized ticking |
| 39 | Game Loop | Custom fixed-step simulation |
| 40 | Double Buffer | Conway's Game of Life |
| 41 | Bytecode | Small virtual machine controlling a robot |

## Development Workflow

Every module follows the same quality flow:

```text
Problem
  ↓
Design
  ↓
Implementation
  ↓
Validation
  ↓
EditMode Tests
  ↓
PlayMode Tests
  ↓
Documentation
  ↓
Review
  ↓
Commit and Push
```

Git commit, push, merge, and other repository write operations are normally performed by the repository owner after review.

## Definition of Done

A pattern module is considered complete only when:

- [ ] Pattern implementation is complete
- [ ] Built-in Unity visual demo exists
- [ ] Demo scenario and presentation are meaningfully differentiated from previous pattern demos where practical
- [ ] Appropriate built-in Unity features are used when they improve the educational example
- [ ] Problem and solution are clear
- [ ] Pure C# separation is used where appropriate
- [ ] Input and configuration validation are implemented
- [ ] Error handling is appropriate
- [ ] EditMode tests exist
- [ ] PlayMode tests exist when applicable
- [ ] All tests pass
- [ ] No unexpected Console errors exist
- [ ] No unexpected Console warnings exist
- [ ] Documentation is complete
- [ ] Demo controls are documented
- [ ] Changes are reviewed before commit
- [ ] Changes are committed and pushed by the repository owner

## Current Status

Project foundation is complete.

Completed modules:

- [x] 01 — Component Pattern
- [x] 02 — Singleton Pattern
- [x] 03 — Observer Pattern
- [x] 04 — Event Bus Pattern
- [x] 05 — State Pattern
- [x] 06 — Strategy Pattern
- [x] 07 — Command Pattern
- [x] 08 — Simple Factory
- [x] 09 — Factory Method
- [x] 10 — Abstract Factory
- [x] 11 — Prototype
- [x] 12 — Builder
- [x] 13 — Object Pool

Next module:

**14 — Flyweight**

For the canonical roadmap, see [Documentation/PatternIndex.md](Documentation/PatternIndex.md).
