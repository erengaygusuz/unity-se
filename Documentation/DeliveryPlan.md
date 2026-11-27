# Delivery and Learning Plan
Revision 3 — approved direction pending owner merge. The MasterRoadmap catalog is the single source for module IDs, planned targets, specific criteria and the eight-level learning sequence. This file defines execution.

## Baseline audit and migration
- Current main: Unity 6000.3.21f1, Built-In Render Pipeline, Input System 1.20.0, UniTask 2.5.11 via pinned Git dependency, existing Runtime/Editor/EditMode/PlayMode assemblies. Verify lockfile and project settings before modifying any package. Do not upgrade Unity or switch render pipeline by default.
- The repository is erengaygusuz/unity-se. Verify the remote and branch when collecting the baseline. Namespace or assembly migration requires its own tested ADR and reference/GUID audit.
- Historical status: P01–P13 marked complete in original PatternIndex on main. New standard requires REAUDIT for all 13; retain, refactor or rebuild each based on correctness, educational clarity, demo diversity, platform suitability and evidence. Existing status is historical, not a new pass. P14–P41 earlier review ZIPs are unaccepted drafts, not a requirement to download; regenerate directly in the repository if simpler. Do not claim source is integrated just because a draft existed.
- Baseline inventory: enumerate tracked scenes/scripts/asmdefs/meta/docs; check missing scripts, duplicate GUIDs, package resolution, compilation, current tests and console, identify unused assets and broken paths. Record exact commit and Unity version. Preserve a baseline tag/branch only with owner approval. No destructive cleanup until dependencies and references checked.

## Status workflow and review
PLANNED -> IN_PROGRESS -> REVIEW -> VERIFIED -> ACCEPTED; BLOCKED and REAUDIT can be entered with reason and next action. A historical checkmark is not ACCEPTED under revision 3. A draft archive is REVIEW only if source is actually available; otherwise record as external reference. Maintain one status per module in ModuleStatus.md; do not manually duplicate status in every document. PatternIndex may keep the historical checklist with explicit notice until individual reaudits update it. New module completion requires actual artifacts and evidence. Git branch from current main; one coherent module or foundational change per PR; owner reviews/merges. No next implementation that depends on an unaccepted prerequisite. No blanket commit of all 28 drafts. Parallel work only for truly independent modules after owner agreement.

## Delivery milestones
| Milestone | Scope | Exit gate |
|---|---|---|
| M00 | Repository identity, docs, baseline inventory, conventions, initial CI plan | Owner approves docs; baseline compile/test evidence or explicit blocker; no lost files |
| M01 | Level 1 essentials and generic minimal harness; early audits of P01–P13 where prerequisites met | Core C#/Unity foundations, test runner, Git workflow |
| M02 | Level 2 data structures and basic algorithms | Deterministic tests, visualizer controls and complexity explanations |
| M03 | Level 3 SOLID, OOP and fundamentals/object creation patterns | P01–P13 reaudited; keep/refactor/rebuild decision and actual acceptance evidence |
| M04 | Level 4 structural/behavioral and modern libraries | P14–P34 implemented or rebuilt, tests and relevant builds; isolated packages |
| M05 | Level 5 gameplay, mobile foundations, architecture and tooling | Independently runnable gameplay features; level editor, Android build, CI baseline |
| M06 | Level 6 production and optimization plus CAP01/CAP02 | Actual playable mobile slices, profiling, remote content rollback and evidence |
| M07 | Level 7 advanced CS and P41 | Correctness, invariants, algorithm benchmark and demonstrations |
| M08 | Level 8 DOTS/advanced and legacy profiles | Package compatibility matrix, isolated restore and test evidence |
| M09 | Optional X01–X04 cross-platform showcases; final public/portfolio audit | Web + desktop + mobile release evidence, license audit, reproducibility |

Learning order is easy-to-hard, not phase number order. The 214 IDs stay stable. Small just-in-time prerequisite lessons may be revisited without renumbering. Existing code is not a reason to skip fundamentals. Early profile/build lessons precede claims of mobile performance. Do not wait for advanced red-black trees, DOTS or every legacy library to apply for jobs.

