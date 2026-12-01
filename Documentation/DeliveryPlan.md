# Delivery and Learning Plan
Use the [eight-level learning sequence](MasterRoadmap.md#learning-path) to pick the next module and the [subject catalog](MasterRoadmap.md#catalog) to identify its target and acceptance criterion. This plan defines when work may advance.

## Course preparation

Start with the [five M00 episodes](../FIRST-TASK.md). E01 identifies the checkout, checks the catalog and inventories the pinned tools. E02 verifies the live Editor connection. E03 inspects project contents. E04 collects compile, test and smoke results. E05 consolidates the baseline and proposes the first core lesson. Each episode has its own handoff and owner decision.

Record the episode branch, working-tree state, Editor and package versions from the checkout being inspected. Record open prerequisites in the handoff. Use the catalog’s CS01 entry and the observed M00 results to prepare the first inventory-copy experiment.

## Status workflow and review

| Decision | Where to record it | Evidence needed |
|---|---|---|
| Episode ready for owner review | Episode brief and technical handoff | One observable outcome, actual checks, independent review and outstanding work |
| Owner authorizes the next episode | Episode handoff or owner instruction | Explicit decision for the next task |
| Core module advances | [Module Status](ModuleStatus.md) | Artifact and reason for the transition, applicable tests, target evidence and owner approval for acceptance |

Module states progress from PLANNED through IN_PROGRESS, REVIEW and VERIFIED to ACCEPTED. Record the reason and next action for a BLOCKED module. Create an exact episode-ID branch from current main. Continue it only while the same episode is in progress; retain it unchanged after approved merge. Keep one reviewable episode change at a time. The owner controls commits and merges. An unaccepted engineering dependency requires a documented owner waiver before dependent implementation.

## Delivery milestones
| Milestone | Scope | Exit gate |
|---|---|---|
| M00 | Repository identity, docs, baseline inventory, conventions, initial CI plan | Owner approves docs; baseline compile/test evidence or explicit blocker; no lost files |
| M01 | Level 1 essentials and the smallest shared support needed by the authorized lesson | Core C#/Unity foundations, test runner, Git workflow |
| M02 | Level 2 data structures and basic algorithms | Deterministic tests, visualizer controls and complexity explanations |
| M03 | Level 3 SOLID, OOP and fundamentals/object creation patterns | Implement P01–P13 and verify each pattern against its catalog criterion and target |
| M04 | Level 4 structural/behavioral and modern libraries | P14–P34 implementations, test results, applicable builds and isolated package profiles |
| M05 | Level 5 gameplay, mobile foundations, architecture and tooling | Independently runnable gameplay features; level editor, Android build, CI baseline |
| M06 | Level 6 production and optimization plus CAP01/CAP02 | Actual playable mobile slices, profiling, remote content rollback and evidence |
| M07 | Level 7 advanced CS and P41 | Correctness, invariants, algorithm benchmark and demonstrations |
| M08 | Level 8 DOTS/advanced and legacy profiles | Package compatibility matrix, isolated restore and test evidence |
| M09 | Optional X01–X04 cross-platform showcases; final integration audit | Web + desktop + mobile release evidence, license audit, reproducibility |

Learning order is easy-to-hard, not phase number order. The 214 IDs stay stable. Small just-in-time prerequisite lessons may be revisited without renumbering. Early profile/build lessons precede claims of mobile performance. 

## Prerequisite graph (mandatory edges, not exhaustive)
- CS01–CS07 + ENG01 before DS/S/SE; DS01 before sorting; DS03/DS04 and DS12 before graph traversal; AD01 before recursive trees/AD02; DS06 before S06/G03/G09; DS11 before G08; AD09 before DS13/DS14; AD04 before AD03; SE01 before string matching algorithms.
- CS02/ENG05 before P32 and T03/T04; CS04 before P03/P04/T05/T06/T08; CS08 before T07 and async compositions; CS09 before PERF03; CS10 before jobs. T03/T04 before relevant integrated A modules; T06 before T11/R3 architecture; T12 before A02; T09 before A05; T15 before A07 and LIVE01; T21 and QA02 before A10; T20/T16 before T17, T17 before T18/T19 and A06. T23 is an optional package-tooling prerequisite only if a selected installation actually needs it; teach minimal restore before use.
- U01–U08 before runtime architecture; U03/U08 before GP input/UI; GP01 before GP02/GP03/GP04; GP05/GP06 before LiveOps and monetization; ED01–ED04 before production level editor; MOB01/MOB03/MOB04 before Android acceptance; MOB02 is independently blocked if Mac/iOS device unavailable; QA06 before QA07; PERF01 before optimization claims; T15 -> LIVE01 -> LIVE02 -> LIVE03 -> LIVE04; LIVE05/06 before LIVE07/08.
- CAP01 requires accepted GP01/02/04/05/06/07/08, ED level authoring, selected DI/async/reactive libraries, QA01–QA08 where applicable, Android build and profiling. CAP02 requires GP03, remote content, analytics, lifecycle and rollback. An unavailable iOS device or optional legacy/DOTS module is not a hard prerequisite for Android capstones.

## Applied integration priorities

Prioritize C#, OOP/SOLID, feature architecture, DI, async/reactive lifecycle, mobile puzzle mechanics, level tools, input/UI, pooling/profiling, Android builds, Addressables, LiveOps, QA and delivery. Capstones require playable builds, reproducible test reports and measured device performance where applicable.

## Per-module work order
1. Read catalog entry, prerequisites and PROJECT_RULES. Match the existing episode plan to the authorized goal. Write the scope, scenario, platform and invariants in the brief.
2. Identify the episode's starting files, any prerequisite checkpoint and the observable result the learner should produce.
3. Design pure C# contracts, responsibilities, dependency direction and tests before UI.
4. Implement one minimal correct example, including naive baseline if useful; test edge cases.
5. For a gameplay demo, build the catalog scenario with input, controls, a visible result and reset. A pure C# episode can demonstrate a test or trace. An Editor-only module demonstrates the tool operating on a sample asset. Build a player when required by the module target.
6. For implementation, verify compilation and run the required EditMode tests. Run PlayMode tests for runtime behavior and perform the applicable target smoke checks. Benchmark separately where required. Record the episode branch, working-tree state, logs, environment and actual results.
7. Review code/style, lifecycle, validation, missing references, package licenses, GUIDs, docs and diff; record the supported state and evidence in ModuleStatus. Owner commits/merges according to repository policy.
8. If blocked, keep status non-accepted, state precise missing evidence; never fabricate pass.

## Module deliverable template
ID/title; level and prerequisites; problem and naive approach; implementation choice/alternatives; gameplay genre, dimension, target and controls; class/scene hierarchy; API and invariants; error and edge cases; test matrix with actual outcomes; benchmark procedure and results when applicable; platform compatibility and limitations; dependencies/version/license; source references; how to run from clean clone; learn/avoid guidance; screenshots or capture if useful; reviewer, episode branch and acceptance date. Use English source/docs/UI labels, consistent naming and no unrelated feature creep.

For individual technical prerequisites and episode checkpoints, follow the [episode guide](Episodes/README.md) and [prerequisite register](Episodes/Prerequisites.md). The optional C# foundations track uses separate CF IDs.
