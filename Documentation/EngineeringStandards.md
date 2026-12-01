# Engineering standards

The [roadmap](MasterRoadmap.md#catalog) names the behavior, demonstration and primary target for each technical topic. These standards describe how to implement an example, test it and reproduce the result on its target.

## Architecture

Give each lesson one question with an observable answer. For example, in CS01-E01 an inventory struct starts with a quantity of one. Copy the struct and change the copy's quantity to three. A test can read both quantities. CS01-E02 repeats the operation with two variables referencing a single class instance. The first test should read one and three, and the second should read three and three. The topic also calls for a 2D Web demo. Run its player separately when testing that claim.

Keep domain state and its rules in ordinary C# when the behavior can run independently of Unity. A MonoBehaviour integrates the Unity lifecycle, input, physics or scene references as needed. A presenter passes an action to the domain and displays the result. Keep ownership explicit at the point where an object, subscription or resource is created. Use constructor parameters for domain dependencies and a composition root to connect scene objects.

| Responsibility | Organization |
|---|---|
| Domain and runtime code | `Assets/_Project/Runtime/<Category>/<ID>_<Name>/`. Use the topic ID and a descriptive name. Pure C# assemblies can use `noEngineReferences`. |
| Unity presentation | Presenters depend on the domain. Place demo scenes and materials under `Assets/_Project/Demos/<Kind>/<Category>/`. |
| Editor tooling | `Assets/_Project/Editor/<Category>/`. Keep `UnityEditor` references in Editor assemblies so runtime assemblies can build for players. |
| Tests | Separate EditMode, PlayMode and performance suites. Each test assembly references the subject it exercises. |

Introduce assembly definitions at meaningful dependency boundaries and keep dependencies acyclic. Use `Fotbiler.UnitySoftwareEngineering.<Category>.<Module>` for module namespaces. Match type and file names. Keep public APIs focused, state ownership visible and serialized references limited to what the scene requires. Run Unity APIs on the main thread. Cancel tasks at the end of their owner's lifetime and release input actions, event subscriptions, Addressables handles, native collections and pooled objects predictably.

## Example scenes

A runtime example has a repeatable starting state, a meaningful interaction, an observable result and a reset. A gameplay loop can also have a goal and a failure condition. Document the controls and any required package, fixture, earlier lesson or sample data. For a design pattern, describe the problem first, show how responsibility changes, and identify an example where the simpler implementation is sufficient.

Build the examples from Unity primitives, built-in assets and original or procedural visuals. Use each feature to make the behavior visible. For example, a line renderer can expose a path and two distinguishable inventory entries can expose a copy. Use labels or icons as well as color when displaying state.

- **2D.** Use 2D physics and an orthographic view when they suit the task. Keep algorithms independent of how they are drawn.
- **2.5D.** State the movement plane, camera and physics system. Choose between Rigidbody and Rigidbody2D according to the simulation.
- **3D.** Include readable spatial relationships, camera controls, scale and lighting. Use three-axis behavior where the lesson calls for it.
- **Editor tools.** Describe the assets, scene or selected object that the tool operates on and how to repeat its effect.

Place a course demo scene at `Assets/_Project/Demos/Scenes/<Category>/<ID>_<Name>/<Name>Demo.unity`. Use explicit references and preserve asset GUIDs and their `.meta` files when moving content. Scope scene builders to the Editor. Repeated invocations should produce a predictable scene, avoid duplicate objects and preserve the user's open scene on failure. Confirm before overwriting authored content.

Show the objective, controls, relevant values and reset action in the demo UI. Use explicit Input System action maps. Adapt browser and desktop UI to window resizing and mobile UI to safe areas and the supported orientation.

## Algorithms and data structures

Specify the input domain, comparer or equality contract, invariants and termination condition. State the best, average and worst running time and auxiliary memory under explicit assumptions. Keep the algorithm separate from the trace and visualization. Allow demonstrations to pause, step and reset with a known seed. In benchmarks, run the core directly and avoid collecting a frame-by-frame animation.

| Topic | Useful correctness checks |
|---|---|
| Sorting and searching | Check ordering and preservation of input elements, and stability when claimed. Define behavior for duplicates and whether search requires sorted input. Count comparisons, writes and swaps separately. |
| Graphs and paths | Specify directedness, allowed weights, unreachable nodes, ties and heuristic assumptions. Compare small cases against a reference algorithm and cover negative cycles when applicable. |
| Trees and spatial structures | Test ordering, balance, heights or node colors as applicable. State coordinate system and tolerances for geometric queries. |
| Procedural generation | Record the seed and termination rule. Exercise both successful generation and the documented failure condition. |

Use empty collections, single elements, duplicates, invalid inputs and boundary values in deterministic tests. Compare results with a trusted .NET implementation or brute-force oracle where it provides an independent check.

## Error handling

Validate required arguments and configuration at the boundary that owns the contract. For example, a health model can reject an invalid maximum in its constructor:

```csharp
public Health(int maximum)
{
    if (maximum <= 0)
    {
        throw new ArgumentOutOfRangeException(nameof(maximum));
    }
}
```

In Unity, `RequireComponent`, `Min`, `Range` and `OnValidate` help identify invalid Inspector data. Check required runtime references in `Awake`. If a component cannot work, log which dependency is missing with the Unity object as context and prevent repeated errors each frame.

Use explicit outcomes for expected conditions such as an empty undo history or a search that finds no target. APIs such as `TryGet` or `TryFindTarget` let callers choose the next action. Test invalid contracts and expected absence separately. Keep the Console free of unexpected errors and warnings, and assert any intentional error log in its test.

## Package dependencies

Pin versions and keep the manifest and lockfile together. For each package document its purpose, upstream source, maintenance status, license, transitive dependencies, Unity version support, target restrictions and reproducible installation and removal steps. Test the package on the named player when it uses AOT, IL2CPP, reflection, code generation or native plugins.

T01 (Zenject), T02 (Extenject) and T05 (UniRx) use separate study profiles. Give incompatible packages their own project under `Samples/Profiles/<Profile>/`, including an independent manifest and lockfile. Keep Zenject and Extenject in distinct profiles because assembly definitions cannot isolate duplicate package types. For T07 (UniTask), demonstrate cancellation on scene unload and observation of exceptions. Document unsupported targets so the exercise can be reproduced on a supported configuration.

## Testing

Use **EditMode** for pure C# rules and Editor APIs. Name the input, action and expected result in each test. Exercise upper and lower bounds and repeated operations, as well as the successful example. Use **PlayMode** when the result depends on a frame, MonoBehaviour lifecycle, physics, a coroutine, object destruction or runtime component interaction. Dispose subscriptions and destroy objects created by tests. Inject clocks and randomness where timing or seeds affect reproducibility.

The starter fixtures show both approaches. [The EditMode fixture](../Assets/_Project/Tests/EditMode/FoundationSmokeTests.cs) loads `SampleScene.unity` through the AssetDatabase. [The PlayMode fixture](../Assets/_Project/Tests/PlayMode/FoundationPlayModeSmokeTests.cs) creates a GameObject, yields for one frame and checks its active state. You can run them in **Window → General → Test Runner**.

For repeatable results, identify the lesson branch, exact Editor version and relevant package versions. Record the command or Test Runner selection, the fresh pass/fail/skip counts and any unexpected Console messages. A suite with zero executed tests provides no behavioral result. For a player demo, also record the build target, launch it on the intended platform, perform the first interaction, reset, and exit or unload while checking for errors.

### Performance

Compare equivalent outputs on the same device, build configuration, input data and seed. Warm up the workload and repeat it. Separate core execution from visualization. Report the median and relevant percentiles, allocated bytes, and peak or live memory as appropriate. For frame budgets, report frame time and relevant CPU/GPU measurements. Collect mobile measurements on the actual device.

## Platform targets

The primary target in a roadmap row indicates where its claim must be tested. Report any missing device, browser, signing access or configuration as a limitation of the result. Use explicit build profiles and document controls and settings for each supported target.

| Target | What to exercise | Conditions to record |
|---|---|---|
| W — Web | Serve the built player, wait for loading, resize the view, test the supported inputs and inspect browser console and network errors. | Browser/version, input method, memory limits, WebAssembly/AOT, storage quotas, focus and audio activation. Check CORS, caching, threading or async behavior when used. |
| M — Android | Run the APK on a physical Android device. Exercise touch, suspend/resume, orientation and safe areas. Test the store delivery format separately when relevant. | Device model, OS, CPU architecture, IL2CPP/AOT, interruptions and relevant frame-time, memory or thermal observations. |
| I — iOS | Build and sign with macOS and Xcode. Run the app on the intended iPhone or iPad and exercise permissions, lifecycle and layout. | Actual Xcode/OS/device versions, architecture and signing method. Keep signing material local. |
| D — Desktop | Launch the reference build on its named OS. Exercise controls, window resizing, fullscreen and filesystem behavior. Check each additional claimed OS independently. | OS, GPU, graphics backend, resolution, keyboard/mouse or gamepad, and any relevant case-sensitive path or permission constraints. |
| E — Editor or tests | Reproduce the operation or test in the pinned Editor. Exercise Undo, import and domain reload where applicable. | Editor version, starting asset or scene, steps and relevant EditMode or PlayMode results. Keep Editor code outside player assemblies. |

## Integration projects

Complete section 11 in order after section 10. CAP01 and CAP02 are distinct section 08 projects.

| ID | Playable example | What to demonstrate |
|---|---|---|
| X01 | 2D Web puzzle and algorithm playground | Combine sorting, searching, graphs, undo and UI. Exercise the hosted build on the named browsers, resize it and reproduce the same replay. |
| X02 | 2.5D desktop stealth adventure | Combine State, A*, line of sight, Memento, audio and modular architecture. Complete the objective, inspect an AI trace, and save and reload in the desktop build. |
| X03 | 3D desktop arcade racing | Combine Strategy, dependency injection, physics, camera and the game loop. Drive the race using the documented bindings and collect frame-time measurements on the target. |
| X04 | 2.5D Android tower defense | Combine Factory, Pool, State, Strategy, waves, economy and remote level data. Exercise real touch input and inspect allocation and long-session behavior on a device. |

For remote content and LiveOps examples use sandbox services, limited retries, idempotent operations and rollback. Collect only the data needed by the exercise. Keep credentials, signing material, private player data and generated build artifacts outside Git. For distributable builds, provide the version, target, release notes and artifact checksums.
