# Testing — Existing Pattern Baseline

For revision-3 acceptance, platform smoke tests, algorithm invariants, benchmark evidence and CI requirements see [Engineering Standards](EngineeringStandards.md) and [Platform and Demo Standards](PlatformDemoStandards.md). The historical tests have not been rerun by the roadmap update.

## Goal

Tests verify behaviour, contracts, boundary conditions and failure handling.

The project does not pursue coverage percentages for their own sake.

## Test Pyramid

Prefer:

```text
        PlayMode
       /        \
      / EditMode \
     /____________\
       Pure C#
```

Most pattern logic should be testable without running a Unity scene.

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

The project includes foundation tests verifying that both EditMode and PlayMode test infrastructure are operational before pattern modules are implemented.

These tests should remain small and stable.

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

All relevant tests must be green before the module is considered complete.
