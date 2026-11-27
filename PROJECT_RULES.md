# Unity Software Engineering — Project Rules

These rules apply to all 214 core modules and to the applicable work in setup and optional projects. Use the [learning sequence and subject catalog](Documentation/MasterRoadmap.md#learning-path) for lesson order and the demo target, the [delivery plan](Documentation/DeliveryPlan.md) for dependencies and the [acceptance ledger](Documentation/ModuleStatus.md) for module status. The [episode workflow](Documentation/Codex/EPISODE-WORKFLOW.md) governs one small teaching task at a time.

## 1. Project Scope

- The course builds from C# fundamentals to data structures, game systems, tooling and production through small Unity and C# examples.
- Modules must not depend on games or projects developed outside this repository.
- No third-party art assets are used.
- Visual examples use Unity primitives and built-in systems such as:
  - Cube, Sphere, Capsule, Cylinder, Plane and Quad
  - SpriteRenderer
  - Rigidbody and Rigidbody2D
  - Collider and Collider2D
  - Canvas and Unity UI
  - LineRenderer and TrailRenderer
  - ParticleSystem
  - Camera
  - Light
  - Gizmos
- ScriptableObject may be used where it makes authored data or configuration clearer.

## 2. Module Independence

Core examples must run from their documented starting state. Name any required data, package, fixture or earlier checkpoint. Keep shared infrastructure small enough for the learner to follow the concept. Optional integration projects identify the modules they combine.

## 3. Educational Structure

For each episode, name one question and an outcome the learner can reproduce. For a behavior change, demonstrate the input, the observed result and a relevant test. A setup lesson may end at a verified tool observation, a pure C# lesson at a test and an Editor lesson at a visible tool operation. A gameplay module uses the catalog's scene and platform.

Across the module, document the problem, implementation, trade-offs, error cases, tests and when to use the technique. A pattern lesson should also explain the difficulty it addresses and, where helpful, show the simpler approach first.

## 4. Code Structure

Prefer pure C# for domain and pattern logic when Unity-specific behaviour is not required.

Use MonoBehaviour only for responsibilities that genuinely need Unity features such as:

- Unity lifecycle
- GameObject and Transform
- Physics
- Scene objects
- Inspector configuration
- Presentation
- Input integration

Avoid unnecessary coupling to global Unity APIs inside core logic.

## 5. Single Responsibility

Classes should have focused responsibilities.

Avoid large MonoBehaviour classes that combine:

- Input
- Movement
- Health
- UI
- Audio
- Visual feedback
- Persistence
- State management

Separate these responsibilities when doing so improves clarity and testability.

## 6. Input and Configuration Validation

Invalid configuration must be detected as early as practical.

Use appropriate techniques such as:

- ArgumentNullException
- ArgumentOutOfRangeException
- InvalidOperationException
- RequireComponent
- Min
- Range
- OnValidate
- Awake-time validation

Do not silently ignore configuration errors.

## 7. Error Handling

Differentiate between programmer errors and expected runtime states.

### Programmer or configuration errors

Fail fast and provide useful diagnostic information.

Examples:

- Missing required dependency
- Invalid constructor argument
- Unsupported instruction
- Impossible internal state

### Expected runtime states

Handle gracefully.

Examples:

- No target currently available
- Empty command history
- No nearby entity found

Prefer APIs such as TryGet, TryFind or explicit result values when failure is an expected outcome.

## 8. Logging

Logs must provide useful context.

Use:

- Debug.Log for meaningful demo information
- Debug.LogWarning for suspicious but recoverable configuration
- Debug.LogError when a Unity component cannot operate correctly
- Exceptions for broken API contracts and programmer errors

Do not leave temporary or meaningless debug logs in completed modules.

A completed module must not produce unexpected Console errors or warnings.

## 9. Tests

Every module that implements behavior must have automated tests for that behavior. A read-only inventory episode records the actual checks specified in its brief.

Evaluate at least:

- Happy path
- Invalid input
- Boundary cases
- Lifecycle behaviour where applicable

Prefer EditMode tests for pure C# logic.

Use PlayMode tests only when Unity runtime behaviour is required, including:

- GameObject lifecycle
- Physics
- Coroutines
- Scene behaviour
- MonoBehaviour
- Unity object destruction
- Runtime component interaction

Tests must be deterministic.

Abstract randomness, time or other global behaviour when necessary for deterministic tests.

## 10. Test Quality

Meaningful behavioural coverage is more important than achieving 100% line coverage.

Core pattern logic should receive strong automated coverage.

Presentation-only code should be tested when failure would affect the correctness of the demonstration.

## 11. Documentation

For a completed module use the [module documentation template](Documentation/Codex/Templates/MODULE-DOC.md). A design pattern additionally documents:

- Problem
- Naive Solution
- Pattern Solution
- Demo
- Structure
- How It Works
- Error Handling
- Tests
- When to Use
- When Not to Use
- Related Patterns

## 12. Naming

Existing pattern code uses `Fotbiler.UnityDesignPatterns.<PatternName>` and `Fotbiler.UnityDesignPatterns.Tests.<PatternName>` in its tests. Preserve these names and references when working with the historical scenes. New module code follows `Fotbiler.UnitySoftwareEngineering.<Category>.<Module>` as described in [Engineering Standards](Documentation/EngineeringStandards.md).

Roadmap and module names should be unambiguous. Use `Simple Factory` for the centralized creation idiom demonstrated by module 08, and reserve `Factory Method` and `Abstract Factory` for their distinct patterns.

## 13. Git Quality Gate

Do not treat a module as complete until its implementation, tests and documentation are complete.

Commits should represent meaningful milestones.

The main branch should remain in a working state.

## 14. Definition of Done

The owner accepts a core module after the following evidence is available. An individual episode can reach owner review earlier.

- [ ] The implementation and demonstration meet the specific criterion in the module's catalog row. Gameplay demos document controls, expected behavior and reset. Pure C# and Editor lessons show the appropriate test, trace or tool.
- [ ] The problem, design choices, appropriate separation of logic and presentation, input validation and error handling are documented.
- [ ] The project compiles. Required EditMode and applicable PlayMode tests pass, with actual results recorded. A failed required check blocks acceptance. Unexpected Console errors and warnings are resolved.
- [ ] The [primary target](Documentation/PlatformDemoStandards.md) has the required evidence. Document why any check is inapplicable. If a required check could not run, record the blocker.
- [ ] The reviewer can reproduce the result from the recorded revision, controls and evidence. An independent reviewer has examined the change. The owner records the acceptance decision in the ledger and controls commit, push and merge unless explicitly delegated.

## 15. Episode review and module acceptance

1. For the authorized episode, collect the changed files, the commands and actual results, a reproducible demonstration and Turkish recording notes. A documentation-only lesson records its document or tool checks.
2. Inspect the diff and untracked files, run `git diff --check` and obtain independent review. Fix findings and repeat the affected verification.
3. Submit the episode handoff. Wait for the owner before moving to the next episode. Record any outstanding module-level gates.
4. When all the module criteria are met, update [Module Status](Documentation/ModuleStatus.md) with the owner's decision and supporting evidence. If later evidence invalidates that decision, record the reason, affected check and next action there. Use the [pattern archive](Documentation/PatternIndex.md) to find earlier scenes and their guides.

## 16. Demo Variety and Unity Feature Coverage

Pattern clarity remains the highest priority, but the project should also demonstrate a broad range of Unity capabilities across the complete pattern collection.

Do not default every module to the same interaction model such as pressing a key to change the color or scale of a primitive.

When planning a new pattern, deliberately consider:

1. A game scenario different from recent modules.
2. A Unity feature that naturally supports the pattern.
3. A visual or interactive presentation that makes the pattern easier to understand.

Examples of built-in Unity capabilities that should be distributed across the project where appropriate include:

- Animator and animation clips
- AnimationCurve
- ParticleSystem
- Camera movement and cinematic sequencing
- AudioSource
- Rigidbody and Rigidbody2D
- Collider, Collider2D and triggers
- Raycasts
- LineRenderer
- TrailRenderer
- Light
- Canvas and Unity UI
- Coroutines
- ScriptableObject
- SpriteRenderer
- Gizmos
- Physics
- Built-in materials and shaders
- Runtime object creation and destruction
- Scene and GameObject lifecycle

Both 2D and 3D examples should be used across the project when appropriate.

Game scenarios should also vary. Examples may include:

- Action
- Shooter
- Platformer
- RPG
- Strategy
- Tower defense
- Puzzle
- Racing
- Survival
- Inventory
- Dialogue
- AI
- Combat
- Environment systems
- UI systems

A Unity feature must not be added merely for spectacle.

The feature should reinforce the pattern or make its behaviour easier to observe.

External packages are allowed when they provide meaningful production-oriented learning value.

Packages must not be added only for spectacle or convenience.

Every added dependency should:

- Have a clear educational purpose
- Be actively maintained or deliberately selected
- Have a compatible license
- Be version-pinned where practical
- Be documented
- Be justified by the pattern or demo using it

The core concept of a design pattern must not be hidden behind a package or framework.

Prefer Unity official packages when they solve the requirement well.

Third-party production libraries such as UniTask, R3 and dependency injection frameworks may be used selectively when they demonstrate realistic Unity architecture.

Examples of technologies that may be used where appropriate include:

- Addressables
- Input System
- Cinemachine
- Timeline
- AI Navigation
- Splines
- Localization
- Burst
- Collections
- Jobs
- UniTask
- R3
- Dependency injection frameworks

For cinematic demonstrations, built-in Camera, Animator and AnimationCurve are valid options, but official tools such as Cinemachine and Timeline may also be used when they materially improve the educational example.

For visual effects, ParticleSystem, LineRenderer, TrailRenderer, materials and lights should be used where appropriate. Additional Unity visual technologies may also be introduced when they serve a clear educational purpose.

Before implementing a new pattern, briefly compare its planned demo with recent modules and avoid unnecessary repetition.

The pattern completion audit should verify both correctness and whether the demo contributes useful variety to the overall project.


## 17. Historical examples and dependencies

- P01–P13 are earlier implementations. Evaluate a proposed reuse in the relevant authorized lesson against the new demo, platform and evidence. Preserve existing GUIDs and check references before an approved migration. P14–P41 can be built directly from the catalog.
- Use the prerequisites in the [delivery plan](Documentation/DeliveryPlan.md). Record target-specific evidence using the [platform standards](Documentation/PlatformDemoStandards.md) and pin dependencies according to [Engineering Standards](Documentation/EngineeringStandards.md). Use isolated package profiles when needed.
