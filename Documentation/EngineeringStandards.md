# Engineering Standards

Apply these standards to the specific behavior in the [catalog](MasterRoadmap.md#catalog). The [project rules](../PROJECT_RULES.md) define acceptance, and the [platform standards](PlatformDemoStandards.md) describe what to collect from the target. The [architecture guide](Architecture.md) identifies the code and assemblies already present.

## Project layout and boundaries
The Unity project opens at the repository root. Keep `Assets/`, `Packages/` and `ProjectSettings/` there. Preserve existing paths and namespaces until an approved migration.

| New work | Location or dependency rule |
|---|---|
| Module logic | `Assets/_Project/Runtime/<Category>/<ID>_<Name>/`. Categories include Foundations, Patterns, Technologies, Architectures, DataStructures, Algorithms, Gameplay, Mobile, Optimization, LiveOps and Capstones. Group algorithms under Sorting, Searching, Graph, DesignTechniques or GameAlgorithms. |
| Unity presentation and content | Presenters depend on domain logic. Put scenes and materials under `Assets/_Project/Demos/<Kind>/<Category>/`. |
| Editor tools | `Assets/_Project/Editor/<Category>/`. Editor code may reference runtime assemblies. Runtime code must build without Editor assemblies. |
| Verification | Separate EditMode, PlayMode and performance suites. Test assemblies reference their subject. Record outputs using the [toolchain guide](Codex/TOOLCHAIN.md). |

Keep shared Core responsibilities small. Use `noEngineReferences` for pure C# assemblies where feasible. Introduce assembly definitions for real dependency boundaries and avoid cycles. Existing code uses `Fotbiler.UnityDesignPatterns`. Prefer `Fotbiler.UnitySoftwareEngineering.<Category>.<Module>` for new code until a migration decision. Match file and class names. Introduce interfaces where callers benefit from their contract.

## Code quality
Readable PascalCase types/methods, camelCase locals/private fields consistent with existing style, explicit visibility, focused classes, validated public API, read-only immutable data when appropriate. Constructor injection for pure C#; explicit composition root for MonoBehaviour graphs; serialize only necessary references. Avoid global state, magic numbers and hidden service lookups except in educational demonstrations of those approaches. Avoid allocations/logging in hot paths without evidence. No async void except documented UI handlers with observed exceptions; cancel tasks/subscriptions on lifetime end. Release handles, native collections, jobs, pooled objects, listeners, input actions and owned Unity objects predictably. Avoid mutating authored ScriptableObjects at runtime. Respect main-thread Unity API access. No overengineering.

## Algorithms and data structures
Pure C# implementation, input domain and comparer/equality contract, pseudocode, invariants and correctness argument, best/average/worst time and auxiliary memory complexity with assumptions. Separate algorithm core, step-event trace and visualization. Pause/step/reset/speed/seed; large benchmark never retains animation frames. Deterministic tests empty/singleton/duplicates/invalid/boundary and seeded properties; compare against .NET reference or brute force where meaningful. Sorting tests check permutation, sortedness, stability via original indices; distinguish comparisons, writes, swaps and non-comparison operations. Search states sorted precondition and duplicate contract. Graph defines directedness, weights, unreachable values, negative cycles, tie-breaking and heuristic assumptions; validate paths against oracle. Trees validate height/color/order invariants. Spatial methods specify geometry and numeric tolerance. Procedural generators specify seed, termination and failure policy.

## Package governance
No mass install. Document upstream, verified maintenance status, version/tag or commit, license, Unity 6.3 support, target/AOT/IL2CPP constraints, installation, removal, lockfile and transitive dependencies. Use official registry when applicable; pin reproducible versions. T01 Zenject, T02 Extenject and T05 UniRx are legacy study profiles; validate each independently, never install Zenject and Extenject together. Use separate sample Unity projects under Samples/Profiles/<Profile> with independent manifests/lockfiles where package conflicts or render-pipeline requirements make single project unsafe; asmdefs alone do not isolate duplicate package types. Modern DI alternatives taught separately; don't combine multiple containers in a feature unless interoperability is the lesson. For the planned T07 lesson, begin with the [UniTask version already pinned for P07](Technologies/UniTask.md). Test AOT/reflection/source generation/native packages on required players. For unsupported targets select alternate profile or document unsupported; do not patch third-party internals casually.

## Test and performance policy
| What the lesson claims | What the review should contain |
|---|---|
| Domain behavior | Named NUnit/EditMode cases, actual counts and results. Exercise boundaries and invariants, use independent oracles where useful and reproduce a bug with a regression test where practical. |
| Runtime interaction | PlayMode evidence for the relevant scene, lifecycle, input or physics behavior. Tear down created objects and subscriptions. Inject the clock or random source and record the seed when the behavior depends on them. |
| The player or visible demo works | Manual smoke steps, expected and observed results, and target-specific evidence. Resolve unexpected Console warnings and errors. For CI, run in a clean licensed Unity environment and preserve XML and logs even on failure. |
| Performance improvement | Show equivalent outputs for the baseline and the change. Warm up and repeat the same data, seed, device and build configuration. Measure the core separately from visualization. |

For a performance claim, report median and appropriate percentiles, allocated bytes and peak or live memory separately. Include CPU/GPU and frame time where relevant. Document the device and frame budget. Mobile measurements come from the actual device.

## Security, operations and delivery
No production credentials, signing keys, tokens, private user data or real purchases/ads in repo. Use fake/sandbox providers for monetization, analytics and LiveOps by default. Consent, minimal event schema, idempotency, offline and retry limits, rollback and compatibility. Web hosting HTTPS/CORS/cache configuration verified for remote content. Versioned artifact, release notes and checksums; test clean clone/package restore. Store generated builds outside source tree. Use semantic versions for releases, not arbitrary commit hash as user-facing version. Branch from main, focused diff, owner review, no force push. Maintain links and status consistently.

## Definition of Done extension
Accept a core module when the project rules, its specific catalog criterion and the applicable platform checks are satisfied. For Editor-only modules explicitly mark player tests not applicable with reason; for unavailable target mark blocked rather than pass. Documentation is not implementation. Keep verified evidence under Documentation/Evidence/<ID>/ or linked CI artifacts (no secrets); record commit, environment, date, test output, device/build/browser and limitations. For existing modules re-audit and choose retain/refactor/rebuild; no blanket deletion or marking complete from old status alone.
