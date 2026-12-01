# Technical prerequisites

Read this register alongside the prerequisite graph in [DeliveryPlan](../DeliveryPlan.md), the module catalog and the actual episode brief. Episode IDs remain stable. A module ID in the inputs refers to the module checkpoint. An episode ID refers only to that specific lesson. The course order applies to every learner. The owner records acceptance of engineering dependencies in ModuleStatus, or an explicit waiver and its reason.

The table also identifies records to collect when an activity involves a particular package, device or performance claim. Apply those conditions when the actual example requires them. A lesson may teach a comparison procedure before the corresponding measurement baseline is available, but a performance conclusion requires PERF01 evidence first. At an early mobile or Web lesson the domain example can be taught and tested separately from final platform acceptance. Preserve an outstanding acceptance item until its device or browser evidence exists. Prepare the [Android and Web tooling during M00](../Codex/TOOLCHAIN.md#platform-preparation-during-m00). Early target runs can produce dated evidence before the corresponding build lesson is completed. Check the remaining module gates in DeliveryPlan and ModuleStatus before acceptance.

Run `python3 Tools/Codex/check_episode_prerequisites.py` from the repository to check register syntax and catalog selectors. For a complete dependency-order check, optionally provide a text file containing the actual ordered episode IDs (one per line, including CF-E01–CF-E20). With that file, use `--episode CS01-E01` or `--json` to inspect resolved prerequisites. Without it, the tool does not claim to validate all episode positions or dependency cycles. An empty teaching dependency means the lesson can introduce its own concept, not that its demo passed. Record the actual starting files, scene or checkpoint in the brief and verify that the learner can reproduce the starting state.

## Reading the register

- **gate** identifies a module prerequisite from DeliveryPlan or a selected integration explicitly named in the catalog.
- **learn** identifies a concrete concept or earlier example used by a lesson. It is a preparation link, not a new module acceptance gate.
- **if** identifies a conditional dependency or an environment requirement. Its reason states when to apply it. Record applicability and actual results in the brief.
- Each row applies to all episodes matching its targets. Whole module selectors, inclusive same-family module ranges, individual episodes and catalog groups can be combined with spaces. `@android`, `@ios` and `@web` select planned primary targets, plus the corresponding integration projects. `@libraries` selects T01–T23 and their integrated A01–A10 examples. Self-references are excluded from group rules. A dash means the check concerns an external resource or prior knowledge rather than another catalog ID.
- Each lesson also has its own setup and demonstration in its technical brief. Independent lessons within one module may start from the same fixture. This register only names earlier episode IDs when a specific checkpoint or concept is reused.

| Targets | Inputs | Type | Why |
|---|---|---|---|
| M00-E01 | - | learn | Open the teaching checkout and locate the roadmap on the lesson branch. |
| M00-E02 M00-E03 | M00-E01 | learn | Use the project identity established in the inventory to select the intended Editor or inspect tracked assets. |
| M00-E04 | M00-E02 M00-E03 | learn | Use the identified project and baseline test assemblies to inspect real results. |
| M00-E05 | M00-E04 | learn | Derive the next teaching brief from the observed baseline and unresolved checks. |
| CS01 | M00-E04 | learn | Read one expected/actual assertion and locate its result in Test Runner before copying the inventory value. |
| CF-E01 | M00-E05 | learn | Begin C# programming after preparation. |
| CF-E02 | CF-E01 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E03 | CF-E02 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E04 | CF-E03 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E05 | CF-E04 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E06 | CF-E05 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E07 | CF-E06 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E08 | CF-E07 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E09 | CF-E08 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E10 | CF-E09 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E11 | CF-E10 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E12 | CF-E11 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E13 | CF-E12 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E14 | CF-E13 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E15 | CF-E14 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E16 | CF-E15 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E17 | CF-E16 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E18 | CF-E17 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E19 | CF-E18 | learn | Complete the preceding C# fundamentals lesson. |
| CF-E20 | CF-E19 | learn | Complete the preceding C# fundamentals lesson. |
| CS01 | CF-E20 | learn | Complete the C# fundamentals section before the inventory experiments. |
| CS01-E03 | CS01-E01 CS01-E02 | learn | A struct holding a list combines a copied value with a shared reference. |
| CS02 | CS01 | learn | Choose between identity, copied data and shared state when modelling an ability. |
| CS03 CS04 CS07 | CS02 | learn | The examples declare a typed container, callback signature or method boundary. |
| CS05 | CS03 | learn | Typed generic collections precede choosing an equality or indexing strategy. |
| CS06 | CS04 CS05 | learn | Deferred queries consume a collection and invoke a predicate. |
| CS08 | CS07 | learn | Distinguish asynchronous failure from a valid result. |
| CS09 | CS01 CS04 | learn | Identify a value conversion and a captured lambda when tracing allocations. |
| CS10 | DS04 | learn | The producer and consumer share queue operations before synchronization is introduced. |
| ENG01 | CS05 | learn | Count collection operations independently from elapsed time. |
| ENG02 | CS02 | learn | Compare capability composition with a class hierarchy. |
| ENG03-ENG07 | ENG02 | learn | Identify object responsibilities and contracts before redistributing them. |
| ENG08 | QA01 QA05 | learn | Read the diff and the regression for the changed behavior. |
| U01 U02 | CS02 | learn | Read a component class, field and method invoked by the Editor. |
| U03 | U01 CS04 | learn | Input subscriptions follow component lifecycle. |
| U04 | - | learn | Start with two positions in an explicit coordinate space. |
| U05 U06 | U04 | learn | Transform and interpolate vectors in a named coordinate space. |
| U07 | U01 U04 | learn | Relate the physics tick and query direction to the relevant scene. |
| U08 | U01 | learn | Distinguish the visible menu state from component lifecycle. |
| QA01 | M00-E04 CS07 | learn | Read the runner and the rule contract before writing a parameterized check. |
| QA02 | QA01 ENG05 | learn | Substitute a dependency while asserting the externally visible rule. |
| QA03 | QA01 U08 | learn | Run UI interactions in an actual scene and clean up between tests. |
| QA04 | QA01 | learn | Verify an invariant over deterministic generated inputs. |
| QA05 | M00-E01 | learn | Locate the repository and its current branch before reviewing a feature diff. |
| QA06 | QA01 QA05 | learn | Automate the existing test suite against an identified Git revision. |
| QA06 | - | if | CI execution requires a configured licensed runner and genuine test XML. |
| QA07 | QA06 | gate | DeliveryPlan places test automation before automated build and release. |
| QA08 | QA01 | learn | Confirm the reproduced behavior with a regression check. |
| DS01-DS14 S01-S10 SE01-SE08 | CS01-CS07 ENG01 | gate | DeliveryPlan requires the C# foundations and asymptotic analysis before these families. |
| S01-S10 | DS01 | gate | Sort an indexable array and account for its bounds and operations. |
| AD01 AD05 AD07-AD10 | CS05 ENG01 | learn | Represent the input and count the work on a concrete sample. |
| AD02 | AD01 | gate | Divide-and-conquer calls for a base case and a decreasing subproblem. |
| DS07-DS10 DS13 GA02 GA11 GA12 | AD01 | if | Before implementing a recursive tree variant, understand its base case and decreasing subproblem; an iterative walk uses its explicit frontier instead. |
| S04 S05 | AD02 | learn | Merge and partition subproblems, then account for their bounds. |
| S06 G03 G09 | DS06 | gate | These demos use heap extraction or a frontier priority queue. |
| S08 | S07 | learn | A stable counting pass is the planned radix pass. |
| S10 | S03 | learn | Shell Sort adapts an insertion pass to a gap. |
| SE03-SE05 | SE02 | learn | Apply the sorted search invariant after narrowing the candidate range. |
| SE06-SE08 | SE01 | gate | Start string matching with a simple search baseline. |
| AD03 | AD04 | gate | Memoization and tabulation precede the knapsack recurrence. |
| AD04 AD06 | AD01 | learn | Express the recursive subproblem and a terminating base case. |
| DS08 DS09 | DS07 | learn | Balance an existing binary search-tree ordering. |
| DS13 DS14 | AD09 | gate | Interpret queries and updates against prefix/range sums. |
| G01 G02 G07 G10 | DS03 DS04 DS12 | gate | Graph traversal uses graph representation, stack/queue frontiers or both. |
| G03-G06 G08 G09 | DS12 | learn | Represent weighted or directed edges before solving the graph problem. |
| G04 | G03 | learn | Compare A* to a Dijkstra reference on the same nonnegative graph. |
| G08 | DS11 | gate | Kruskal uses disjoint sets to reject cycle-forming edges. |
| G09-E02 | G08 | learn | Compare Prim's output cost with Kruskal. |
| GA01 | DS04 | learn | Track the fill frontier and avoid repeated cells. |
| GA02 GA12 | U04 | learn | Specify the coordinate bounds and split plane before subdividing a region. |
| GA11 | AD01 | learn | Assign a base-case score to a terminal game state and propagate scores up the decision tree. |
| GA03 GA04 GA05 GA06 GA07 GA10 | U04 | learn | Use coordinates, directions, distances or projections for these spatial demos. |
| GA08 | P40 | learn | Apply one generation to an unchanged source board. |
| GA09 | DS04 | learn | Keep a frontier of changed constraints to propagate. |
| P01-P34 | ENG02 | learn | Identify the object or component that owns each operation in the pattern. |
| P03 P04 T05 T06 T08 | CS04 | gate | Delegates, events and subscriptions precede these publishers and observers. |
| P32 T03 T04 | CS02 ENG05 | gate | Use explicit contracts and dependency inversion for composition. |
| T07 A01 A08 | CS08 | gate | The async examples depend on awaiting, propagation and cancellation. |
| T11 A02 A03 A08 | T06 | gate | The selected UI and architecture examples consume R3 streams. |
| A01 A02 A04 A07 A08 | T03 | gate | The catalog integrates VContainer in these demos. |
| A03 | T04 | gate | The integrated shop uses Reflex. |
| A01 A08 | T07 | gate | The catalog integrates UniTask in the selected use cases. |
| A02 | T12 | gate | MVVM explicitly uses UI Toolkit binding. |
| A04 | T08 | gate | The quest and reward architecture uses MessagePipe. |
| A05 | T09 | gate | The data-driven example uses Unity Atoms. |
| A07 LIVE01 | T15 | gate | The modular feature or remote catalog uses Addressables and its handle lifetime. |
| A10 | T21 QA02 | gate | The TDD purchase example uses both NUnit doubles and NSubstitute interactions. |
| A01-A09 | U01-U08 | gate | DeliveryPlan requires Unity foundations before runtime architecture. |
| A09 | ENG05 | learn | Distinguish core ports from external adapters. |
| T01 T02 | P32 | learn | Interpret an isolated legacy container using injection and object lifetime. |
| T05-E03 | T06 | learn | The migration compares UniRx with the R3 behavior. |
| T09 | U02 | learn | Understand serialized references in data assets. |
| T10 | P05 | learn | A hierarchical state adds nesting to the guard state model. |
| T12 | U08 | learn | Bind a visible UI field with a defined read/write direction. |
| T13 T14 | GP05 | learn | The selected binary or text format stores a versioned save model. |
| T15 | CS08 U02 | learn | Load a prefab asynchronously, then release its ownership. |
| T16 | CS01 | learn | Distinguish a native allocation's ownership from a copied collection handle. |
| T17 | CS10 T20 T16 | gate | Jobs need concurrency, mathematical data and native collection lifetimes. |
| T18 T19 A06 | T17 | gate | The Burst, Entities and data-oriented demos build on scheduled jobs. |
| A06 | T18 T19 | gate | The selected battle simulation uses Burst and ECS alongside jobs. |
| T20 | U04 | learn | Use the familiar vector model with a new mathematical API. |
| T21 | QA02 | learn | Map an interaction-based double onto the purchase contract. |
| T22 | PERF01 P13 | learn | Benchmark the pooling case against a defined measurement baseline. |
| T23 | - | learn | Identify the target profile and pinned dependency for an isolated restore. |
| @libraries | T23 | if | Only if the selected installation needs NuGetForUnity, cover a minimal verified restore before use. |
| GP01 GP03 GP07 GP08 | U03 U08 | gate | The board input, touch selection, onboarding and feedback demos use input or UI. |
| GP02 GP03 GP04 | GP01 | gate | Match-3, Match-3D and playable board generation build on board coordinates and adjacency. |
| GP04-E02 GP04-E03 | GP02 | learn | The level validator checks a candidate move with the same board rule as the match game. |
| GP05 | CS07 | learn | Validate save boundaries and recover from invalid input. |
| GP06 | CS07 | learn | Protect a balance or reward operation with an explicit invariant. |
| ED01 ED03 ED04 | U02 | learn | Inspect serialized properties, prefab references or configuration assets. |
| ED02 | U08 GP01 | learn | Draw and persist coordinates in the editable grid. |
| ED05 ED06 ED07 | U02 | learn | Distinguish an asset GUID, a prefab reference and a scene object. |
| ED08 | ED07 | learn | Package an existing Editor tool and restore it in a consumer project. |
| ED02 CAP01-E04 | ED01-ED04 | if | Before accepting production level authoring, verify these four capabilities; ED02 can introduce a prototype first. |
| MOB01 | U03 | learn | The first Android build deploys a basic input scene. |
| MOB02 | M00-E01 | learn | Identify the pinned project and target revision before exporting an iOS build to Xcode. |
| MOB02 | - | if | A signed iOS device result requires compatible macOS, Xcode, signing and a physical device. Record an unavailable target separately. |
| MOB03 | U03 U08 | learn | Recognize multi-touch and adapt the existing UI safe area. |
| MOB04 | GP05 U01 | learn | Persist progress across application lifecycle transitions. |
| MOB05 MOB06 | MOB01 | learn | Compare profiles on identified Android builds or inspect their size reports. |
| MOB07 MOB08 LIVE01-LIVE08 | GP05 GP06 | gate | DeliveryPlan requires progression and economy before LiveOps or monetization. |
| MOB07 MOB08 | - | if | Use a sandbox, mock or approved test endpoint and record which path was exercised. |
| @android | MOB01 MOB03 MOB04 | if | Full Android acceptance requires an actual build, touch/safe-area and lifecycle evidence on a physical device. Do not require MOB02. |
| @ios | - | if | Record target device, signed build and environment before claiming iOS acceptance. |
| @web | - | if | To claim Web acceptance, run the actual built player in the named browser. |
| PERF01 | MOB01 | learn | Profile an identified device and build with a repeatable workload. |
| PERF02-PERF08 | PERF01 | gate | Establish a baseline before reporting optimization effects. |
| PERF03 | CS09 | gate | Interpret managed allocation before measuring the hot loop. |
| MOB05-E02 MOB06-E02 CS09 P35-P37 T18-E03 A06-E04 X03-E05 X04-E05 | PERF01 | if | If reporting a performance improvement, first collect PERF01 baseline evidence using the same device, workload and build conditions. |
| P35 | CS05 | learn | Cache a derived result and identify the mutation that invalidates it. |
| P36 | GP01 | learn | Map a position to grid cells before restricting candidate neighbors. |
| P37 | CS09 | learn | Compare access layouts independently of managed allocation noise. |
| P38 P39 | U01 | learn | Distinguish a simulation step from a rendered frame. |
| P40 | GP01 | learn | Represent a board before reading and writing two generations. |
| P41 | DS03 AD10 | learn | Keep interpreter state while decoding a compact instruction or flag. |
| LIVE02 | LIVE01 | gate | Serve the versioned content selected by a remote catalog. |
| LIVE03 | LIVE02 | gate | Retry or fall back when the content endpoint is unavailable. |
| LIVE04 | LIVE03 | gate | Build recovery and rollback on the established offline path. |
| LIVE07 LIVE08 | LIVE05 LIVE06 | gate | Valid configuration and an event schema precede experiments and operations. |
| CAP01 | GP01 GP02 GP04 GP05 GP06 GP07 GP08 ED01-ED04 MOB01 MOB03 MOB04 PERF01 | gate | The mobile Match-3 integration requires accepted core gameplay, level authoring, Android and profiling. |
| CAP01 | QA01-QA08 | if | Verify each applicable QA gate. Record relevance, evidence or the reason an item does not apply. |
| CAP01 | T03 T04 T06 T07 | if | Check the selected DI, async and reactive alternatives only. Identify the libraries actually used and their evidence. |
| CAP02 | GP03 LIVE01-LIVE04 LIVE06 MOB04 | gate | Match-3D relies on remote content, offline recovery, rollback, analytics and lifecycle. |
| CAP02 | GP06 | learn | Booster spending uses the economy's idempotent transaction rules. |
| X01 | S01 SE01 P07 | learn | The lab shows a sorting trace, a search step and replayable commands. |
| X02-E01 | U04 U07 P05 | learn | Connect a line-of-sight check to the guard state. |
| X02-E02 | G04 P05 | learn | Route the investigating guard with A*. |
| X02-E03 | P04 | learn | Publish a sound event to a separate quest consumer. |
| X02-E04 X02-E05 | GP05 P05 | learn | Restore a saved patrol state in the integrated mission. |
| X03-E01 | P39 | learn | Connect the existing fixed-step simulation to the track. |
| X03-E02 | P06 | learn | Exchange driving strategies on the same car. |
| X03-E03 | P32 U05 | learn | Supply the camera target explicitly in the correct coordinate space. |
| X03-E04 | U03 | learn | Rebind input and exercise the same gameplay action. |
| X03-E05 | PERF01 | learn | Measure a checkpoint on the track with a reproducible workload. |
| X04-E01 | P13 | learn | Reuse pooled units during a wave. |
| X04-E02 | P05 | learn | Observe one unit state transition at the base. |
| X04-E03 | P06 U03 | learn | Connect a touch-selected tower to a targeting strategy. |
| X04-E04 | LIVE01 LIVE03 | learn | Read the wave configuration through the remote-content fallback path. |
| X04-E05 | PERF01 PERF03 PERF08 | learn | Capture allocations across a sustained physical-device session. |

## Checkpoints reused within an episode sequence

A lesson below consumes the indicated earlier construct. Lessons outside this table use the setup and preparation links above. Verify the actual checkpoint before starting the lesson.

| Targets | Inputs | Type | Why |
|---|---|---|---|
| CS03-E02 | CS03-E01 | learn | Apply the constraint to the same generic container. |
| CS06-E02 | CS06-E01 | learn | Materialize the deferred query from the filtering example. |
| U02-E02 | U02-E01 | learn | Inspect an override on the prefab instance already created. |
| QA01-E02 | QA01-E01 | learn | Parameterize the same independently runnable rule test. |
| DS01-E02 | DS01-E01 | learn | Compare Count and Capacity on a growing inventory. |
| S01-E02 S01-E03 | S01-E01 | learn | Reuse the adjacent pass to explain early exit or stability. |
| P07-E02 P07-E03 | P07-E01 | learn | Reverse or replay a recorded command. |
| P11-E02 | P11-E01 | learn | Inspect whether a mutable list is shared across the configured clone. |
| P13-E02 P13-E03 | P13-E01 | learn | Check reset and exhaustion on an operating pool. |
| T03-E03 | T03-E02 | learn | Unload the actual scene scope introduced in the lifetime example. |
| T07-E02 T07-E03 | T07-E01 | learn | Cancel or observe failure on the same asynchronous mission load. |
| A10-E02 | A10-E01 | learn | Observe the failing purchase test before adding the minimal passing code. |
| A10-E03 | A10-E02 | learn | Establish a green rule before refactoring prices. |
| GP02-E02 GP02-E03 | GP02-E01 | learn | Reuse the match rule to undo an invalid swap or clear matched cells. |
| GP02-E04 | GP02-E03 | learn | The refill step supplies the board for the next cascade. |
| GP03-E02 | GP03-E01 | learn | Consume the selected objects already occupying the tray. |
| GP03-E03 | GP03-E02 | learn | Resolve last-slot terminal conditions after matching. |
| GP04-E02 | GP04-E01 | learn | Reuse a reproducible candidate board for validation. |
| GP04-E03 | GP04-E02 | learn | Limit generation attempts using the validator's result. |
| GP05-E02 GP05-E03 | GP05-E01 | learn | The older or corrupted save is checked against the versioned format. |
| MOB07-E03 MOB07-E04 | MOB07-E01 | learn | Reuse the pending purchase record when checking grants or recovering an interrupted transaction. |
| LIVE04-E02 | LIVE04-E01 | learn | The version check identifies the affected catalog before rollback. |
| T17-E02 T17-E03 | T17-E01 | learn | The independently scheduled position job supplies the handle and result to consume. |
| DS07-E03 | DS07-E02 | learn | Removing the in-order successor reduces to an already handled deletion case. |
| DS08-E03 | DS08-E02 | learn | A double rotation combines two single rotations. |
| SE06-E02 | SE06-E01 | learn | The matcher uses the prefix table built for the pattern. |
| AD03-E02 | AD03-E01 | learn | Fill the table using the take-or-leave recurrence. |
| AD03-E03 | AD03-E02 | learn | Compare the completed solver against exhaustive subsets. |
| G01-E02 | G01-E01 | learn | Reconstruct the path after the traversal records parents. |
| G04-E02 G04-E03 | G04-E01 | learn | Use the heuristic and costs from the A* example to inspect reopening or compare the reference path. |
| GA09-E02 | GA09-E01 | learn | Propagate a tile assignment using the declared adjacency rules. |
| GA09-E03 | GA09-E02 | learn | Observe the propagation step that empties the candidate domain. |
| P41-E02 | P41-E01 | learn | Decode the opcode and operand format introduced in the instruction encoding. |
| P41-E03 | P41-E02 | learn | Stop the working interpreter when an instruction cannot be decoded. |
| CAP01-E02 | CAP01-E01 | learn | Map a real touch onto the scene-backed board. |
| CAP01-E03 | CAP01-E02 | learn | Exercise the same input path while a cascade is active. |
| CAP01-E06 | CAP01-E03 CAP01-E04 CAP01-E05 | learn | The Android run exercises cascades, authored level loading and persisted progress. |
| CAP02-E04 CAP02-E05 | CAP02-E03 | learn | The installed remote level provides the starting catalog for offline and rollback checks. |
| CAP02-E06 | CAP02-E01 CAP02-E02 CAP02-E04 CAP02-E05 | learn | The release run exercises the tray, booster, offline and rollback paths together. |
