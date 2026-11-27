# Unity Software Engineering — Learning Roadmap and Module Catalog

Start with [M00 preparation](../FIRST-TASK.md), then follow the eight levels below. If you are new to programming, the optional CF lessons introduce variables, methods and classes before CS01. The Turkish [course overview](../README.md) explains where each playlist fits.

A **module** has a stable ID, a demo target and acceptance criteria. An **episode** teaches one part of it. For example, CS01 is one module with three planned recordings:

| Episode | Experiment | What the learner should observe |
|---|---|---|
| CS01-E01 | Copy a struct containing an item quantity, then change the copy. | The original quantity stays the same. |
| CS01-E02 | Assign a class instance to a second variable, then change its quantity. | Both references see the same change. |
| CS01-E03 | Copy a struct that contains a list, then mutate that list. | Both structs refer to the same list. |

[CS01's catalog entry](#subject-14) calls for a 2D inventory demo on Web. The three episodes explain the behavior. To accept the module, the reviewer also needs the applicable tests and evidence from the built player in the named browser. Look up the current state by ID in the [acceptance ledger](ModuleStatus.md). For a recording, consult the [episode prerequisites](Episodes/Prerequisites.md).

<a id="learning-path"></a>

## Learning sequence (all IDs exactly once)

| Level | Focus | Core modules | Planned videos |
|---|---|---:|---:|
| [1](#learn-level-1) | C# and Unity essentials | 19 | 49 |
| [2](#learn-level-2) | Basic data structures and algorithms | 18 | 37 |
| [3](#learn-level-3) | Engineering principles and foundational patterns | 25 | 51 |
| [4](#learn-level-4) | Advanced patterns and modern libraries | 30 | 63 |
| [5](#learn-level-5) | Gameplay, architecture and Editor tools | 35 | 88 |
| [6](#learn-level-6) | Mobile production, performance and LiveOps | 29 | 69 |
| [7](#learn-level-7) | Advanced algorithms for games | 47 | 104 |
| [8](#learn-level-8) | Data-oriented Unity and advanced technologies | 11 | 31 |

The levels contain 214 modules and 492 planned videos. The five M00 setup episodes precede Level 1. The optional [X01–X04 projects](PlatformDemoStandards.md#showcases) follow their technical prerequisites. The separate 20-lesson C# introduction uses its own CF numbering.

Use the [subject catalog](#catalog) to find a demo or its acceptance criteria by ID. For the dependencies between modules, see the [delivery plan](DeliveryPlan.md).

<a id="learn-level-1"></a>

### Level 1 — Essentials

Read how assignment, composition and events affect a small game system. Start with two inventory values in CS01. By QA01 you can turn a prediction into a named NUnit assertion and inspect the result.

1. CS01 — Value and Reference Types
2. CS02 — Class Struct Interface Composition
3. CS03 — Generics and Constraints
4. CS04 — Delegate Event Lambda
5. CS05 — Collections Equality Hashing
6. CS06 — LINQ Deferred Execution
7. CS07 — Exceptions and Contracts
8. ENG01 — Big O and Amortized Analysis
9. ENG02 — OOP and Composition
10. U01 — Lifecycle and Scenes
11. U02 — GameObject Prefab Serialization
12. U03 — Input System and Touch
13. U04 — Vectors Dot Cross
14. U05 — Transform Matrix Quaternion
15. U06 — Interpolation Easing Bezier
16. U07 — Physics Raycast Collision
17. U08 — UI Animation Responsive Layout
18. QA01 — NUnit Unit Testing
19. QA05 — Git Branching Code Review

<a id="learn-level-2"></a>

### Level 2 — Basic data structures and algorithms

Represent a sequence of moves with a stack, explore adjacent swaps and learn to bound recursive calls. In DS03 the observable checks are the order of undo operations and what happens on an empty history.

1. DS01 — Dynamic Array
2. DS02 — Linked List
3. DS03 — Stack
4. DS04 — Queue & Deque
5. DS05 — Hash Table & Hash Set
6. SE01 — Linear Search
7. S01 — Bubble Sort
8. S02 — Selection Sort
9. S03 — Insertion Sort
10. SE02 — Binary Search
11. AD01 — Recursion
12. AD02 — Divide and Conquer
13. S04 — Merge Sort
14. S05 — Quick Sort
15. AD08 — Two Pointers
16. AD07 — Sliding Window
17. AD09 — Prefix Sum
18. AD10 — Bitmasking

<a id="learn-level-3"></a>

### Level 3 — Engineering and foundational patterns

Separate responsibilities and make object lifetimes explicit. P03 asks you to detach a health display from its publisher and verify that later changes produce no callback. The historical pattern demos are references for comparison.

1. ENG03 — Single Responsibility
2. ENG04 — Open Closed and Liskov
3. ENG05 — Interface Segregation and DIP
4. ENG06 — GRASP Cohesion Coupling
5. ENG07 — DRY KISS YAGNI Refactoring
6. ENG08 — Code Smells and Review
7. P01 — Component
8. P02 — Singleton
9. P03 — Observer
10. P04 — Event Bus
11. P05 — State
12. P06 — Strategy
13. P07 — Command
14. P08 — Simple Factory
15. P09 — Factory Method
16. P10 — Abstract Factory
17. P11 — Prototype
18. P12 — Builder
19. P13 — Object Pool
20. QA02 — Test Doubles Integration
21. QA03 — PlayMode UI Testing
22. QA04 — Property-Based Invariant Testing
23. CS08 — Async Await Cancellation
24. CS09 — Managed Memory Allocation
25. CS10 — Concurrency Synchronization

<a id="learn-level-4"></a>

### Level 4 — Advanced patterns and modern libraries

Follow dependencies through a scene and decide which object owns a service, task or subscription. In T07, unload the scene during mission loading and observe cancellation and exception handling.

1. P14 — Flyweight
2. P15 — Type Object
3. P16 — Decorator
4. P17 — Adapter
5. P18 — Facade
6. P19 — Proxy
7. P20 — Bridge
8. P21 — Composite
9. P22 — Chain of Responsibility
10. P23 — Mediator
11. P24 — Memento
12. P25 — Iterator
13. P26 — Interpreter
14. P27 — Visitor
15. P28 — Template Method
16. P29 — Subclass Sandbox
17. P30 — Event Queue
18. P31 — Service Locator
19. P32 — Dependency Injection
20. P33 — MVC
21. P34 — MVP
22. T03 — VContainer
23. T04 — Reflex
24. T07 — UniTask
25. T06 — R3
26. T08 — MessagePipe
27. T11 — ObservableCollections
28. T12 — UI Toolkit Data Binding
29. T21 — NSubstitute
30. A10 — Test-Driven Development

<a id="learn-level-5"></a>

### Level 5 — Gameplay, architecture and tools

Build features that outlive a single play session and tools for authoring their data. For GP05, exercise recovery and migration using versioned progress. The mobile and delivery modules add evidence from the actual build environment.

1. GP01 — Grid and Board
2. GP02 — Match-3
3. GP03 — Match-3D
4. GP04 — Level Generation and Validation
5. GP05 — Progression and Save
6. GP06 — Economy and Rewards
7. GP07 — Tutorial and Onboarding
8. GP08 — Feedback Systems
9. MOB01 — Android Build Deployment
10. MOB02 — iOS Build Deployment
11. MOB03 — Touch Gestures Safe Area
12. MOB04 — App Lifecycle Persistence
13. T14 — Newtonsoft.Json
14. T15 — Addressables
15. T09 — Unity Atoms
16. T10 — UnityHFSM
17. A01 — Clean Architecture
18. A02 — MVVM
19. A03 — MVP
20. A04 — Event-Driven Architecture
21. A05 — Data-Driven Architecture
22. A07 — Modular Architecture
23. A08 — Feature-Based Architecture
24. A09 — Hexagonal Architecture
25. ED01 — Custom Inspector PropertyDrawer
26. ED02 — EditorWindow UI Toolkit
27. ED03 — SerializedObject Undo Prefab Overrides
28. ED04 — ScriptableObject Authoring
29. ED05 — AssetDatabase Import Pipeline
30. ED06 — Scene Prefab Validation
31. ED07 — Automated Scene Build Generation
32. ED08 — Reusable UPM Package
33. QA06 — CI Unity Test Automation
34. QA07 — Automated Build Release
35. QA08 — Debugging Observability

<a id="learn-level-6"></a>

### Level 6 — Mobile production and optimization

Measure a repeatable workload on a named device, then use measurements to evaluate a change. CAP01 brings the mobile Match-3 slice onto a physical device. CAP02 adds an offline path and content rollback to Match-3D.

1. MOB05 — Mobile Graphics Quality
2. MOB06 — Build Size Asset Compression
3. MOB07 — In-App Purchase
4. MOB08 — Ads and Consent
5. PERF01 — Profiler and Frame Budget
6. PERF02 — Memory Profiler
7. PERF03 — GC Allocations
8. PERF04 — Rendering Batching Instancing
9. PERF05 — Canvas UI Optimization
10. PERF06 — Physics Optimization
11. PERF07 — Loading Frame Spikes
12. PERF08 — Thermal Long Session
13. P35 — Dirty Flag
14. P36 — Spatial Partition
15. P37 — Data Locality
16. P38 — Update Method
17. P39 — Game Loop
18. P40 — Double Buffer
19. T22 — Unity Performance Testing
20. LIVE01 — Remote Addressables Catalog
21. LIVE02 — CDN Content Delivery
22. LIVE03 — Offline Fallback Retry
23. LIVE04 — Content Update Rollback
24. LIVE05 — Remote Config Feature Flags
25. LIVE06 — Analytics Event Schema
26. LIVE07 — A/B Testing
27. LIVE08 — Live Events Operations
28. CAP01 — Mobile Match-3
29. CAP02 — Match-3D LiveOps

<a id="learn-level-7"></a>

### Level 7 — Advanced computer science

Make algorithm assumptions visible and compare results with an independent reference. For G04, compare the cost returned by A* with Dijkstra on the same obstacle map and explain the heuristic and reopening policy.

1. DS06 — Heap & Priority Queue
2. S06 — Heap Sort
3. S07 — Counting Sort
4. S08 — Radix Sort
5. S09 — Bucket Sort
6. S10 — Shell Sort
7. SE03 — Jump Search
8. SE04 — Interpolation Search
9. SE05 — Exponential Search
10. SE06 — Knuth-Morris-Pratt
11. SE07 — Rabin-Karp
12. SE08 — Boyer-Moore
13. DS07 — Binary Search Tree
14. DS08 — AVL Tree
15. DS09 — Red-Black Tree
16. DS10 — Trie
17. DS11 — Disjoint Set
18. DS12 — Graph
19. AD04 — Memoization & Tabulation
20. AD03 — Dynamic Programming
21. AD05 — Greedy Algorithm
22. AD06 — Backtracking
23. DS13 — Segment Tree
24. DS14 — Fenwick Tree
25. G01 — BFS
26. G02 — DFS
27. G03 — Dijkstra
28. G04 — A*
29. G05 — Bellman-Ford
30. G06 — Floyd-Warshall
31. G07 — Topological Sort
32. G08 — Kruskal
33. G09 — Prim
34. G10 — Tarjan SCC
35. GA01 — Flood Fill
36. GA02 — Quadtree & Octree
37. GA03 — Sweep and Prune
38. GA04 — Separating Axis Theorem
39. GA05 — Bresenham
40. GA06 — Perlin Noise
41. GA07 — Poisson Disk Sampling
42. GA08 — Cellular Automata
43. GA09 — Wave Function Collapse
44. GA10 — Boids
45. GA11 — Minimax & Alpha-Beta
46. GA12 — Binary Space Partitioning
47. P41 — Bytecode

<a id="learn-level-8"></a>

### Level 8 — Advanced technologies and legacy studies

Compare outcomes and measured costs as the implementation moves to Jobs, Burst and Entities. Use isolated profiles for the later legacy libraries so each example has a reproducible dependency set.

1. T20 — Unity Mathematics
2. T16 — Unity Collections
3. T17 — Unity Job System
4. T18 — Unity Burst
5. T19 — Unity Entities
6. A06 — Data-Oriented Architecture
7. T23 — NuGetForUnity
8. T13 — MemoryPack
9. T01 — Zenject
10. T02 — Extenject
11. T05 — UniRx

<a id="catalog"></a>

## Subject catalog

The 23 phases group related subjects for lookup. Phase 01 contains design patterns taught in Level 3. The first core lesson is CS01 in [Level 1](#learn-level-1).

| Subject | Module ranges |
|---|---|
| Design patterns | [Fundamentals (P01–P07)](#subject-01) · [Object Creation (P08–P13)](#subject-02) · [Structural Patterns (P14–P21)](#subject-03) · [Behavioral Patterns (P22–P28)](#subject-04) · [Game Programming & Architecture Patterns (P29–P41)](#subject-05) |
| Libraries and architectures | [Production Libraries & Technologies (T01–T23)](#subject-06) · [Architecture Examples (A01–A10)](#subject-07) |
| Computer science | [Data Structures (DS01–DS14)](#subject-08) · [Sorting (S01–S10)](#subject-09) · [Searching (SE01–SE08)](#subject-10) · [Graph & Pathfinding (G01–G10)](#subject-11) · [Algorithm Design Techniques (AD01–AD10)](#subject-12) · [Game-Specific Algorithms (GA01–GA12)](#subject-13) |
| Language and Unity foundations | [C# Foundations (CS01–CS10)](#subject-14) · [Engineering Principles (ENG01–ENG08)](#subject-15) · [Unity Foundations & Mathematics (U01–U08)](#subject-16) |
| Gameplay and production | [Gameplay Systems (GP01–GP08)](#subject-17) · [Editor Tooling (ED01–ED08)](#subject-18) · [Mobile Development (MOB01–MOB08)](#subject-19) · [Profiling & Optimization (PERF01–PERF08)](#subject-20) · [LiveOps & Remote Content (LIVE01–LIVE08)](#subject-21) · [Testing Git & Delivery (QA01–QA08)](#subject-22) |
| Portfolio projects | [Portfolio Capstones (CAP01–CAP02)](#subject-23) |

Each row names the demo, genre, dimension, primary target, learning level and the specific behavior to verify. Target codes are **W** for a built Web player, **D** for desktop, **M** for Android-first mobile, **I** for iOS and **E** for Editor or tests. For E, the dimension describes the sample context. Record evidence per OS, device or browser following the [platform standards](PlatformDemoStandards.md).

The [status ledger](ModuleStatus.md) identifies the historical P01–P13 examples awaiting review. Use the catalog row when choosing a course demo and the [pattern archive](PatternIndex.md) when inspecting the earlier implementation.

<a id="subject-01"></a>

## Phase 01 — Fundamentals

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| P01 | Component | Platformer actor abilities | Platformer | 2D | W | 3 | Disable one component without breaking others |
| P02 | Singleton | Game clock | Racing | 3D | D | 3 | Reject duplicates; scene reload safe |
| P03 | Observer | Health HUD notifications | Action | 2D | M | 3 | No callbacks after unsubscribe |
| P04 | Event Bus | Quest and achievement events | RPG | 2.5D | D | 3 | Independent publishers and listeners |
| P05 | State | Guard patrol/chase/attack | Stealth | 3D | D | 3 | Explicit valid transitions |
| P06 | Strategy | Switchable turret targeting | Tower defense | 2.5D | M | 3 | Swap algorithm without changing caller |
| P07 | Command | Undo and replay moves | Puzzle | 2D | W | 3 | Replay deterministic; undo restores state |

<a id="subject-02"></a>

## Phase 02 — Object Creation

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| P08 | Simple Factory | Central enemy creation | Survival | 2D | W | 3 | Unsupported type rejected |
| P09 | Factory Method | Specialized spawners | Shooter | 3D | D | 3 | New creator preserves contract |
| P10 | Abstract Factory | Compatible faction units | RTS | 2.5D | D | 3 | No mismatched family parts |
| P11 | Prototype | Clone configured vehicles | Racing | 3D | D | 3 | Mutable clone data independent |
| P12 | Builder | Robot assembly | Simulation | 3D | D | 3 | Reject incomplete configurations |
| P13 | Object Pool | Reusable projectiles | Arcade shooter | 2D | M | 3 | Fixed creation count; reuse/reset/exhaustion |

<a id="subject-03"></a>

## Phase 03 — Structural Patterns

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| P14 | Flyweight | Forest shared intrinsic tree data | Survival | 3D | D | 4 | Share immutable data; distinct positions |
| P15 | Type Object | Data-driven enemy archetypes | RPG | 2.5D | M | 4 | Add archetype without subclass |
| P16 | Decorator | Stackable projectile effects | Shooter | 2D | W | 4 | Order and independent modifier tests |
| P17 | Adapter | Legacy robot movement APIs | Puzzle | 3D | D | 4 | Convert units and commands consistently |
| P18 | Facade | Battle startup orchestration | RTS | 2.5D | D | 4 | Validate failure and startup order |
| P19 | Proxy | Permission-gated treasure vault | Adventure | 3D | W | 4 | Denied access never invokes real subject |
| P20 | Bridge | Weapon and firing implementations | Action | 3D | D | 4 | Independent variation of both axes |
| P21 | Composite | Army squad hierarchy | RTS | 2.5D | M | 4 | Recursive operations and cycle rejection |

<a id="subject-04"></a>

## Phase 04 — Behavioral Patterns

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| P22 | Chain of Responsibility | Shield armor health pipeline | Action | 2D | M | 4 | Damage conservation and stopping |
| P23 | Mediator | Mission lobby | Co-op simulation | 2D | W | 4 | Ready state without peer coupling |
| P24 | Memento | Restore transform snapshots | Puzzle | 3D | D | 4 | Immutable snapshot; no aliasing |
| P25 | Iterator | Drone patrol traversal | Stealth | 2.5D | D | 4 | Independent traversal and empty route |
| P26 | Interpreter | Robot command language | Puzzle | 3D | W | 4 | Invalid program leaves state unchanged |
| P27 | Visitor | Healing and cost operations on unit types | RTS | 2.5D | D | 4 | Double dispatch for each concrete unit |
| P28 | Template Method | Aggressive and cautious enemy AI | Action | 3D | D | 4 | Common sequence with different hooks |

<a id="subject-05"></a>

## Phase 05 — Game Programming & Architecture Patterns

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| P29 | Subclass Sandbox | Dash and heal abilities | Action | 2D | M | 4 | Protected primitives enforce invariants |
| P30 | Event Queue | Queued quest notifications | RPG | 2D | W | 4 | FIFO and bounded draining |
| P31 | Service Locator | Replaceable audio service | Rhythm | 2D | D | 4 | Missing/duplicate registration handled |
| P32 | Dependency Injection | Delivery service composition | Management | 2.5D | D | 4 | Constructor-injected fake; no global lookup |
| P33 | MVC | Health screen | RPG | 2D | W | 4 | Independent model and controller-mediated input |
| P34 | MVP | Shop and inventory | Management | 2D | M | 4 | Presenter tested with fake view |
| P35 | Dirty Flag | Cached power network | Simulation | 2.5D | D | 6 | Recalculate only after changes |
| P36 | Spatial Partition | Grid neighbor search | Survival | 2D | D | 6 | Results equal brute-force query |
| P37 | Data Locality | Contiguous unit simulation | RTS | 2.5D | D | 6 | Equal checksums; measured benchmark |
| P38 | Update Method | Central simulation ticking | Management | 2.5D | D | 6 | Safe registration changes during tick |
| P39 | Game Loop | Fixed-step simulation | Racing | 3D | D | 6 | Equal elapsed time yields equivalent ticks |
| P40 | Double Buffer | Conway life simulation | Simulation | 2D | W | 6 | Generation independent of traversal order |
| P41 | Bytecode | Robot virtual machine | Puzzle | 3D | W | 7 | Bounds and invalid opcode handling |

<a id="subject-06"></a>

## Phase 06 — Production Libraries & Technologies

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| T01 | Zenject | Legacy RPG inventory bindings | RPG | 2.5D | D | 8 | Isolated dependency profile; factory and scope tests |
| T02 | Extenject | Legacy tower defense factories | Tower defense | 3D | D | 8 | Separate profile; no Zenject coexistence |
| T03 | VContainer | Mission scene scopes and entry points | Adventure | 3D | D | 4 | Scope disposal and interface binding |
| T04 | Reflex | Racing service composition | Racing | 3D | D | 4 | Lifetime and scene injection verified |
| T05 | UniRx | Legacy reactive health and ammo | Shooter | 2D | D | 8 | Dispose subscriptions; migration note |
| T06 | R3 | Reactive inventory filters | Management | 2D | M | 4 | Lifecycle, errors and subscription disposal |
| T07 | UniTask | Cancelable asynchronous mission loading | Adventure | 3D | D | 4 | Cancel on scene unload; observe exceptions |
| T08 | MessagePipe | Typed achievement notifications | Arcade | 2D | M | 4 | Subscribe/publish/dispose and scope behavior |
| T09 | Unity Atoms | ScriptableObject quests/events | RPG | 2.5D | D | 5 | Reset runtime state between sessions |
| T10 | UnityHFSM | Hierarchical boss AI | Action | 3D | D | 5 | Nested state transition and exit |
| T11 | ObservableCollections | Reactive inventory list | Management | 2D | M | 4 | Collection changes update view once |
| T12 | UI Toolkit Data Binding | Character upgrade view | RPG | 2D | W | 4 | Binding direction and lifecycle |
| T13 | MemoryPack | Versioned binary save | Simulation | 2.5D | D | 8 | Roundtrip, corrupt data, compatibility and AOT gate |
| T14 | Newtonsoft.Json | Versioned profile save | Adventure | 2D | M | 5 | Roundtrip and migration; AOT gate |
| T15 | Addressables | Load/release map and prefab | Adventure | 3D | D | 5 | Handle release and cancellation |
| T16 | Unity Collections | Native array unit simulation | RTS | 2.5D | D | 8 | Allocator ownership and disposal |
| T17 | Unity Job System | Parallel unit position calculations | RTS | 3D | D | 8 | Complete dependencies before access/dispose |
| T18 | Unity Burst | Compare compiled computations | Simulation | 3D | D | 8 | Same results within tolerance; actual timing |
| T19 | Unity Entities | ECS battle simulation | RTS | 3D | D | 8 | Baking, system ordering and world teardown |
| T20 | Unity Mathematics | Vector-based flock motion | Simulation | 3D | D | 8 | Finite and equivalent math results |
| T21 | NSubstitute | Mock purchase service | Management | 2D | E | 4 | Interaction and state tests; Editor compatibility |
| T22 | Unity Performance Testing | Pooling benchmark suite | Arcade | 2D | E | 6 | Repeatable warmup and samples |
| T23 | NuGetForUnity | Install .NET utility reproducibly | Educational | 2D | E | 8 | Pinned restore and clean clone reproducibility |

<a id="subject-07"></a>

## Phase 07 — Architecture Examples

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| A01 | Clean Architecture | Mission use cases with VContainer/UniTask | Adventure | 3D | D | 5 | Domain independent of infrastructure; fake port tests |
| A02 | MVVM | Character view with R3/VContainer/UI Toolkit | RPG | 2D | M | 5 | ViewModel has no scene reference |
| A03 | MVP | Shop with Reflex/R3 | Management | 2D | M | 5 | Presenter works with fake view |
| A04 | Event-Driven Architecture | Quest/rewards with MessagePipe/VContainer | RPG | 2.5D | D | 5 | Idempotent events; subscription cleanup |
| A05 | Data-Driven Architecture | Enemy configurations with Unity Atoms | Tower defense | 2.5D | W | 5 | Change authored data without code |
| A06 | Data-Oriented Architecture | ECS/Jobs/Burst battle | RTS | 3D | D | 8 | Equivalent outcomes and benchmark |
| A07 | Modular Architecture | Load/unload features with VContainer/Addressables | Adventure | 3D | D | 5 | No retained handles or cross-feature coupling |
| A08 | Feature-Based Architecture | Independent features with R3/UniTask/VContainer | Puzzle | 2D | M | 5 | Feature teardown and boundary tests |
| A09 | Hexagonal Architecture | Save and gameplay ports/adapters | Simulation | 2.5D | D | 5 | Swap storage without core changes |
| A10 | Test-Driven Development | Purchase red-green-refactor with NUnit/NSubstitute | Management | 2D | E | 4 | Record failing test then passing implementation |

<a id="subject-08"></a>

## Phase 08 — Data Structures

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| DS01 | Dynamic Array | Growing inventory | Management | 2D | W | 2 | Capacity, bounds, amortized append |
| DS02 | Linked List | Linked train wagons | Simulation | 2.5D | W | 2 | Head/tail and bidirectional links |
| DS03 | Stack | Undo history | Puzzle | 2D | W | 2 | LIFO and empty behavior |
| DS04 | Queue & Deque | Factory production line | Management | 2.5D | W | 2 | FIFO, wraparound and both ends |
| DS05 | Hash Table & Hash Set | Player/item registry | RPG | 2D | W | 2 | Collisions, resize and equality |
| DS06 | Heap & Priority Queue | Priority rescue missions | Strategy | 2D | W | 7 | Heap invariant and extraction order |
| DS07 | Binary Search Tree | Ordered item lookup | RPG | 2D | W | 7 | Deletion cases and ordered traversal |
| DS08 | AVL Tree | Self-balancing resource tree | Management | 2D | W | 7 | Rotations and height invariant |
| DS09 | Red-Black Tree | Balanced score index | Arcade | 2D | W | 7 | Color and black-height invariants |
| DS10 | Trie | Command autocomplete | Adventure | 2D | W | 7 | Prefix matches and deletion |
| DS11 | Disjoint Set | Connected territory regions | RTS | 2D | W | 7 | Union and path compression preserve partitions |
| DS12 | Graph | City travel network | Strategy | 2.5D | W | 7 | Adjacency list/matrix and direction |
| DS13 | Segment Tree | Regional resource ranges | Management | 2D | W | 7 | Update/query matches brute force |
| DS14 | Fenwick Tree | Score prefix sums | Arcade | 2D | W | 7 | Index boundaries and prefix sum oracle |

<a id="subject-09"></a>

## Phase 09 — Sorting

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| S01 | Bubble Sort | Adjacent swap visualizer | Educational | 2D | W | 2 | Stable order and early termination |
| S02 | Selection Sort | Minimum selection visualizer | Educational | 2D | W | 2 | Sorted permutation; instability example |
| S03 | Insertion Sort | Incremental card sorting | Card | 2D | W | 2 | Stable sorted prefix |
| S04 | Merge Sort | Merge ranked player lists | Educational | 2D | W | 2 | Stable merge and auxiliary memory |
| S05 | Quick Sort | Partition player ranks | Educational | 2D | W | 2 | Duplicate handling and worst-case input |
| S06 | Heap Sort | Heap extraction animation | Educational | 2D | W | 7 | Heap invariant and sorted permutation |
| S07 | Counting Sort | Integer loot rarity sorting | RPG | 2D | W | 7 | Bounded key range and stable variant |
| S08 | Radix Sort | Sort numeric item identifiers | Management | 2D | W | 7 | Stable passes and supported key domain |
| S09 | Bucket Sort | Distribution-based item ranks | Educational | 2D | W | 7 | Distribution assumptions and bucket extremes |
| S10 | Shell Sort | Gap insertion visualizer | Educational | 2D | W | 7 | Gap sequence documented; sorted permutation |

<a id="subject-10"></a>

## Phase 10 — Searching

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| SE01 | Linear Search | Unsorted inventory | RPG | 2D | W | 2 | Found/missing and first-match contract |
| SE02 | Binary Search | Sorted leaderboard | Arcade | 2D | W | 2 | Bounds, duplicates and sorted precondition |
| SE03 | Jump Search | Sorted item catalog | Management | 2D | W | 7 | Jump boundaries and target outside range |
| SE04 | Interpolation Search | Numeric player IDs | Management | 2D | W | 7 | Uniform assumption and constant-value case |
| SE05 | Exponential Search | Growing sorted range | Educational | 2D | W | 7 | Safe expansion and missing target |
| SE06 | Knuth-Morris-Pratt | Dialogue pattern search | Adventure | 2D | W | 7 | Prefix table and overlapping matches |
| SE07 | Rabin-Karp | Rolling hash text matching | Mystery | 2D | W | 7 | Verify collision candidates |
| SE08 | Boyer-Moore | Log text matching | Mystery | 2D | W | 7 | Specify heuristic variant; match naive oracle |

<a id="subject-11"></a>

## Phase 11 — Graph & Pathfinding

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| G01 | BFS | Unweighted maze shortest path | Puzzle | 2D | W | 7 | Shortest edge count; unreachable nodes |
| G02 | DFS | Cave traversal | Adventure | 2D | W | 7 | Visit once; disconnected graph |
| G03 | Dijkstra | Weighted route planning | Strategy | 2.5D | W | 7 | Reject negative weights; compare oracle |
| G04 | A* | Obstacle navigation | Stealth | 3D | D | 7 | Admissible heuristic; reopen policy; compare Dijkstra |
| G05 | Bellman-Ford | Travel credits with negative edges | Strategy | 2D | W | 7 | Detect reachable negative cycles |
| G06 | Floyd-Warshall | All-pairs city routes | Management | 2D | W | 7 | Unreachable and negative-cycle reporting |
| G07 | Topological Sort | Technology dependency tree | RTS | 2D | W | 7 | Valid order and cycle detection |
| G08 | Kruskal | Minimum-cost electricity network | Management | 2.5D | W | 7 | Minimum forest; disconnected cases |
| G09 | Prim | Minimum-cost road network | Strategy | 2.5D | W | 7 | Compare forest weight with Kruskal |
| G10 | Tarjan SCC | One-way portal regions | Adventure | 2D | W | 7 | Correct SCC partition and self-loops |

<a id="subject-12"></a>

## Phase 12 — Algorithm Design Techniques

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| AD01 | Recursion | Fractal trees | Simulation | 2D | W | 2 | Base case and bounded depth |
| AD02 | Divide and Conquer | Map subdivision | Strategy | 2D | W | 2 | Subproblem termination and correct combination |
| AD03 | Dynamic Programming | 0/1 knapsack inventory | RPG | 2D | W | 7 | Compare small brute-force optimal value |
| AD04 | Memoization & Tabulation | Repeated crafting cost | Management | 2D | W | 7 | Equivalent result and call counts |
| AD05 | Greedy Algorithm | Interval scheduling | Management | 2D | W | 7 | Optimality assumptions; counterexample |
| AD06 | Backtracking | Sudoku solver | Puzzle | 2D | W | 7 | Valid solution or no solution; undo state |
| AD07 | Sliding Window | Rolling damage statistics | Action | 2D | W | 2 | Compare naive windows and boundary sizes |
| AD08 | Two Pointers | Sorted item pairing | Puzzle | 2D | W | 2 | Compare pair existence with brute force |
| AD09 | Prefix Sum | Range score queries | Arcade | 2D | W | 2 | Range bounds and numeric overflow |
| AD10 | Bitmasking | Ability permission flags | RPG | 2D | W | 2 | Set/clear/test and unknown flags |

<a id="subject-13"></a>

## Phase 13 — Game-Specific Algorithms

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| GA01 | Flood Fill | Region painting | Puzzle | 2D | M | 7 | Connectivity and bounded traversal |
| GA02 | Quadtree & Octree | Spatial queries | Strategy | 2D/3D | D | 7 | Query equals brute force; moving objects |
| GA03 | Sweep and Prune | Broad-phase collision candidates | Physics puzzle | 2.5D | D | 7 | No missed overlaps; tie handling |
| GA04 | Separating Axis Theorem | Convex polygon collision | Physics puzzle | 2D | W | 7 | Touching convention and convex assumptions |
| GA05 | Bresenham | Grid line of sight | Tactics | 2D | W | 7 | All octants and endpoints |
| GA06 | Perlin Noise | Seeded procedural terrain | Exploration | 3D | D | 7 | Repeatability and bounds |
| GA07 | Poisson Disk Sampling | Natural vegetation placement | Survival | 3D | D | 7 | Minimum separation invariant |
| GA08 | Cellular Automata | Procedural caves | Adventure | 2D | W | 7 | Seed and boundary policy |
| GA09 | Wave Function Collapse | Constraint tile maps | Puzzle | 2.5D | D | 7 | Valid adjacency or explicit contradiction |
| GA10 | Boids | Flocking birds/fish | Simulation | 3D | D | 7 | Separation/alignment/cohesion; finite values |
| GA11 | Minimax & Alpha-Beta | Turn-based opponent | Board game | 2D | W | 7 | Equal score to minimax; fewer/equal nodes |
| GA12 | Binary Space Partitioning | Procedural dungeon | Roguelike | 2.5D | D | 7 | Nonoverlap and connected rooms |

<a id="subject-14"></a>

## Phase 14 — C# Foundations

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| CS01 | Value and Reference Types | Item copies vs shared references | Inventory | 2D | W | 1 | Demonstrate aliasing and independent value copies |
| CS02 | Class Struct Interface Composition | Composable abilities | RPG | 3D | D | 1 | Swap ability without changing actor |
| CS03 | Generics and Constraints | Typed item containers | Inventory | 2D | W | 1 | Type safety and boundary tests |
| CS04 | Delegate Event Lambda | Score notifications | Arcade | 2D | W | 1 | Subscribe/unsubscribe and closure behavior |
| CS05 | Collections Equality Hashing | Item catalog | Management | 2D | W | 1 | Equality/hash contract and collection choice |
| CS06 | LINQ Deferred Execution | Quest filtering | RPG | 2D | D | 1 | Deferred enumeration and allocation measurement |
| CS07 | Exceptions and Contracts | Validated save input | Adventure | 2D | D | 1 | Contract versus expected failure |
| CS08 | Async Await Cancellation | Cancelable content request | Adventure | 2D | D | 3 | Cancellation and exception propagation |
| CS09 | Managed Memory Allocation | Boxing and closure laboratory | Educational | 2D | D | 3 | Measured allocation contrast |
| CS10 | Concurrency Synchronization | Producer-consumer queue | Simulation | 2D | D | 3 | Race-free bounded queue; main-thread handoff |

<a id="subject-15"></a>

## Phase 15 — Engineering Principles

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| ENG01 | Big O and Amortized Analysis | Operation-count laboratory | Educational | 2D | W | 1 | Separate asymptotic theory and measurements |
| ENG02 | OOP and Composition | Character abilities | Action | 3D | D | 1 | Compare inheritance and composition |
| ENG03 | Single Responsibility | Split gameplay controller | Action | 2D | D | 3 | Separate input/model/presentation |
| ENG04 | Open Closed and Liskov | Extensible rewards | RPG | 2D | D | 3 | Extension and substitutability tests |
| ENG05 | Interface Segregation and DIP | Small gameplay ports | Management | 2D | D | 3 | High-level code independent of concrete adapters |
| ENG06 | GRASP Cohesion Coupling | Matching responsibilities | Puzzle | 2D | M | 3 | Justify responsibility assignment |
| ENG07 | DRY KISS YAGNI Refactoring | Simplify duplicated rules | Puzzle | 2D | D | 3 | Characterization tests preserve behavior |
| ENG08 | Code Smells and Review | Refactor fragile feature | Adventure | 2.5D | D | 3 | Document before/after and trade-offs |

<a id="subject-16"></a>

## Phase 16 — Unity Foundations & Mathematics

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| U01 | Lifecycle and Scenes | Room transitions | Adventure | 3D | D | 1 | Lifecycle order and unload |
| U02 | GameObject Prefab Serialization | Reusable obstacles | Platformer | 2.5D | D | 1 | Prefab overrides and serialized references |
| U03 | Input System and Touch | Drag and aim | Arcade | 2D | M | 1 | Mouse/touch parity and action disposal |
| U04 | Vectors Dot Cross | Vision cone and aim | Stealth | 3D | D | 1 | Direction and angle invariants |
| U05 | Transform Matrix Quaternion | Parented spacecraft | Space sim | 3D | D | 1 | Local/world conversions; normalized rotations |
| U06 | Interpolation Easing Bezier | Moving platforms | Platformer | 2.5D | W | 1 | Endpoint and time invariance |
| U07 | Physics Raycast Collision | Physics playground | Physics puzzle | 3D | D | 1 | Fixed step and layer filtering |
| U08 | UI Animation Responsive Layout | Accessible pause menu | Arcade | 2D | M | 1 | Safe areas and aspect ratios |

<a id="subject-17"></a>

## Phase 17 — Gameplay Systems

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| GP01 | Grid and Board | Puzzle board coordinates | Puzzle | 2D | M | 5 | Bounds and coordinate mapping |
| GP02 | Match-3 | Swap cascade and refill | Puzzle | 2D | M | 5 | Match legality; deterministic cascades |
| GP03 | Match-3D | Tap-select tray matching | Puzzle | 3D | M | 5 | Capacity and selection state |
| GP04 | Level Generation and Validation | Seeded playable boards | Puzzle | 2D | M | 5 | Solvability constraints and failure budget |
| GP05 | Progression and Save | Versioned progress | Adventure | 2D | M | 5 | Recovery and migration |
| GP06 | Economy and Rewards | Currency and boosters | Management | 2D | M | 5 | Idempotent grants and nonnegative balances |
| GP07 | Tutorial and Onboarding | Interruptible FTUE | Puzzle | 2.5D | M | 5 | Resume/restart without duplicate rewards |
| GP08 | Feedback Systems | Animation audio particles haptics | Rhythm | 3D | M | 5 | Respect mute/accessibility; safe cancellation |

<a id="subject-18"></a>

## Phase 18 — Editor Tooling

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| ED01 | Custom Inspector PropertyDrawer | Level settings inspector | Puzzle | 2D | E | 5 | Validation and multi-object behavior |
| ED02 | EditorWindow UI Toolkit | Grid level editor | Puzzle | 2D | E | 5 | Create/edit/save level data |
| ED03 | SerializedObject Undo Prefab Overrides | Content authoring | Platformer | 2.5D | E | 5 | Undo/redo and persistent overrides |
| ED04 | ScriptableObject Authoring | Enemy configuration editor | RPG | 3D | E | 5 | Validate authored assets; no runtime mutation |
| ED05 | AssetDatabase Import Pipeline | Sprite/content import | Adventure | 2D | E | 5 | Repeatable imports and stable GUIDs |
| ED06 | Scene Prefab Validation | Batch missing reference scan | Adventure | 3D | E | 5 | Report actionable paths; no destructive fixes |
| ED07 | Automated Scene Build Generation | Deterministic scene/build builder | Simulation | 3D | E | 5 | Repeat build without duplicates; no silent overwrite |
| ED08 | Reusable UPM Package | Package generic tooling | Educational | 2D | E | 5 | Clean project install and tests |

<a id="subject-19"></a>

## Phase 19 — Mobile Development

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| MOB01 | Android Build Deployment | Touch puzzle APK/AAB | Puzzle | 2D | M | 5 | Physical device smoke test and logcat |
| MOB02 | iOS Build Deployment | Touch puzzle Xcode export | Puzzle | 2D | I | 5 | macOS signing/build/device evidence; blocked if unavailable |
| MOB03 | Touch Gestures Safe Area | Drag and pinch board | Puzzle | 3D | M | 5 | Phone/tablet orientation and safe areas |
| MOB04 | App Lifecycle Persistence | Suspend/resume game | Adventure | 2D | M | 5 | Interrupt and recover without loss |
| MOB05 | Mobile Graphics Quality | Device-tier scene | Racing | 3D | M | 6 | Visual quality and frame-time comparison |
| MOB06 | Build Size Asset Compression | Asset budget report | Adventure | 2.5D | M | 6 | Compare actual build size and quality |
| MOB07 | In-App Purchase | Sandbox item purchase | Management | 2D | M | 6 | Idempotent grants; pending/failure/restore |
| MOB08 | Ads and Consent | Mock rewarded ads | Arcade | 2D | M | 6 | Consent gate; no reward on failure |

<a id="subject-20"></a>

## Phase 20 — Profiling & Optimization

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| PERF01 | Profiler and Frame Budget | Baseline gameplay | Arcade | 3D | M | 6 | CPU/GPU frame-time samples on device |
| PERF02 | Memory Profiler | Retained scene resources | Adventure | 3D | D | 6 | Snapshot before/after unload |
| PERF03 | GC Allocations | Hot-loop allocation lab | Arcade | 2D | M | 6 | Measured allocations after warmup |
| PERF04 | Rendering Batching Instancing | Crowd rendering | RTS | 3D | D | 6 | Frame Debugger and draw calls |
| PERF05 | Canvas UI Optimization | Scrolling item list | Management | 2D | M | 6 | Compare rebuilds and virtualization |
| PERF06 | Physics Optimization | Collision query lab | Physics puzzle | 3D | M | 6 | Layer filtering and equivalent results |
| PERF07 | Loading Frame Spikes | Incremental scene loading | Adventure | 3D | M | 6 | Cancellation and frame percentiles |
| PERF08 | Thermal Long Session | Sustained puzzle run | Puzzle | 3D | M | 6 | Device conditions and memory/frame trends |

<a id="subject-21"></a>

## Phase 21 — LiveOps & Remote Content

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| LIVE01 | Remote Addressables Catalog | Download level catalog | Puzzle | 2D | M | 6 | Update/release and fallback |
| LIVE02 | CDN Content Delivery | Versioned level hosting | Puzzle | 2D | W | 6 | HTTP cache/CORS and version manifest |
| LIVE03 | Offline Fallback Retry | Interrupted level download | Adventure | 2D | M | 6 | Bounded backoff, cancel and last-known-good |
| LIVE04 | Content Update Rollback | Broken catalog recovery | Puzzle | 2D | M | 6 | Compatible version and rollback drill |
| LIVE05 | Remote Config Feature Flags | Enable optional events | Management | 2D | M | 6 | Typed defaults and validation |
| LIVE06 | Analytics Event Schema | Puzzle telemetry | Puzzle | 2D | M | 6 | Consent-aware mock transport and schema |
| LIVE07 | A/B Testing | Tutorial variants | Puzzle | 2D | M | 6 | Deterministic bucketing and metric definition |
| LIVE08 | Live Events Operations | Scheduled challenges | Arcade | 2D | M | 6 | Clock abstraction and safe version changes |

<a id="subject-22"></a>

## Phase 22 — Testing Git & Delivery

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| QA01 | NUnit Unit Testing | Deterministic rules | Puzzle | 2D | E | 1 | Positive/negative/boundary coverage |
| QA02 | Test Doubles Integration | Fake storage and clock | Management | 2D | E | 3 | Contract and integration tests |
| QA03 | PlayMode UI Testing | Scene and interaction flow | Adventure | 3D | E | 3 | Lifecycle and clean teardown |
| QA04 | Property-Based Invariant Testing | Seeded random boards | Puzzle | 2D | E | 3 | Reproducible seed and invariant failures |
| QA05 | Git Branching Code Review | Small feature PR | Educational | 2D | E | 1 | Review diff and conflict exercise |
| QA06 | CI Unity Test Automation | Batchmode test artifacts | Educational | 2D | E | 5 | Actual runner logs; license/secret handling |
| QA07 | Automated Build Release | Versioned platform artifacts | Educational | 2D | E | 5 | Clean build, checksums and release notes |
| QA08 | Debugging Observability | Reproduce crash/error | Adventure | 3D | D | 5 | Actionable logs and regression test |

<a id="subject-23"></a>

## Phase 23 — Portfolio Capstones

| ID | Topic | Demo | Genre | Dimension | Primary target | Level | Specific acceptance evidence |
|---|---|---|---|---|---|---:|---|
| CAP01 | Mobile Match-3 | Board cascades level editor DI async save | Puzzle | 2D | M | 6 | Complete playable vertical slice with device evidence |
| CAP02 | Match-3D LiveOps | Selection tray remote levels economy | Puzzle | 3D | M | 6 | Complete vertical slice; offline and content rollback |

## Distribution (planned primary targets)

- W: 75
- D: 70
- M: 49
- E: 19
- I: 1

## Dimensions (includes Editor sample context)

- 2D: 126
- 3D: 53
- 2.5D: 34
- 2D/3D: 1
