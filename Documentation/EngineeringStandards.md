# Engineering Standards

Apply these standards to the specific behavior in the [catalog](MasterRoadmap.md#catalog). The [project rules](../PROJECT_RULES.md) define acceptance, and the [platform standards](PlatformDemoStandards.md) describe what to collect from the target. The [architecture section](#architecture) explains how domain code, Unity presentation and tests should depend on each other.

## Project layout and boundaries
The Unity project opens at the repository root. Keep `Assets/`, `Packages/` and `ProjectSettings/` there.

| New work | Location or dependency rule |
|---|---|
| Module logic | `Assets/_Project/Runtime/<Category>/<ID>_<Name>/`. Categories include Foundations, Patterns, Technologies, Architectures, DataStructures, Algorithms, Gameplay, Mobile, Optimization, LiveOps and Capstones. Group algorithms under Sorting, Searching, Graph, DesignTechniques or GameAlgorithms. |
| Unity presentation and content | Presenters depend on domain logic. Put scenes and materials under `Assets/_Project/Demos/<Kind>/<Category>/`. |
| Editor tools | `Assets/_Project/Editor/<Category>/`. Editor code may reference runtime assemblies. Runtime code must build without Editor assemblies. |
| Verification | Separate EditMode, PlayMode and performance suites. Test assemblies reference their subject. Record outputs using the [toolchain guide](Codex/TOOLCHAIN.md). |

Keep shared Core responsibilities small. Use `noEngineReferences` for pure C# assemblies where feasible. Introduce assembly definitions for real dependency boundaries and avoid cycles. Use `Fotbiler.UnitySoftwareEngineering.<Category>.<Module>` for module code. Match file and class names. Introduce interfaces where callers benefit from their contract.

## Code quality
Readable PascalCase types/methods, camelCase locals/private fields consistent with existing style, explicit visibility, focused classes, validated public API, read-only immutable data when appropriate. Constructor injection for pure C#; explicit composition root for MonoBehaviour graphs; serialize only necessary references. Avoid global state, magic numbers and hidden service lookups except in educational demonstrations of those approaches. Avoid allocations/logging in hot paths without evidence. No async void except documented UI handlers with observed exceptions; cancel tasks/subscriptions on lifetime end. Release handles, native collections, jobs, pooled objects, listeners, input actions and owned Unity objects predictably. Avoid mutating authored ScriptableObjects at runtime. Respect main-thread Unity API access. No overengineering.

## Algorithms and data structures
Pure C# implementation, input domain and comparer/equality contract, pseudocode, invariants and correctness argument, best/average/worst time and auxiliary memory complexity with assumptions. Separate algorithm core, step-event trace and visualization. Pause/step/reset/speed/seed; large benchmark never retains animation frames. Deterministic tests empty/singleton/duplicates/invalid/boundary and seeded properties; compare against .NET reference or brute force where meaningful. Sorting tests check permutation, sortedness, stability via original indices; distinguish comparisons, writes, swaps and non-comparison operations. Search states sorted precondition and duplicate contract. Graph defines directedness, weights, unreachable values, negative cycles, tie-breaking and heuristic assumptions; validate paths against oracle. Trees validate height/color/order invariants. Spatial methods specify geometry and numeric tolerance. Procedural generators specify seed, termination and failure policy.

## Package governance
No mass install. Document upstream, verified maintenance status, version/tag or commit, license, Unity 6.3 support, target/AOT/IL2CPP constraints, installation, removal, lockfile and transitive dependencies. Use official registry when applicable; pin reproducible versions. T01 Zenject, T02 Extenject and T05 UniRx are legacy study profiles; validate each independently, never install Zenject and Extenject together. Use separate sample Unity projects under Samples/Profiles/<Profile> with independent manifests/lockfiles where package conflicts or render-pipeline requirements make single project unsafe; asmdefs alone do not isolate duplicate package types. Modern DI alternatives taught separately; don't combine multiple containers in a feature unless interoperability is the lesson. For T07, verify the chosen UniTask version, then demonstrate cancellation on scene unload and observation of exceptions. Test AOT/reflection/source generation/native packages on required players. For unsupported targets select alternate profile or document unsupported; do not patch third-party internals casually.

## Test and performance policy
| What the lesson claims | What the review should contain |
|---|---|
| Domain behavior | Named NUnit/EditMode cases, actual counts and results. Exercise boundaries and invariants, use independent oracles where useful and reproduce a bug with a regression test where practical. |
| Runtime interaction | PlayMode evidence for the relevant scene, lifecycle, input or physics behavior. Tear down created objects and subscriptions. Inject the clock or random source and record the seed when the behavior depends on them. |
| The player or visible demo works | Manual smoke steps, expected and observed results, and target-specific evidence. Resolve unexpected Console warnings and errors. For CI, run in a clean licensed Unity environment and preserve XML and logs even on failure. |
| Performance improvement | Show equivalent outputs for the baseline and the change. Warm up and repeat the same data, seed, device and build configuration. Measure the core separately from visualization. |

For a performance claim, report median and appropriate percentiles, allocated bytes and peak or live memory separately. Include CPU/GPU and frame time where relevant. Document the device and frame budget. Mobile measurements come from the actual device.

## Security, operations and delivery
No production credentials, signing keys, tokens, private user data or real purchases/ads in repo. Use fake/sandbox providers for monetization, analytics and LiveOps by default. Consent, minimal event schema, idempotency, offline and retry limits, rollback and compatibility. Web hosting HTTPS/CORS/cache configuration verified for remote content. Versioned artifact, release notes and checksums; test clean clone/package restore. Store generated builds outside source tree. Use semantic versions for releases, not arbitrary commit hash as user-facing version. Create each exact episode-ID branch from main; keep the diff focused, obtain owner review, merge and retain the completed branch unchanged. No force push. Maintain links and status consistently.

## Definition of Done extension
Accept a technical topic when the project rules, its specific catalog criterion and the applicable platform checks are satisfied. For Editor-only modules explicitly mark player tests not applicable with reason; for unavailable target mark blocked rather than pass. Documentation is not implementation. Keep verified evidence under Documentation/Evidence/<ID>/ or linked CI artifacts (no secrets); record episode branch, working-tree state, environment, date, test output, device/build/browser and limitations.

## Architecture

A module starts with a question the learner can answer by changing an input and observing a result. Use its catalog entry for the demonstration, target platform and acceptance criterion. The episode brief selects the single behavior to build in this episode. [Module catalog](MasterRoadmap.md#catalog) · [Episode workflow](Codex/EPISODE-WORKFLOW.md)

### Start with the behavior

For CS01-E01 the question is whether changing the quantity on a copied inventory item also changes the original. A struct with a numeric quantity and a test that reads both quantities are enough to exercise the behavior. CS01-E02 uses a class so the learner can observe two references to one instance. CS01 as a whole has a 2D Web demonstration and a separate player verification target. [C# foundations](MasterRoadmap.md#subject-14)

Keep rules that can run independently of Unity in ordinary C#. Pass the inputs into the operation and make its result inspectable. Add time, random or storage dependencies at the point where a lesson actually needs them.

### Place the code where its dependencies belong

| Responsibility | What belongs there |
|---|---|
| Domain | The state and rules the lesson teaches, including boundary conditions. |
| Unity presentation | Input, scene references, visuals and lifecycle. A presenter sends the user's action to the domain and displays the resulting state. |
| Editor tooling | Authoring, inspectors and validation that run in the Editor. Keep those references out of the player. |
| Tests | Assertions about the subject's public behavior. Select EditMode, PlayMode and target checks according to what the lesson claims. |

Introduce folders and assembly definitions as these boundaries become necessary. Name each module with its stable catalog ID and follow the course namespace and dependency rules. [Engineering standards](EngineeringStandards.md) · [Test guidance](Testing.md)

### Keep the example teachable

The brief identifies the starting files, any technical prerequisites and the result a learner should see. A module can build on a checkpoint from an earlier episode. An integration project records which modules it combines. At handoff, explain which objects own the changing state and where the reviewer can reproduce the result. [Technical prerequisites](Episodes/Prerequisites.md) · [Delivery plan](DeliveryPlan.md)

## Testing

Start with the behavior stated in the episode brief. Name the input, the action and the observable result. Check the module's catalog entry for any additional evidence required at acceptance. [Episode workflow](Codex/EPISODE-WORKFLOW.md) · [Module catalog](MasterRoadmap.md#catalog)

### Choose the check

| Claim | How to check it |
|---|---|
| A rule produces an outcome for a given input | Use NUnit in EditMode. Exercise normal inputs, relevant boundaries and failure cases. |
| A behavior depends on a frame, lifecycle, physics or a scene | Use a PlayMode test that exercises that interaction. Dispose subscriptions and destroy objects created by the test. |
| A build works on the target | Run that build on the named browser, OS or device and repeat the documented inputs. Record the observed output and Console or player logs. |
| A setup lesson identifies a tool or project file | Run the named command or inspect the file on the episode branch. Save the actual observation and environment. |

For the planned CS01-E01 exercise, copy an inventory struct whose quantity is one, change the copy to three and read both values. The assertions should find one in the original and three in the copy. CS01-E02 repeats the operation with two variables that reference one class instance. Both should then read three. The tests answer different questions even though the inputs are identical. [C# learning sequence](MasterRoadmap.md#learn-level-1)

### Make failures reproducible

Name the scenario and expected outcome in each test. Control time, randomness and external state when they affect the result. Define empty input, repeated calls and invalid values according to the module's contract. For lifecycle behavior, exercise acquisition and release and observe the effect after cleanup. If the component intentionally logs an error, assert the expected log and investigate any additional messages. [error handling](#error-handling)

### Record the outcome

In M00-E04, select the EditMode smoke fixture in Test Runner and locate its NUnit assertion. Then select the PlayMode fixture, which creates a GameObject, waits one frame and checks that the object is active. These checks establish that the runners execute tests in their respective modes.

Record the checkout, exact Editor version, commands, process exit codes, fresh XML output and passed, failed and skipped counts. An empty suite means that no test ran. A failed required test or unavailable required environment remains visible in the handoff. [preparation tasks](DeliveryPlan.md#preparation-tasks) · [Toolchain and test commands](Codex/TOOLCHAIN.md)

A later core module reaches acceptance when its tests pass, its catalog and platform criteria are verified, an independent reviewer has reviewed the change and the owner approves. Record the decision and evidence against the completed episode branch. [Platform standards](PlatformDemoStandards.md) · [Module status](ModuleStatus.md)

## Error handling

### Principle

An error should be handled according to what kind of failure it represents.

Not every unusual condition is an exception, and not every invalid configuration should be silently ignored.

### Programmer Errors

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

### Expected Runtime Conditions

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

### Unity Configuration Errors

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

### Silent Failure

Avoid patterns such as:

```csharp
if (dependency == null)
{
    return;
}
```

when the dependency is mandatory.

This hides configuration problems and makes debugging more difficult.

### Fail Fast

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

### Graceful Handling

Gracefully handle valid runtime outcomes.

Example:

```csharp
if (!targetSelector.TryFindTarget(out var target))
{
    return;
}
```

No target being available is not necessarily an error.

### Logging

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

### Logging Levels

#### Debug.Log

Use for meaningful demo information when it helps explain behaviour.

#### Debug.LogWarning

Use for suspicious but recoverable situations.

#### Debug.LogError

Use when a Unity component cannot operate correctly because of scene or Inspector configuration.

#### Exception

Use primarily for broken API contracts and programmer errors in core logic.

### Validation Timing

Prefer validation at the earliest useful point.

Examples:

- Constructor for pure C# objects
- Awake for runtime Unity dependencies
- OnValidate for editor-visible configuration feedback
- Factory creation boundary for invalid creation requests

Avoid validating the same required reference every frame.

### Error Messages

Messages should identify:

- The failing system
- The invalid value or missing dependency when useful
- What was expected

Example:

```text
[ProjectilePool] Initial capacity must be greater than zero. Received: 0.
```

### Expected Console State

A completed module should produce:

```text
0 unexpected errors
0 unexpected warnings
```

Intentional logs used for teaching should be clearly documented.

### Testing Error Handling

Error handling itself should be tested.

Examples:

- Invalid constructor arguments throw the expected exception
- Missing required Unity configuration emits the expected log
- Component disables itself after unrecoverable setup failure
- Boundary values do not corrupt internal state
- Expected runtime absence does not throw
