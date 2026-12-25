# Course Roadmap

Follow the sections in the order shown below, from the first preparation lesson to the final integration project. Every learner follows the same 536-lesson sequence. The [ordered lesson IDs](Lessons/LessonOrder.txt) expand the section totals into individual lessons. Each ID is also the name of its lesson branch.

<a id="learning-path"></a>

## Course sections

| Section | Topic | Lessons | Lesson numbers |
|---:|---|---:|---:|
| 01 | [Preparation](#section-01) | 5 | 1–5 |
| 02 | [C# Programming Fundamentals](#section-02) | 20 | 6–25 |
| 03 | [C# and Unity Essentials](#section-03) | 49 | 26–74 |
| 04 | [Basic Data Structures and Algorithms](#section-04) | 37 | 75–111 |
| 05 | [Software Engineering Principles and Foundational Patterns](#section-05) | 51 | 112–162 |
| 06 | [Advanced Patterns and Modern Libraries](#section-06) | 63 | 163–225 |
| 07 | [Gameplay, Architecture and Editor Tools](#section-07) | 88 | 226–313 |
| 08 | [Mobile Development, Performance and LiveOps](#section-08) | 69 | 314–382 |
| 09 | [Advanced Data Structures and Algorithms](#section-09) | 104 | 383–486 |
| 10 | [Data-Oriented Unity and Advanced Technologies](#section-10) | 31 | 487–517 |
| 11 | [Integration Projects](#section-11) | 19 | 518–536 |
| | **Total** | **536** | **1–536** |


## Section details

Read each row from left to right to find the technical topic, the example you will work through, its target and the behavior you should observe. Some topics span several lessons. W means Web, D desktop, M Android, I iOS and E Editor or tests. See the [platform checks](EngineeringStandards.md#platform-targets) and the [lesson progress table](Progress.md).

<a id="section-01"></a>

### 01 — Preparation (5 lessons)

| Lesson | Topic |
|---|---|
| M00-E01 | [Repository, roadmap and installed tools](Lessons/01-Preparation/M00-E01.md) |
| M00-E02 | [Live Unity Editor connection and platform configuration](Lessons/01-Preparation/M00-E02.md) |
| M00-E03 | [Project structure, assets, assemblies and packages](Lessons/01-Preparation/M00-E03.md) |
| M00-E04 | [Compilation, Unity Test Runner and NUnit](Lessons/01-Preparation/M00-E04.md) |
| M00-E05 | [Baseline review and preparation for C#](Lessons/01-Preparation/M00-E05.md) |

The preparation sequence ends at M00-E05. Continue with CF-E01 in section 02.

<a id="section-02"></a>

### 02 — C# Programming Fundamentals (20 lessons)

Complete these 20 C# lessons in the listed order before section 03. The examples focus on C# language behavior rather than a specific game dimension.

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| CF-E01 | [First C# Example and Console](Lessons/02-CSharpProgrammingFundamentals/CF-E01.md) | Run a prepared scene that logs `Hello, Unity!` | Educational | — | E | Clear the Console before each of two Play Mode runs and observe exactly one new `Hello, Unity!` entry per run |
| CF-E02 | [Variables and Assignment](Lessons/02-CSharpProgrammingFundamentals/CF-E02.md) | Assign a new value to an integer score | Educational | — | E | Log `score` as 5, assign 8 to the same variable and observe 5 then 8 |
| CF-E03 | Basic Data Types | Choose types for lives, movement speed, a character name and key possession | Educational | — | E | Use `int`, `float`, `string` and `bool`; change speed from 2.5 to 2.75 and verify the other three values stay the same |
| CF-E04 | Arithmetic Operators | Compare two damage formulas using attack 8, multiplier 2 and armor 3 | Educational | — | E | Predict and verify that `attack * multiplier - armor` gives 13 and `(attack - armor) * multiplier` gives 10 |
| CF-E05 | If / Else | Use a key flag to decide whether a door opens | Educational | — | E | Run once with `hasKey` false and once with it true; only the matching message appears in each run |
| CF-E06 | Switch | Classify an item code as a potion, a key or an unknown item | Educational | — | E | The potion and key each select their own case; a stone selects only the default case |
| CF-E07 | Debugging and Breakpoints | Debug a door that incorrectly rejects a player with a key | Educational | — | E | Pause at `if (!hasKey)` with `hasKey` true, use Step Over to observe the locked path, then remove the negation and confirm the same input opens the door |
| CF-E08 | Methods, Parameters and Return | Call `RemainingHealth(health, damage)` from two independent inputs | Educational | — | E | The calls with (10, 3) and (10, 5) return 7 and 5 respectively |
| CF-E09 | Arrays | Replace the key in a three-slot inventory array with a torch | Educational | — | E | Read and update index 1, confirm the length stays 3 and read the unchanged final item at index 2 |
| CF-E10 | For Loop | Traverse an inventory array by index with `for` | Educational | — | E | Visit indices 0, 1 and 2 in sequence, stop before index 3 and perform no reads for an empty array |
| CF-E11 | While Loop | Count down while a counter is positive | Educational | — | E | Starting at 3 logs 3, 2 and 1, then stops; starting at 0 produces no countdown output |
| CF-E12 | Foreach Loop | Read inventory slots in order with `foreach` | Educational | — | E | Visit potion, key and potion in order, including the repeated item; appending a fourth item adds one visit |
| CF-E13 | Class and New | Create two named `Character` instances with `new` | Educational | — | E | Rename the first character from Ada to Mira and verify the second still has the name Efe |
| CF-E14 | Constructor | Pass starting health to the `Character` constructor | Educational | — | E | Construct characters with 8 and 12 health and read the corresponding initial value from each instance |
| CF-E15 | Access Modifiers | Protect a character's health field and expose `ReadHealth()` | Educational | — | E | Direct access from the caller fails to compile after the field becomes private; the public method compiles and returns the starting health |
| CF-E16 | Properties | Expose `Health` with a public getter and a private setter | Educational | — | E | The constructor sets the initial value and the caller reads it; an attempted assignment from that caller fails to compile |
| CF-E17 | Encapsulation | Apply damage through `Character.TakeDamage` and enforce a zero health floor | Educational | — | E | From separate characters at 5 health, damage of 2 leaves 3 and damage of 8 leaves 0 without either caller applying the floor |
| CF-E18 | Inheritance | Share the base `Character.Walk` method between `Scout` and `Guard` | Educational | — | E | Change the base method's message once and observe the new message from both derived types |
| CF-E19 | Polymorphism | Call `Signal()` on a `Character` parameter holding a `Scout` or `Guard` | Educational | — | E | The same call selects the matching override and returns a distinct signal for each concrete type |
| CF-E20 | Abstract Class | Require each concrete character to implement the abstract `Signal()` method | Educational | — | E | Removing one concrete override causes a compile error; restoring it allows both signals to be produced through the base type |

<a id="catalog"></a>

<a id="section-03"></a>
<a id="learn-level-1"></a>

### 03 — C# and Unity Essentials (49 lessons)

CS01 begins with three inventory experiments: copy a struct and change its quantity (CS01-E01); assign a class instance to a second variable (CS01-E02); copy a struct containing a list and mutate that shared list (CS01-E03).

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| CS01 | Value and Reference Types | Item copies vs shared references | Inventory | 2D | W | Demonstrate aliasing and independent value copies |
| CS02 | Class Struct Interface Composition | Composable abilities | RPG | 3D | D | Swap ability without changing actor |
| CS03 | Generics and Constraints | Typed item containers | Inventory | 2D | W | Type safety and boundary tests |
| CS04 | Delegate Event Lambda | Score notifications | Arcade | 2D | W | Subscribe/unsubscribe and closure behavior |
| CS05 | Collections Equality Hashing | Item catalog | Management | 2D | W | Equality/hash contract and collection choice |
| CS06 | LINQ Deferred Execution | Quest filtering | RPG | 2D | D | Deferred enumeration and allocation measurement |
| CS07 | Exceptions and Contracts | Validated save input | Adventure | 2D | D | Contract versus expected failure |
| ENG01 | Big O and Amortized Analysis | Operation-count laboratory | Educational | 2D | W | Separate asymptotic theory and measurements |
| ENG02 | OOP and Composition | Character abilities | Action | 3D | D | Compare inheritance and composition |
| U01 | Lifecycle and Scenes | Room transitions | Adventure | 3D | D | Lifecycle order and unload |
| U02 | GameObject Prefab Serialization | Reusable obstacles | Platformer | 2.5D | D | Prefab overrides and serialized references |
| U03 | Input System and Touch | Drag and aim | Arcade | 2D | M | Mouse/touch parity and action disposal |
| U04 | Vectors Dot Cross | Vision cone and aim | Stealth | 3D | D | Direction and angle invariants |
| U05 | Transform Matrix Quaternion | Parented spacecraft | Space sim | 3D | D | Local/world conversions; normalized rotations |
| U06 | Interpolation Easing Bezier | Moving platforms | Platformer | 2.5D | W | Endpoint and time invariance |
| U07 | Physics Raycast Collision | Physics playground | Physics puzzle | 3D | D | Fixed step and layer filtering |
| U08 | UI Animation Responsive Layout | Accessible pause menu | Arcade | 2D | M | Safe areas and aspect ratios |
| QA01 | NUnit Unit Testing | Deterministic rules | Puzzle | 2D | E | Positive/negative/boundary coverage |
| QA05 | Git Branching Code Review | Small feature PR | Educational | 2D | E | Review diff and conflict exercise |

<a id="section-04"></a>
<a id="learn-level-2"></a>

### 04 — Basic Data Structures and Algorithms (37 lessons)

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| DS01 | Dynamic Array | Growing inventory | Management | 2D | W | Capacity, bounds, amortized append |
| DS02 | Linked List | Linked train wagons | Simulation | 2.5D | W | Head/tail and bidirectional links |
| DS03 | Stack | Undo history | Puzzle | 2D | W | LIFO and empty behavior |
| DS04 | Queue & Deque | Factory production line | Management | 2.5D | W | FIFO, wraparound and both ends |
| DS05 | Hash Table & Hash Set | Player/item registry | RPG | 2D | W | Collisions, resize and equality |
| SE01 | Linear Search | Unsorted inventory | RPG | 2D | W | Found/missing and first-match contract |
| S01 | Bubble Sort | Adjacent swap visualizer | Educational | 2D | W | Stable order and early termination |
| S02 | Selection Sort | Minimum selection visualizer | Educational | 2D | W | Sorted permutation; instability example |
| S03 | Insertion Sort | Incremental card sorting | Card | 2D | W | Stable sorted prefix |
| SE02 | Binary Search | Sorted leaderboard | Arcade | 2D | W | Bounds, duplicates and sorted precondition |
| AD01 | Recursion | Fractal trees | Simulation | 2D | W | Base case and bounded depth |
| AD02 | Divide and Conquer | Map subdivision | Strategy | 2D | W | Subproblem termination and correct combination |
| S04 | Merge Sort | Merge ranked player lists | Educational | 2D | W | Stable merge and auxiliary memory |
| S05 | Quick Sort | Partition player ranks | Educational | 2D | W | Duplicate handling and worst-case input |
| AD08 | Two Pointers | Sorted item pairing | Puzzle | 2D | W | Compare pair existence with brute force |
| AD07 | Sliding Window | Rolling damage statistics | Action | 2D | W | Compare naive windows and boundary sizes |
| AD09 | Prefix Sum | Range score queries | Arcade | 2D | W | Range bounds and numeric overflow |
| AD10 | Bitmasking | Ability permission flags | RPG | 2D | W | Set/clear/test and unknown flags |

<a id="section-05"></a>
<a id="learn-level-3"></a>

### 05 — Software Engineering Principles and Foundational Patterns (51 lessons)

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| ENG03 | Single Responsibility | Split gameplay controller | Action | 2D | D | Separate input/model/presentation |
| ENG04 | Open Closed and Liskov | Extensible rewards | RPG | 2D | D | Extension and substitutability tests |
| ENG05 | Interface Segregation and DIP | Small gameplay ports | Management | 2D | D | High-level code independent of concrete adapters |
| ENG06 | GRASP Cohesion Coupling | Matching responsibilities | Puzzle | 2D | M | Justify responsibility assignment |
| ENG07 | DRY KISS YAGNI Refactoring | Simplify duplicated rules | Puzzle | 2D | D | Characterization tests preserve behavior |
| ENG08 | Code Smells and Review | Refactor fragile feature | Adventure | 2.5D | D | Document before/after and trade-offs |
| P01 | Component | Platformer actor abilities | Platformer | 2D | W | Disable one component without breaking others |
| P02 | Singleton | Game clock | Racing | 3D | D | Reject duplicates; scene reload safe |
| P03 | Observer | Health HUD notifications | Action | 2D | M | No callbacks after unsubscribe |
| P04 | Event Bus | Quest and achievement events | RPG | 2.5D | D | Independent publishers and listeners |
| P05 | State | Guard patrol/chase/attack | Stealth | 3D | D | Explicit valid transitions |
| P06 | Strategy | Switchable turret targeting | Tower defense | 2.5D | M | Swap algorithm without changing caller |
| P07 | Command | Undo and replay moves | Puzzle | 2D | W | Replay deterministic; undo restores state |
| P08 | Simple Factory | Central enemy creation | Survival | 2D | W | Unsupported type rejected |
| P09 | Factory Method | Specialized spawners | Shooter | 3D | D | New creator preserves contract |
| P10 | Abstract Factory | Compatible faction units | RTS | 2.5D | D | No mismatched family parts |
| P11 | Prototype | Clone configured vehicles | Racing | 3D | D | Mutable clone data independent |
| P12 | Builder | Robot assembly | Simulation | 3D | D | Reject incomplete configurations |
| P13 | Object Pool | Reusable projectiles | Arcade shooter | 2D | M | Fixed creation count; reuse/reset/exhaustion |
| QA02 | Test Doubles Integration | Fake storage and clock | Management | 2D | E | Contract and integration tests |
| QA03 | PlayMode UI Testing | Scene and interaction flow | Adventure | 3D | E | Lifecycle and clean teardown |
| QA04 | Property-Based Invariant Testing | Seeded random boards | Puzzle | 2D | E | Reproducible seed and invariant failures |
| CS08 | Async Await Cancellation | Cancelable content request | Adventure | 2D | D | Cancellation and exception propagation |
| CS09 | Managed Memory Allocation | Boxing and closure laboratory | Educational | 2D | D | Measured allocation contrast |
| CS10 | Concurrency Synchronization | Producer-consumer queue | Simulation | 2D | D | Race-free bounded queue; main-thread handoff |

<a id="section-06"></a>
<a id="learn-level-4"></a>

### 06 — Advanced Patterns and Modern Libraries (63 lessons)

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| P14 | Flyweight | Forest shared intrinsic tree data | Survival | 3D | D | Share immutable data; distinct positions |
| P15 | Type Object | Data-driven enemy archetypes | RPG | 2.5D | M | Add archetype without subclass |
| P16 | Decorator | Stackable projectile effects | Shooter | 2D | W | Order and independent modifier tests |
| P17 | Adapter | Legacy robot movement APIs | Puzzle | 3D | D | Convert units and commands consistently |
| P18 | Facade | Battle startup orchestration | RTS | 2.5D | D | Validate failure and startup order |
| P19 | Proxy | Permission-gated treasure vault | Adventure | 3D | W | Denied access never invokes real subject |
| P20 | Bridge | Weapon and firing implementations | Action | 3D | D | Independent variation of both axes |
| P21 | Composite | Army squad hierarchy | RTS | 2.5D | M | Recursive operations and cycle rejection |
| P22 | Chain of Responsibility | Shield armor health pipeline | Action | 2D | M | Damage conservation and stopping |
| P23 | Mediator | Mission lobby | Co-op simulation | 2D | W | Ready state without peer coupling |
| P24 | Memento | Restore transform snapshots | Puzzle | 3D | D | Immutable snapshot; no aliasing |
| P25 | Iterator | Drone patrol traversal | Stealth | 2.5D | D | Independent traversal and empty route |
| P26 | Interpreter | Robot command language | Puzzle | 3D | W | Invalid program leaves state unchanged |
| P27 | Visitor | Healing and cost operations on unit types | RTS | 2.5D | D | Double dispatch for each concrete unit |
| P28 | Template Method | Aggressive and cautious enemy AI | Action | 3D | D | Common sequence with different hooks |
| P29 | Subclass Sandbox | Dash and heal abilities | Action | 2D | M | Protected primitives enforce invariants |
| P30 | Event Queue | Queued quest notifications | RPG | 2D | W | FIFO and bounded draining |
| P31 | Service Locator | Replaceable audio service | Rhythm | 2D | D | Missing/duplicate registration handled |
| P32 | Dependency Injection | Delivery service composition | Management | 2.5D | D | Constructor-injected fake; no global lookup |
| P33 | MVC | Health screen | RPG | 2D | W | Independent model and controller-mediated input |
| P34 | MVP | Shop and inventory | Management | 2D | M | Presenter tested with fake view |
| T03 | VContainer | Mission scene scopes and entry points | Adventure | 3D | D | Scope disposal and interface binding |
| T04 | Reflex | Racing service composition | Racing | 3D | D | Lifetime and scene injection verified |
| T07 | UniTask | Cancelable asynchronous mission loading | Adventure | 3D | D | Cancel on scene unload; observe exceptions |
| T06 | R3 | Reactive inventory filters | Management | 2D | M | Lifecycle, errors and subscription disposal |
| T08 | MessagePipe | Typed achievement notifications | Arcade | 2D | M | Subscribe/publish/dispose and scope behavior |
| T11 | ObservableCollections | Reactive inventory list | Management | 2D | M | Collection changes update view once |
| T12 | UI Toolkit Data Binding | Character upgrade view | RPG | 2D | W | Binding direction and lifecycle |
| T21 | NSubstitute | Mock purchase service | Management | 2D | E | Interaction and state tests; Editor compatibility |
| A10 | Test-Driven Development | Purchase red-green-refactor with NUnit/NSubstitute | Management | 2D | E | Record failing test then passing implementation |

<a id="section-07"></a>
<a id="learn-level-5"></a>

### 07 — Gameplay, Architecture and Editor Tools (88 lessons)

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| GP01 | Grid and Board | Puzzle board coordinates | Puzzle | 2D | M | Bounds and coordinate mapping |
| GP02 | Match-3 | Swap cascade and refill | Puzzle | 2D | M | Match legality; deterministic cascades |
| GP03 | Match-3D | Tap-select tray matching | Puzzle | 3D | M | Capacity and selection state |
| GP04 | Level Generation and Validation | Seeded playable boards | Puzzle | 2D | M | Solvability constraints and failure budget |
| GP05 | Progression and Save | Versioned progress | Adventure | 2D | M | Recovery and migration |
| GP06 | Economy and Rewards | Currency and boosters | Management | 2D | M | Idempotent grants and nonnegative balances |
| GP07 | Tutorial and Onboarding | Interruptible FTUE | Puzzle | 2.5D | M | Resume/restart without duplicate rewards |
| GP08 | Feedback Systems | Animation audio particles haptics | Rhythm | 3D | M | Respect mute/accessibility; safe cancellation |
| MOB01 | Android Build Deployment | Touch puzzle APK/AAB | Puzzle | 2D | M | Physical device smoke test and logcat |
| MOB02 | iOS Build Deployment | Touch puzzle Xcode export | Puzzle | 2D | I | macOS signing/build/device evidence; blocked if unavailable |
| MOB03 | Touch Gestures Safe Area | Drag and pinch board | Puzzle | 3D | M | Phone/tablet orientation and safe areas |
| MOB04 | App Lifecycle Persistence | Suspend/resume game | Adventure | 2D | M | Interrupt and recover without loss |
| T14 | Newtonsoft.Json | Versioned profile save | Adventure | 2D | M | Roundtrip and migration; AOT gate |
| T15 | Addressables | Load/release map and prefab | Adventure | 3D | D | Handle release and cancellation |
| T09 | Unity Atoms | ScriptableObject quests/events | RPG | 2.5D | D | Reset runtime state between sessions |
| T10 | UnityHFSM | Hierarchical boss AI | Action | 3D | D | Nested state transition and exit |
| A01 | Clean Architecture | Mission use cases with VContainer/UniTask | Adventure | 3D | D | Domain independent of infrastructure; fake port tests |
| A02 | MVVM | Character view with R3/VContainer/UI Toolkit | RPG | 2D | M | ViewModel has no scene reference |
| A03 | MVP | Shop with Reflex/R3 | Management | 2D | M | Presenter works with fake view |
| A04 | Event-Driven Architecture | Quest/rewards with MessagePipe/VContainer | RPG | 2.5D | D | Idempotent events; subscription cleanup |
| A05 | Data-Driven Architecture | Enemy configurations with Unity Atoms | Tower defense | 2.5D | W | Change authored data without code |
| A07 | Modular Architecture | Load/unload features with VContainer/Addressables | Adventure | 3D | D | No retained handles or cross-feature coupling |
| A08 | Feature-Based Architecture | Independent features with R3/UniTask/VContainer | Puzzle | 2D | M | Feature teardown and boundary tests |
| A09 | Hexagonal Architecture | Save and gameplay ports/adapters | Simulation | 2.5D | D | Swap storage without core changes |
| ED01 | Custom Inspector PropertyDrawer | Level settings inspector | Puzzle | 2D | E | Validation and multi-object behavior |
| ED02 | EditorWindow UI Toolkit | Grid level editor | Puzzle | 2D | E | Create/edit/save level data |
| ED03 | SerializedObject Undo Prefab Overrides | Content authoring | Platformer | 2.5D | E | Undo/redo and persistent overrides |
| ED04 | ScriptableObject Authoring | Enemy configuration editor | RPG | 3D | E | Validate authored assets; no runtime mutation |
| ED05 | AssetDatabase Import Pipeline | Sprite/content import | Adventure | 2D | E | Repeatable imports and stable GUIDs |
| ED06 | Scene Prefab Validation | Batch missing reference scan | Adventure | 3D | E | Report actionable paths; no destructive fixes |
| ED07 | Automated Scene Build Generation | Deterministic scene/build builder | Simulation | 3D | E | Repeat build without duplicates; no silent overwrite |
| ED08 | Reusable UPM Package | Package generic tooling | Educational | 2D | E | Clean project install and tests |
| QA06 | CI Unity Test Automation | Batchmode test artifacts | Educational | 2D | E | Actual runner logs; license/secret handling |
| QA07 | Automated Build Release | Versioned platform artifacts | Educational | 2D | E | Clean build, checksums and release notes |
| QA08 | Debugging Observability | Reproduce crash/error | Adventure | 3D | D | Actionable logs and regression test |

<a id="section-08"></a>
<a id="learn-level-6"></a>

### 08 — Mobile Development, Performance and LiveOps (69 lessons)

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| MOB05 | Mobile Graphics Quality | Device-tier scene | Racing | 3D | M | Visual quality and frame-time comparison |
| MOB06 | Build Size Asset Compression | Asset budget report | Adventure | 2.5D | M | Compare actual build size and quality |
| MOB07 | In-App Purchase | Sandbox item purchase | Management | 2D | M | Idempotent grants; pending/failure/restore |
| MOB08 | Ads and Consent | Mock rewarded ads | Arcade | 2D | M | Consent gate; no reward on failure |
| PERF01 | Profiler and Frame Budget | Baseline gameplay | Arcade | 3D | M | CPU/GPU frame-time samples on device |
| PERF02 | Memory Profiler | Retained scene resources | Adventure | 3D | D | Snapshot before/after unload |
| PERF03 | GC Allocations | Hot-loop allocation lab | Arcade | 2D | M | Measured allocations after warmup |
| PERF04 | Rendering Batching Instancing | Crowd rendering | RTS | 3D | D | Frame Debugger and draw calls |
| PERF05 | Canvas UI Optimization | Scrolling item list | Management | 2D | M | Compare rebuilds and virtualization |
| PERF06 | Physics Optimization | Collision query lab | Physics puzzle | 3D | M | Layer filtering and equivalent results |
| PERF07 | Loading Frame Spikes | Incremental scene loading | Adventure | 3D | M | Cancellation and frame percentiles |
| PERF08 | Thermal Long Session | Sustained puzzle run | Puzzle | 3D | M | Device conditions and memory/frame trends |
| P35 | Dirty Flag | Cached power network | Simulation | 2.5D | D | Recalculate only after changes |
| P36 | Spatial Partition | Grid neighbor search | Survival | 2D | D | Results equal brute-force query |
| P37 | Data Locality | Contiguous unit simulation | RTS | 2.5D | D | Equal checksums; measured benchmark |
| P38 | Update Method | Central simulation ticking | Management | 2.5D | D | Safe registration changes during tick |
| P39 | Game Loop | Fixed-step simulation | Racing | 3D | D | Equal elapsed time yields equivalent ticks |
| P40 | Double Buffer | Conway life simulation | Simulation | 2D | W | Generation independent of traversal order |
| T22 | Unity Performance Testing | Pooling benchmark suite | Arcade | 2D | E | Repeatable warmup and samples |
| LIVE01 | Remote Addressables Catalog | Download level catalog | Puzzle | 2D | M | Update/release and fallback |
| LIVE02 | CDN Content Delivery | Versioned level hosting | Puzzle | 2D | W | HTTP cache/CORS and version manifest |
| LIVE03 | Offline Fallback Retry | Interrupted level download | Adventure | 2D | M | Bounded backoff, cancel and last-known-good |
| LIVE04 | Content Update Rollback | Broken catalog recovery | Puzzle | 2D | M | Compatible version and rollback drill |
| LIVE05 | Remote Config Feature Flags | Enable optional events | Management | 2D | M | Typed defaults and validation |
| LIVE06 | Analytics Event Schema | Puzzle telemetry | Puzzle | 2D | M | Consent-aware mock transport and schema |
| LIVE07 | A/B Testing | Tutorial variants | Puzzle | 2D | M | Deterministic bucketing and metric definition |
| LIVE08 | Live Events Operations | Scheduled challenges | Arcade | 2D | M | Clock abstraction and safe version changes |
| CAP01 | Mobile Match-3 | Board cascades level editor DI async save | Puzzle | 2D | M | Complete playable vertical slice with device evidence |
| CAP02 | Match-3D LiveOps | Selection tray remote levels economy | Puzzle | 3D | M | Complete vertical slice; offline and content rollback |

<a id="section-09"></a>
<a id="learn-level-7"></a>

### 09 — Advanced Data Structures and Algorithms (104 lessons)

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| DS06 | Heap & Priority Queue | Priority rescue missions | Strategy | 2D | W | Heap invariant and extraction order |
| S06 | Heap Sort | Heap extraction animation | Educational | 2D | W | Heap invariant and sorted permutation |
| S07 | Counting Sort | Integer loot rarity sorting | RPG | 2D | W | Bounded key range and stable variant |
| S08 | Radix Sort | Sort numeric item identifiers | Management | 2D | W | Stable passes and supported key domain |
| S09 | Bucket Sort | Distribution-based item ranks | Educational | 2D | W | Distribution assumptions and bucket extremes |
| S10 | Shell Sort | Gap insertion visualizer | Educational | 2D | W | Gap sequence documented; sorted permutation |
| SE03 | Jump Search | Sorted item catalog | Management | 2D | W | Jump boundaries and target outside range |
| SE04 | Interpolation Search | Numeric player IDs | Management | 2D | W | Uniform assumption and constant-value case |
| SE05 | Exponential Search | Growing sorted range | Educational | 2D | W | Safe expansion and missing target |
| SE06 | Knuth-Morris-Pratt | Dialogue pattern search | Adventure | 2D | W | Prefix table and overlapping matches |
| SE07 | Rabin-Karp | Rolling hash text matching | Mystery | 2D | W | Verify collision candidates |
| SE08 | Boyer-Moore | Log text matching | Mystery | 2D | W | Specify heuristic variant; match naive oracle |
| DS07 | Binary Search Tree | Ordered item lookup | RPG | 2D | W | Deletion cases and ordered traversal |
| DS08 | AVL Tree | Self-balancing resource tree | Management | 2D | W | Rotations and height invariant |
| DS09 | Red-Black Tree | Balanced score index | Arcade | 2D | W | Color and black-height invariants |
| DS10 | Trie | Command autocomplete | Adventure | 2D | W | Prefix matches and deletion |
| DS11 | Disjoint Set | Connected territory regions | RTS | 2D | W | Union and path compression preserve partitions |
| DS12 | Graph | City travel network | Strategy | 2.5D | W | Adjacency list/matrix and direction |
| AD04 | Memoization & Tabulation | Repeated crafting cost | Management | 2D | W | Equivalent result and call counts |
| AD03 | Dynamic Programming | 0/1 knapsack inventory | RPG | 2D | W | Compare small brute-force optimal value |
| AD05 | Greedy Algorithm | Interval scheduling | Management | 2D | W | Optimality assumptions; counterexample |
| AD06 | Backtracking | Sudoku solver | Puzzle | 2D | W | Valid solution or no solution; undo state |
| DS13 | Segment Tree | Regional resource ranges | Management | 2D | W | Update/query matches brute force |
| DS14 | Fenwick Tree | Score prefix sums | Arcade | 2D | W | Index boundaries and prefix sum oracle |
| G01 | BFS | Unweighted maze shortest path | Puzzle | 2D | W | Shortest edge count; unreachable nodes |
| G02 | DFS | Cave traversal | Adventure | 2D | W | Visit once; disconnected graph |
| G03 | Dijkstra | Weighted route planning | Strategy | 2.5D | W | Reject negative weights; compare oracle |
| G04 | A* | Obstacle navigation | Stealth | 3D | D | Admissible heuristic; reopen policy; compare Dijkstra |
| G05 | Bellman-Ford | Travel credits with negative edges | Strategy | 2D | W | Detect reachable negative cycles |
| G06 | Floyd-Warshall | All-pairs city routes | Management | 2D | W | Unreachable and negative-cycle reporting |
| G07 | Topological Sort | Technology dependency tree | RTS | 2D | W | Valid order and cycle detection |
| G08 | Kruskal | Minimum-cost electricity network | Management | 2.5D | W | Minimum forest; disconnected cases |
| G09 | Prim | Minimum-cost road network | Strategy | 2.5D | W | Compare forest weight with Kruskal |
| G10 | Tarjan SCC | One-way portal regions | Adventure | 2D | W | Correct SCC partition and self-loops |
| GA01 | Flood Fill | Region painting | Puzzle | 2D | M | Connectivity and bounded traversal |
| GA02 | Quadtree & Octree | Spatial queries | Strategy | 2D/3D | D | Query equals brute force; moving objects |
| GA03 | Sweep and Prune | Broad-phase collision candidates | Physics puzzle | 2.5D | D | No missed overlaps; tie handling |
| GA04 | Separating Axis Theorem | Convex polygon collision | Physics puzzle | 2D | W | Touching convention and convex assumptions |
| GA05 | Bresenham | Grid line of sight | Tactics | 2D | W | All octants and endpoints |
| GA06 | Perlin Noise | Seeded procedural terrain | Exploration | 3D | D | Repeatability and bounds |
| GA07 | Poisson Disk Sampling | Natural vegetation placement | Survival | 3D | D | Minimum separation invariant |
| GA08 | Cellular Automata | Procedural caves | Adventure | 2D | W | Seed and boundary policy |
| GA09 | Wave Function Collapse | Constraint tile maps | Puzzle | 2.5D | D | Valid adjacency or explicit contradiction |
| GA10 | Boids | Flocking birds/fish | Simulation | 3D | D | Separation/alignment/cohesion; finite values |
| GA11 | Minimax & Alpha-Beta | Turn-based opponent | Board game | 2D | W | Equal score to minimax; fewer/equal nodes |
| GA12 | Binary Space Partitioning | Procedural dungeon | Roguelike | 2.5D | D | Nonoverlap and connected rooms |
| P41 | Bytecode | Robot virtual machine | Puzzle | 3D | W | Bounds and invalid opcode handling |

<a id="section-10"></a>
<a id="learn-level-8"></a>

### 10 — Data-Oriented Unity and Advanced Technologies (31 lessons)

| ID | Topic | Demo | Genre | Dimension | Primary target | Specific acceptance evidence |
|---|---|---|---|---|---|---|
| T20 | Unity Mathematics | Vector-based flock motion | Simulation | 3D | D | Finite and equivalent math results |
| T16 | Unity Collections | Native array unit simulation | RTS | 2.5D | D | Allocator ownership and disposal |
| T17 | Unity Job System | Parallel unit position calculations | RTS | 3D | D | Complete dependencies before access/dispose |
| T18 | Unity Burst | Compare compiled computations | Simulation | 3D | D | Same results within tolerance; actual timing |
| T19 | Unity Entities | ECS battle simulation | RTS | 3D | D | Baking, system ordering and world teardown |
| A06 | Data-Oriented Architecture | ECS/Jobs/Burst battle | RTS | 3D | D | Equivalent outcomes and benchmark |
| T23 | NuGetForUnity | Install .NET utility reproducibly | Educational | 2D | E | Pinned restore and clean clone reproducibility |
| T13 | MemoryPack | Versioned binary save | Simulation | 2.5D | D | Roundtrip, corrupt data, compatibility and AOT gate |
| T01 | Zenject | Legacy RPG inventory bindings | RPG | 2.5D | D | Isolated dependency profile; factory and scope tests |
| T02 | Extenject | Legacy tower defense factories | Tower defense | 3D | D | Separate profile; no Zenject coexistence |
| T05 | UniRx | Legacy reactive health and ammo | Shooter | 2D | D | Dispose subscriptions; migration note |

<a id="section-11"></a>

### 11 — Integration Projects (19 lessons)

Complete the four projects in this order.

| ID | Project | Primary target |
|---|---|---|
| X01 | Puzzle and algorithm playground | Web |
| X02 | Stealth adventure | Desktop |
| X03 | Arcade racing | Desktop |
| X04 | Tower defense | Android |

See [integration project requirements](EngineeringStandards.md#integration-projects) for the detailed demonstrations and evidence.

## Technical references

- [Ordered lesson IDs](Lessons/LessonOrder.txt)
- [Lesson progress and status definitions](Progress.md)
- [Engineering standards and tests](EngineeringStandards.md)