## Prerequisite graph (mandatory edges, not exhaustive)
- CS01–CS07 + ENG01 before DS/S/SE; DS01 before sorting; DS03/DS04 and DS12 before graph traversal; AD01 before recursive trees/AD02; DS06 before S06/G03/G09; DS11 before G08; AD09 before DS13/DS14; AD04 before AD03; SE01 before string matching algorithms.
- CS02/ENG05 before P32 and T03/T04; CS04 before P03/P04/T05/T06/T08; CS08 before T07 and async compositions; CS09 before PERF03; CS10 before jobs. T03/T04 before relevant integrated A modules; T06 before T11/R3 architecture; T12 before A02; T09 before A05; T15 before A07 and LIVE01; T21 and QA02 before A10; T20/T16 before T17, T17 before T18/T19 and A06. T23 is an optional package-tooling prerequisite only if a selected installation actually needs it; teach minimal restore before use.
- U01–U08 before runtime architecture; U03/U08 before GP input/UI; GP01 before GP02/GP03/GP04; GP05/GP06 before LiveOps and monetization; ED01–ED04 before production level editor; MOB01/MOB03/MOB04 before Android acceptance; MOB02 is independently blocked if Mac/iOS device unavailable; QA06 before QA07; PERF01 before optimization claims; T15 -> LIVE01 -> LIVE02 -> LIVE03 -> LIVE04; LIVE05/06 before LIVE07/08.
- CAP01 requires accepted GP01/02/04/05/06/07/08, ED level authoring, selected DI/async/reactive libraries, QA01–QA08 where applicable, Android build and profiling. CAP02 requires GP03, remote content, analytics, lifecycle and rollback. An unavailable iOS device or optional legacy/DOTS module is not a hard prerequisite for Android capstones.

## Portfolio focus (Loop Games target, not a guarantee of hiring)
Prioritize C#, OOP/SOLID, clean feature architecture, DI, async/reactive lifecycle, mobile puzzle mechanics, custom level tools, input/UI, pooling/profiling, Android build, Addressables/CDN, LiveOps, QA and delivery. Record a concise architecture explanation and a code-review exercise for each capstone. Include playable builds, short demo recordings, test report and measured device performance, not a list of packages alone. Interview practice: explain trade-offs, implement a small feature without a generator, debug a failing test, and solve a basic algorithm. Employer requirements change; verify official openings independently before applying.

## Per-module work order
1. Read catalog entry, prerequisites and PROJECT_RULES. Write brief scope, scenario, platform and invariants.
2. Baseline existing code (if any); record retain/refactor/rebuild decision and reason.
3. Design pure C# contracts, responsibilities, dependency direction and tests before UI.
4. Implement one minimal correct example, including naive baseline if useful; test edge cases.
5. Create a differentiated Unity scene, input, HUD and reset. Build using appropriate profile.
6. Run compile + EditMode + PlayMode (if runtime behavior) + relevant platform smoke. Benchmark separately where required. Record logs, environment and actual results.
7. Review code/style, lifecycle, validation, missing references, package licenses, GUIDs, docs and diff; update ModuleStatus and relevant historical index only after acceptance. Owner commits/merges according to repository policy.
8. If blocked, keep status non-accepted, state precise missing evidence; never fabricate pass.

## Module deliverable template
ID/title; level and prerequisites; problem and naive approach; implementation choice/alternatives; gameplay genre, dimension, target and controls; class/scene hierarchy; API and invariants; error and edge cases; test matrix with actual outcomes; benchmark procedure and results when applicable; platform compatibility and limitations; dependencies/version/license; source references; how to run from clean clone; learn/avoid guidance; screenshots or capture if useful; reviewer/commit and acceptance date. Use English source/docs/UI labels, consistent naming and no unrelated feature creep.

Recording order preserves the existing 516 positions. Optional C# foundations use separate CF codes. For individual prerequisite checks, recording checkpoints and publication evidence, follow the [episode guide](Episodes/README.md) and [prerequisite register](Episodes/Prerequisites.md).
