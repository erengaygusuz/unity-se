# Episode delivery workflow

## Scope

The 214 core modules are organized into eight prerequisite-ordered levels and 23 subject categories. A module is the unit of final acceptance; an episode is a smaller unit of learning, implementation and review. M00 preparation, optional CF foundations and X01–X04 integration projects are outside the core count.

One authorized episode has one primary learning objective, a coherent change or observation and a reproducible outcome. Preserve stable IDs. Propose a separate approved episode when a second objective is needed; do not bulk-generate examples or advance without authorization.

## Branch and review policy

Create a branch from current main named exactly after the episode ID (M00-E01, CS01-E01, CF-E01, etc.). No numerical prefix or Git tag is required. Continue an existing episode branch only while that episode is in progress. Do not use a shared module branch for multiple episodes. Protect unrelated uncommitted work.

Complete the implementation, tests, documentation and independent review on the episode branch. The owner approves and merges the change into main. Keep the completed branch unchanged and available. Corrections use a separate approved branch. No force pushes, branch deletion or rewriting completed checkpoints. The owner controls commits, pushes and merges unless explicitly delegated.

## Required work

1. Read the catalog and [technical prerequisites](../Episodes/Prerequisites.md); identify starting files, target and objective.
2. Prepare the [episode brief](Templates/EPISODE.md) and [task](Templates/TASK.md). Keep the scope small and define observable success before edits.
3. Implement the smallest useful example. Add tests alongside new behavior. Separate domain logic from Unity presentation where appropriate; evolve a coherent module demo across its episodes.
4. Run applicable checks and record actual outcomes. A read-only setup lesson records tool or document observations. A pure C# lesson may end at a test or trace, and an Editor lesson at a tool result.
5. Obtain independent review; resolve confirmed findings and rerun affected checks. Document blockers rather than claiming a pass.
6. Deliver the [handoff](Templates/HANDOFF.md), including branch, files, reproduction steps, actual evidence, remaining module gates and owner decision. Stop before the next episode.

Store briefs as `Documentation/Episodes/<ModuleID>/<EpisodeID>-brief.md` and evidence under `Documentation/Evidence/<ModuleID>/<EpisodeID>/`. Use M00 and CF for supplementary tracks. All repository documentation is English. Keep raw builds, caches and sensitive data outside Git.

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

These are objectives, not evidence of completed implementations. Core acceptance requires the applicable tests, target evidence, independent review and owner approval as defined in the [project rules](../../PROJECT_RULES.md). Record the actual state only in [Module Status](../ModuleStatus.md).
