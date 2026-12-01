# Delivery and Learning Plan
Use the [ordered course roadmap](MasterRoadmap.md#learning-path) to identify the next lesson and its applicable target and acceptance criteria. This plan defines when work may advance.

## Course preparation

Start with the [five M00 episodes](../FIRST-TASK.md). E01 identifies the checkout, checks the catalog and inventories the pinned tools. E02 verifies the live Editor connection. E03 inspects project contents. E04 collects compile, test and smoke results. E05 consolidates the baseline and prepares CF-E01. Complete CF-E01–CF-E20 before CS01-E01. Each episode has its own handoff and owner decision.

Record the episode branch, working-tree state, Editor and package versions from the checkout being inspected. Record open prerequisites in the handoff. Use the observed M00 results to prepare CF-E01. The CS01 inventory-copy experiment follows CF-E20.

## Status workflow and review

| Decision | Where to record it | Evidence needed |
|---|---|---|
| Episode ready for owner review | Episode brief and technical handoff | One observable outcome, actual checks, independent review and outstanding work |
| Owner authorizes the next episode | Episode handoff or owner instruction | Explicit decision for the next task |
| Core module advances | [Module Status](ModuleStatus.md) | Artifact and reason for the transition, applicable tests, target evidence and owner approval for acceptance |

Module states progress from PLANNED through IN_PROGRESS, REVIEW and VERIFIED to ACCEPTED. Record the reason and next action for a BLOCKED module. Create an exact episode-ID branch from current main. Continue it only while the same episode is in progress; retain it unchanged after approved merge. Keep one reviewable episode change at a time. The owner controls commits and merges. An unaccepted engineering dependency requires a documented owner waiver before dependent implementation.

## Delivery order

Follow sections 01–11 in [MasterRoadmap.md](MasterRoadmap.md#learning-path). Finish the five M00 lessons, then all twenty CF lessons, then the topics of sections 03–10 in their listed order. Finish X01, X02, X03 and X04 in section 11. All 536 lessons belong to the same course.

Each lesson requires a reproducible outcome, relevant checks and owner review before the next lesson. Topic-level acceptance may span multiple lessons; do not confuse the two. Record blocked platform checks explicitly and never claim unsupported results. Early platform checks may be performed when required to obtain evidence without changing the learning order.

## Prerequisite graph (mandatory edges, not exhaustive)
- CS01–CS07 + ENG01 before DS/S/SE; DS01 before sorting; DS03/DS04 and DS12 before graph traversal; AD01 before recursive trees/AD02; DS06 before S06/G03/G09; DS11 before G08; AD09 before DS13/DS14; AD04 before AD03; SE01 before string matching algorithms.
- CS02/ENG05 before P32 and T03/T04; CS04 before P03/P04/T05/T06/T08; CS08 before T07 and async compositions; CS09 before PERF03; CS10 before jobs. T03/T04 before relevant integrated A modules; T06 before T11/R3 architecture; T12 before A02; T09 before A05; T15 before A07 and LIVE01; T21 and QA02 before A10; T20/T16 before T17, T17 before T18/T19 and A06. T23 is a required lesson in section 10. If an earlier package needs its tooling, prepare the necessary restore in that earlier lesson without changing the sequence.
- U01–U08 before runtime architecture; U03/U08 before GP input/UI; GP01 before GP02/GP03/GP04; GP05/GP06 before LiveOps and monetization; ED01–ED04 before production level editor; MOB01/MOB03/MOB04 before Android acceptance; MOB02 is independently blocked if Mac/iOS device unavailable; QA06 before QA07; PERF01 before optimization claims; T15 -> LIVE01 -> LIVE02 -> LIVE03 -> LIVE04; LIVE05/06 before LIVE07/08.
- CAP01 requires accepted GP01/02/04/05/06/07/08, ED level authoring, selected DI/async/reactive libraries, QA01–QA08 where applicable, Android build and profiling. CAP02 requires GP03, remote content, analytics, lifecycle and rollback. An unavailable iOS device or unrelated legacy/DOTS topic is not a hard prerequisite for Android capstones.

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
ID/title; section and prerequisites; problem and naive approach; implementation choice/alternatives; gameplay genre, dimension, target and controls; class/scene hierarchy; API and invariants; error and edge cases; test matrix with actual outcomes; benchmark procedure and results when applicable; platform compatibility and limitations; dependencies/version/license; source references; how to run from clean clone; learn/avoid guidance; screenshots or capture if useful; reviewer, episode branch and acceptance date. Use English source/docs/UI labels, consistent naming and no unrelated feature creep.

For individual technical prerequisites and episode checkpoints, follow the [episode guide](Episodes/README.md) and [prerequisite register](Episodes/Prerequisites.md). C# Programming Fundamentals uses CF lesson IDs and is required before CS01.

## Preparation tasks

M00 establishes the starting point for the course. Read [AGENTS.md](../AGENTS.md) and its six governing documents. Use a branch named exactly after the authorized episode ID. Use the official Unity plugin, its CLI guidance and the project skills `use-episode-delivery`, `use-baseline-audit` and `use-unity-verification`. Follow the authorized episode’s row below. After M00-E05, complete CF-E01 through CF-E20 in order, then begin CS01-E01.

### M00 episode sequence (one at a time)
| Episode | Scope from the audit checklist below | Technical deliverable |
|---|---|---|
| M00-E01 | Step 1 + read-only environment inventory from step 2 | Identify the checkout and roadmap, run the structural check and record the installed Android/Web tools for the pinned Editor |
| M00-E02 | Remaining step 2 | Check the live Editor connection, configured Android tools and authorized device availability; record Web support and remaining platform blockers |
| M00-E03 | Step 3 | Repository and scene/assembly/package inventory; report reference checks and missing evidence |
| M00-E04 | Step 4 | Baseline compile, EditMode/PlayMode, console and representative smoke evidence |
| M00-E05 | Steps 5–7 | Consolidated setup evidence, outstanding prerequisites and the CF-E01 brief |

Begin the sequence at M00-E01. When resuming, read the existing episode handoff and the owner’s decision before selecting another row. Each episode has an English technical brief and its own handoff. Record missing evidence and stop for review. E04 owns the baseline compile and test runs. M00 requires evidence for the whole milestone and owner approval.

1. Identify the Git remote, exact episode branch and working-tree state. Record how the teaching checkpoint relates to `main` and confirm that the six governing documents are present at that revision. Run `python3 Tools/Codex/check_roadmap.py` and record its output. Inspect the prerequisite order separately for conflicts outside the structural check.
2. In E01 inventory the host, Git, Python, official Codex plugin, CLI and installed Editor matching ProjectVersion.txt. Use the [platform preparation table](Codex/TOOLCHAIN.md#platform-preparation-during-m00) to record module presence, exact tool versions where available, and missing or unchecked items. In E02 verify licensing and the active Editor for this exact checkout, compare its configured Android paths with the inventory and record physical device availability. Record which CLI or MCP observation was actually made. Record missing support and the specific remedy before the first affected target check.
3. Inventory tracked assets, project settings, packages and documentation. List the scenes, scripts, assemblies, test fixtures and CI configuration present at the selected checkout. Check asset references and meta/GUID pairs. Inspect scene references in Unity when a scene is present. Record counts and distinguish static checks from Editor observations.
4. Capture clean compile/import and current EditMode/PlayMode results using Editor batchmode or installed verified equivalent. Do not open a second Editor on locked project. Logs/XML in ignored artifacts directory; commit summary only. If tools unavailable, explicitly mark blocked and do not count tests as passed. Inspect the starting scene and Console for the applicable smoke check. Record the actual observation and list any pending manual, device or browser checks.
5. Use the M00 evidence to identify what a learner needs to start CF-E01. Record the checkout, required tools, observed test-runner result and any blocker.
6. Draft the CS01-E01 brief using its planned objective: change the quantity in a copied inventory struct and inspect both values. List only the files, prerequisites, setup and checks needed for this experiment. Leave implementation to the authorized CS01-E01 task.
7. Save `Documentation/Evidence/M00/BaselineAudit.md` (redacted, actual evidence) and handoff report. If docs/working tree constraints prevent writing there, report findings in response. Report structural check, compile/tests separately, exact command/results, issues by severity, owner actions. Stop and wait for owner approval; do not move to the next module or commit/push by default.

For the learning and branch workflow see the [episode guide](Codex/EPISODE-WORKFLOW.md). E02 uses the installed CLI for a read-only project and scene check. A supported MCP client may show the same observation when appropriate. E04 introduces how to read an NUnit assertion in the Test Runner before CS01 uses it. Keep the original episode boundaries and record only actual observations.
