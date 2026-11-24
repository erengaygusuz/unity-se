# Unity Software Engineering — Project Rules

These rules define the baseline quality standard for every pattern module. Revision 3 extends them to all 214 engineering modules. See the precedence and re-audit policy below.

## 1. Project Scope

- The project demonstrates software design patterns through small, independent Unity modules.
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
- ScriptableObject may be used where it improves the pattern example.

## 2. Module Independence

Each pattern must be understandable and runnable independently.

A module must not require another pattern module to function.

Shared infrastructure is allowed only when it is generic and does not hide the pattern being demonstrated.

## 3. Educational Structure

Each module should demonstrate:

1. The problem
2. A naive or tightly coupled approach where useful
3. Why that approach becomes problematic
4. The pattern-based solution
5. A runnable visual demo
6. Tests
7. Error handling
8. Usage guidance

The pattern must solve a visible or understandable problem. Patterns must not be added only for the sake of using them.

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

Every pattern must have automated tests.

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

Every pattern must include documentation covering:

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

Root namespace:

`Fotbiler.UnityDesignPatterns`

Pattern namespaces should follow:

`Fotbiler.UnityDesignPatterns.<PatternName>`

Tests should use:

`Fotbiler.UnityDesignPatterns.Tests.<PatternName>`

Roadmap and module names should be unambiguous. Use `Simple Factory` for the centralized creation idiom demonstrated by module 08, and reserve `Factory Method` and `Abstract Factory` for their distinct patterns.

## 13. Git Quality Gate

Do not treat a module as complete until its implementation, tests and documentation are complete.

Commits should represent meaningful milestones.

The main branch should remain in a working state.

## 14. Definition of Done

A pattern module is complete only when:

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
- [ ] Roadmap and README status are synchronized
- [ ] Changes are reviewed before commit
- [ ] Changes are committed and pushed by the repository owner

## 15. Pattern Completion Audit

Before a pattern is marked complete, the project rules must be reviewed against the actual implementation.

The audit is mandatory.

Before changing a pattern checkbox from `[ ]` to `[x]`:

1. Re-read this `PROJECT_RULES.md`.
2. Verify every relevant item in the Definition of Done against the actual module.
3. Verify that all required documentation sections exist.
4. Run all relevant EditMode tests.
5. Run all relevant PlayMode tests.
6. Manually verify the demo controls and expected visual behaviour.
7. Confirm there are no unexpected Console errors or warnings.
8. Run `git diff --check`.
9. Review `git status` and the complete diff before commit.
10. Only then mark the pattern complete in `Documentation/PatternIndex.md`.
11. Update the README roadmap, completed-module list and next-module label so they match `Documentation/PatternIndex.md`.
12. Run `git diff --check` again and review the final documentation/status diff before commit.

Do not begin the next pattern until the previous pattern passes this audit.

If a missing requirement is discovered after a pattern was already marked complete, return its roadmap checkbox to `[ ]` until the gap is fixed and the audit passes again.

Commit and push operations are always performed by the repository owner.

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


## 17. Revision 3 — Expanded curriculum and precedence

- [Master Roadmap](Documentation/MasterRoadmap.md), [Delivery Plan](Documentation/DeliveryPlan.md), [Engineering Standards](Documentation/EngineeringStandards.md), [Platform and Demo Standards](Documentation/PlatformDemoStandards.md) and [Module Status](Documentation/ModuleStatus.md) extend these rules. For new scope, platform evidence, status and learning order, revision 3 takes precedence over older pattern-only wording. Existing quality requirements remain unless not applicable with documented reason.
- The owner authorizes retain/refactor/rebuild decisions for existing modules: P01–P13 require new acceptance evidence. P14–P41 external drafts may be regenerated. No old checkmark is proof of revision-3 completion. Do not delete existing assets or change GUIDs without reference audit.
- Stable IDs are not execution order. Follow the eight-level prerequisite order in Master Roadmap and Delivery Plan rather than strictly ascending pattern IDs. Complete each module gate before a dependent module. Keep independent work isolated and reviewed. Owner performs code commits, push and merge; this documentation branch is an explicitly requested planning change.
- All module categories follow the acceptance ledger. Editor-only units need no player build when justified. Web, Android, iOS and desktop support must be verified independently; planned target is not proof. Actual player/Unity evidence is required when applicable. If unavailable, record BLOCKED and do not accept.
- Do not add every library to the baseline project; use pinned dependencies and isolated profiles where necessary. No third-party art, no production credentials, no unsupported claims.
