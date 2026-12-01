# Episode delivery workflow

## Scope

The course has 11 sections and 536 planned lessons in one fixed sequence. Each lesson is one unit of learning, implementation and review; technical topic acceptance may require several lessons. Complete M00, CF, sections 03–10 and X01–X04 in that order.

One authorized episode has one primary learning objective, a coherent change or observation and a reproducible outcome. Preserve stable IDs. Propose a separate approved episode when a second objective is needed; do not bulk-generate examples or advance without authorization.

## Branch and review policy

Create a branch from current main named exactly after the episode ID (M00-E01, CS01-E01, CF-E01, etc.). No numerical prefix or Git tag is required. Continue an existing episode branch only while that episode is in progress. Do not use a shared module branch for multiple episodes. Protect unrelated uncommitted work.

Complete the implementation, tests, documentation and independent review on the episode branch. The owner approves and merges the change into main. Use the exact lesson branch link only after it exists and is accessible. Keep the completed branch unchanged and available. Corrections use a separate approved branch. No force pushes, branch deletion or rewriting completed checkpoints. The owner controls commits, pushes and merges unless explicitly delegated.

## Required work

1. Read the catalog and [technical prerequisites](../Episodes/Prerequisites.md); identify starting files, target and objective.
2. Prepare the [episode brief](Templates/EPISODE.md) and [task](Templates/TASK.md). Keep the scope small and define observable success before edits.
3. Implement the smallest useful example. Add tests alongside new behavior. Separate domain logic from Unity presentation where appropriate; evolve a coherent module demo across its episodes.
4. Run applicable checks and record actual outcomes. A read-only setup lesson records tool or document observations. A pure C# lesson may end at a test or trace, and an Editor lesson at a tool result.
5. Obtain independent review; resolve confirmed findings and rerun affected checks. Document blockers rather than claiming a pass.
6. Deliver the [handoff](Templates/HANDOFF.md), including branch, files, reproduction steps, actual evidence, remaining module gates and owner decision. Stop before the next episode.

Store briefs as `Documentation/Episodes/<ModuleID>/<EpisodeID>-brief.md` and evidence under `Documentation/Evidence/<ModuleID>/<EpisodeID>/`. Use M00 and CF for the first two sections. All repository documentation is English. Keep raw builds, caches and sensitive data outside Git.

## Example learning objectives

| Episode | Observable outcome |
|---|---|
| CS01-E01 | Copy an inventory struct and compare independent quantities. |
| CS01-E02 | Update one class instance through a second reference. |
| CS01-E03 | Mutate a list shared by copied structs. |
| S01-E01 | Trace a neighboring comparison and swap. |
| S01-E02 | Stop after a pass with no swaps. |
| S01-E03 | Check the identity order of equal-score entries. |
| T03-E01 | Resolve a mission service through an interface. |
| T03-E02 | Observe a service instance within a mission scope. |
| T03-E03 | Unload the scene and verify scope cleanup. |

These are objectives, not evidence of completed implementations. Technical acceptance requires the applicable tests, target evidence, independent review and owner approval as defined in the [project rules](../../PROJECT_RULES.md). Record the actual state only in [Module Status](../ModuleStatus.md).

## Pattern lesson scope

Each planned lesson below teaches one observable behavior. Use the first column to identify the episode and the second to prepare its demonstration. Discuss a follow-up with the owner if a separate learning objective is necessary.

| Episode | Keep the first lesson focused on | If a second objective is authorized |
| --- | --- | --- |
| P06-E01 Strategy | Switch the same tower between nearest-target and lowest-health algorithms on the same candidate list. Read the two selected IDs, then show that the caller is identical. This directly addresses the roadmap criterion. | Reserve P06-E02 for a separate exercise in extending the set of strategies. Add a third strategy through the established interface and verify, with the same caller, a case where it selects a different target. Plan this if teaching how to add a strategy would displace demonstrating and testing the switch between the first two strategies. |
| P08-E01 Simple Factory | Send two known IDs and one unknown ID to one creation point. The rejection path must leave no partially spawned enemy. Include the rejection in E01 because it is the roadmap criterion. | Keep one lesson. A second tour of the same switch or the same error would repeat the same objective. |
| P15-E01 Type Object | Add a new RPG enemy archetype as a data record. Spawn one enemy from it and inspect the configured values without writing a subclass. | Keep one lesson. ED04-E02 is planned to demonstrate damage to one enemy without mutating the shared type asset. Point viewers to it as a later extension. |
| P19-E01 Protection Proxy | Show the count of real vault calls for a denied and a permitted request. Zero and one calls demonstrate the boundary in one test scenario. | Keep one lesson. Splitting allowed and denied cases would remove half of the evidence for the same access rule. |
| P35-E01 Dirty Flag | Show two clean reads, one write, then two reads. The first read after the write recomputes and the second reuses the result. Compare output and counter. | Reserve P35-E02 if the demo introduces several independent network edits before one read. Compare the final value with full recomputation and require exactly one extra computation. This is a separate exercise about coalescing invalidations. |

Only add either proposed E02 to the learning plan after owner approval. Neither is a prerequisite for the five planned E01 lessons. The proposed test outcomes above are expectations.
