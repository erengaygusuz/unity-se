# Testing — Existing Pattern Baseline

This guide explains the test choices in the P01–P13 examples. Use each new module's catalog row to identify its required behaviour and primary platform. Acceptance also requires recorded results for the applicable checks. [Module catalog](MasterRoadmap.md#catalog) · [Engineering standards](EngineeringStandards.md) · [Platform and demo standards](PlatformDemoStandards.md)

## Goal

Tests verify behaviour, contracts, boundary conditions and failure handling.

The project does not pursue coverage percentages for their own sake.

## Choosing the test mode

Start with EditMode tests for pure C# behaviour that can run without a Unity scene. Use PlayMode for claims that depend on a frame, the scene lifecycle or runtime interaction. A claim about the target player also needs evidence from that target. For example, the P07 Command demo can have an EditMode assertion for undo, a PlayMode check for replay cancellation, and a Web build run for its intended browser controls.

## EditMode Tests

Use EditMode tests for:

- Pure C# classes
- State transitions
- Strategy selection
- Command execution and undo
- Factory behaviour
- Memento snapshots
- Interpreter logic
- Bytecode execution
- Dirty Flag behaviour
- Event registration logic
- Builder validation
- Collection traversal
- Data transformation
- Input validation

These tests should normally be fast and deterministic.

## PlayMode Tests

Use PlayMode tests when behaviour genuinely requires Unity runtime functionality.

Examples:

- GameObject lifecycle
- MonoBehaviour
- Rigidbody
- Rigidbody2D
- Collider
- Collider2D
- Trigger behaviour
- Coroutine execution
- Runtime component interaction
- Unity object destruction
- Scene-level behaviour

Do not move pure calculations into PlayMode tests unnecessarily.

## Minimum Test Categories

Every module should consider the following categories.

### Happy Path

Verify expected normal behaviour.

### Invalid Input

Verify that invalid data is rejected or handled according to the API contract.

### Boundary Cases

Examples:

- Zero
- Empty collections
- Minimum values
- Maximum values
- Overkill damage
- Repeated calls
- First and last item
- Duplicate registration

### Lifecycle

Where applicable, verify:

- Subscribe and unsubscribe
- Enter and exit
- Acquire and release
- Enable and disable
- Create and destroy
- Initialize and dispose

## Deterministic Tests

Tests should produce repeatable results.

Avoid directly embedding nondeterministic dependencies into core logic when those dependencies matter to the test.

Examples that may require abstraction:

- Random values
- Time
- Input
- External state

Possible abstractions include:

```text
IRandomProvider
ITimeProvider
IInputReader
```

Do not introduce abstractions mechanically. Add them when they make a meaningful behaviour testable.

## Naming

Prefer descriptive test names that explain the scenario and expected result.

Good:

```text
TakeDamage_WhenDamageExceedsCurrentHealth_ClampsHealthToZero
```

Poor:

```text
DamageTest1
```

A useful naming style is:

```text
MethodOrBehaviour_WhenCondition_ExpectedResult
```

## Assertions

Prefer assertions that clearly express intent.

Examples:

```csharp
Assert.That(value, Is.EqualTo(expected));
Assert.That(instance, Is.SameAs(expected));
Assert.That(collection, Has.Count.EqualTo(3));
Assert.Throws<ArgumentOutOfRangeException>(() => ...);
```

Avoid overly broad assertions that make failures difficult to diagnose.

## Logging Tests

When a Unity component intentionally reports a configuration error, PlayMode tests may verify the expected log with Unity Test Framework log assertions.

Do not suppress unexpected logs merely to make tests pass.

## Foundation Smoke Tests

The EditMode fixture executes a single NUnit assertion. The PlayMode fixture creates a GameObject, waits one frame and checks that the object exists and is active. A passing run establishes that the relevant runner executed that fixture on the recorded checkout. [EditMode fixture](../Assets/_Project/Tests/EditMode/FoundationSmokeTests.cs) · [PlayMode fixture](../Assets/_Project/Tests/PlayMode/FoundationPlayModeSmokeTests.cs)

M00-E01 inventoried the environment. Its handoff records compilation, EditMode, PlayMode and platform smoke as unrun in that episode. M00-E04 owns the baseline compile and test run. Capture the Unity version, source checkpoint, command, logs, XML counts and failures when the run takes place. [M00-E01 evidence and handoff location](Episodes/README.md#m00-e01) · [M00 task sequence](../FIRST-TASK.md)

## Coverage

Meaningful behavioural coverage is preferred over 100% line coverage.

Target the code that represents:

- Pattern behaviour
- Contracts
- State transitions
- Error handling
- Edge cases

Presentation-only code should be tested when its failure would make the demo incorrect or misleading.

## Test Completion Rule

A pattern module is not complete when:

- Tests fail
- Unexpected warnings occur
- Unexpected errors occur
- Important invalid-input behaviour is untested
- Runtime lifecycle behaviour is assumed but not verified

Record actual results against the tested checkpoint. The module ledger records acceptance after the applicable behaviour, platform, review and owner approval requirements are met. [Module status](ModuleStatus.md)
