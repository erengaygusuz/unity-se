# Error Handling

## Principle

An error should be handled according to what kind of failure it represents.

Not every unusual condition is an exception, and not every invalid configuration should be silently ignored.

## Programmer Errors

Examples:

- Null required dependency
- Invalid constructor argument
- Unsupported operation
- Impossible internal state
- Invalid transition required by an API contract

Prefer fail-fast behaviour.

Typical exceptions include:

```text
ArgumentNullException
ArgumentOutOfRangeException
InvalidOperationException
ArgumentException
```

## Expected Runtime Conditions

Examples:

- No target is currently available
- No nearby object was found
- Undo history is empty
- Optional object is absent
- Pool currently has no inactive objects and is allowed to grow

These are normally not exceptional.

Prefer explicit APIs such as:

```text
TryGet...
TryFind...
TryExecute...
```

or explicit result values representing the outcome.

## Unity Configuration Errors

Detect invalid Inspector configuration as early as practical.

Available mechanisms include:

- RequireComponent
- Min
- Range
- OnValidate
- Awake-time validation

If a component cannot function without a dependency, do not silently continue in an invalid state.

Where appropriate:

1. Log a contextual error
2. Disable the affected component
3. Prevent repeated errors every frame

## Silent Failure

Avoid patterns such as:

```csharp
if (dependency == null)
{
    return;
}
```

when the dependency is mandatory.

This hides configuration problems and makes debugging more difficult.

## Fail Fast

Fail fast when continuing would violate the API contract or leave the object in an invalid internal state.

Example:

```csharp
public Health(int maximum)
{
    if (maximum <= 0)
    {
        throw new ArgumentOutOfRangeException(nameof(maximum));
    }
}
```

## Graceful Handling

Gracefully handle valid runtime outcomes.

Example:

```csharp
if (!targetSelector.TryFindTarget(out var target))
{
    return;
}
```

No target being available is not necessarily an error.

## Logging

Use contextual messages.

Good:

```text
[EnemyFactory] No definition registered for type 'Heavy'.
```

Poor:

```text
Error
```

When logging from a MonoBehaviour, pass the Unity object as context when useful so the object can be selected from the Console.

## Logging Levels

### Debug.Log

Use for meaningful demo information when it helps explain behaviour.

### Debug.LogWarning

Use for suspicious but recoverable situations.

### Debug.LogError

Use when a Unity component cannot operate correctly because of scene or Inspector configuration.

### Exception

Use primarily for broken API contracts and programmer errors in core logic.

## Validation Timing

Prefer validation at the earliest useful point.

Examples:

- Constructor for pure C# objects
- Awake for runtime Unity dependencies
- OnValidate for editor-visible configuration feedback
- Factory creation boundary for invalid creation requests

Avoid validating the same required reference every frame.

## Error Messages

Messages should identify:

- The failing system
- The invalid value or missing dependency when useful
- What was expected

Example:

```text
[ProjectilePool] Initial capacity must be greater than zero. Received: 0.
```

## Expected Console State

A completed module should produce:

```text
0 unexpected errors
0 unexpected warnings
```

Intentional logs used for teaching should be clearly documented.

## Testing Error Handling

Error handling itself should be tested.

Examples:

- Invalid constructor arguments throw the expected exception
- Missing required Unity configuration emits the expected log
- Component disables itself after unrecoverable setup failure
- Boundary values do not corrupt internal state
- Expected runtime absence does not throw
