# Platform, Gameplay and Presentation Standards
Use these criteria when reviewing the primary target in the [module catalog](MasterRoadmap.md#catalog). Each video records the subset actually demonstrated.

## Purpose
Every module has one primary educational objective, a playable or interactive demonstration where meaningful, a named genre, a dimension and a primary validation target in MasterRoadmap.md. These labels are planned, not proof of compatibility. Do not force an irrelevant gameplay metaphor onto a pure algorithm or a runtime scene onto Editor-only tooling. A module may have optional secondary builds, but must never claim support without evidence.

## Platform targets
| Target | Minimum evidence | Constraints to evaluate |
|---|---|---|
| W — Unity Web (WebGL/Web player) | Hosted build, browser/version, keyboard/mouse or touch if claimed, console/network smoke test, loading and resize | WebAssembly/AOT, browser storage quota, CORS/cache headers, memory limits, browser focus/audio activation, threading availability, async behavior; no native filesystem assumptions |
| M — Android-first mobile | APK on a physical Android device, model/OS, touch and suspend/resume checks, frame time/memory where relevant | IL2CPP/AOT, ARM64, safe area, orientation, thermal throttling, memory, touch/haptics/audio interruptions; AAB/store-ready is separate from APK smoke test |
| I — iOS | macOS/Xcode build and signing workflow, actual iPhone/iPad smoke evidence where available | AOT, provisioning/signing, permissions, lifecycle, safe area; record BLOCKED when hardware/credentials unavailable |
| D — desktop | Linux or Windows reference build with OS/GPU/input/resolution; separately check other OS before claiming support | Keyboard/mouse, gamepad if applicable, window/fullscreen, resize, path case-sensitivity, filesystem permissions, graphics backend; macOS requires separate build/test evidence |
| E — Editor / test | Unity version, repeatable tool invocation, EditMode results and relevant PlayMode results | No UnityEditor references in player assemblies, Undo, import and domain reload safety, clean project restore |

Select actual build targets in a documented build profile; do not silently switch active target for a scene builder. Store platform-specific settings and supported controls in module docs. Test clean build, launch, first interaction, reset, exit/unload and errors. Build artifacts stay out of Git unless specifically justified; publish versioned releases with checksums and test reports. No platform-wide compatibility promises.

## Presentation dimensions
- 2D: sprites/tilemaps/2D physics where appropriate, orthographic camera and screen-space layouts. Core algorithms are independent of rendering.
- 2.5D: 3D visuals with constrained planar/side-on/isometric movement, or 2D gameplay in a 3D scene. Explicitly document the chosen coordinate plane and physics system. Do not mix Rigidbody and Rigidbody2D merely for appearance.
- 3D: perspective or orthographic 3D world with genuine 3-axis spatial behavior where meaningful, 3D physics if needed, clear camera/input and lighting.
- Editor-only modules use a relevant sample context; dimension is not a player-build promise.
- For existing modules, replace a scene completely when a new scenario better demonstrates the learning objective. Preserve stable module IDs; preserve GUIDs for retained assets, check all references before removing replaced assets.

## Genre coverage and gameplay variety
Use puzzle/board/card, platformer, arcade/shooter, RPG, RTS/tower defense, racing, adventure/stealth, survival/roguelike, management/simulation, rhythm and educational labs. Each runtime demo has a small complete loop: initial state, meaningful interaction, observable result and reset. For gameplay demos add goal/failure state when relevant. Avoid 214 copies of a generic cube color toggle. Use authored primitives, sprites, built-in assets, procedural meshes and original minimal art; no third-party art without a future explicit policy change. Visual readability comes before spectacle.

## Scene conventions
Existing scene folders remain valid. For new categories use Assets/_Project/Demos/Scenes/<Category>/<ID>_<Name>/<Name>Demo.unity. A typical scene has Systems, World, Presentation, UI, Lighting and Camera roots only when useful. Use meaningful names, sensible scale/units, explicit layers and serialized references. Keep controls separated from domain logic. Scene builders belong under Editor; require an explicit save/overwrite policy and preserve current user scene on failure. Build from a clean scene without duplicates, use stable paths and GUIDs. Commit generated scenes only after review.
Use a consistent demo HUD/launcher for ID/title, objective, controls, current metrics, reset, help and back-to-catalog. Share only infrastructure; do not force every demo into the same UI or architecture. Use Input System action maps and explicit bindings; no legacy Input API mixed accidentally. Browser and desktop layouts respond to resize; mobile layouts respect safe areas and target readable portrait/landscape settings. Use icons/text in addition to color to convey state.

<a id="showcases"></a>

## Optional cross-platform showcase vertical slices (not counted in 214)
| ID | Genre and dimension | Primary | Integrates | Evidence |
|---|---|---|---|---|
| X01 | 2D browser puzzle/algorithm playground | Web | sorting, searching, graph, undo, UI | hosted build, browser matrix, resize, deterministic replay |
| X02 | 2.5D desktop stealth adventure | Linux/Windows | State, A*, LOS, Memento, audio, modular architecture | playable objective, AI trace, save/load, desktop build |
| X03 | 3D desktop arcade racing | Linux/Windows | Strategy, DI, physics, camera, Game Loop, profiling | playable race, input bindings, frame-time report |
| X04 | 2.5D mobile tower defense | Android-first | Factory, Pool, State, Strategy, waves, economy, remote levels | touch, device build, allocation and long-session report |

CAP01 (2D mobile Match-3) and CAP02 (3D mobile Match-3D/LiveOps) remain core career priorities. X01–X04 are integration projects after their prerequisites and do not change the 214-module count. Use original demo IP, no cloned assets or branding. Cross-platform adaptation is a learning exercise, not an automatic release promise.
