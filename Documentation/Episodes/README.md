# Episode guide

A lesson (also called an episode in the development workflow) is a focused learning step. The stable lesson ID is also its Git branch name. Follow the same [11-section roadmap](../MasterRoadmap.md) in order. Use the [catalog](../MasterRoadmap.md#catalog), [delivery plan](../DeliveryPlan.md) and [module ledger](../ModuleStatus.md) to locate objectives, prerequisites and actual progress.

## M00-E01

The first preparation episode identifies the course checkout, finds CS01 in the roadmap and status ledger, and compares the required Unity version with installed tools.

- [Episode brief](M00/M00-E01-brief.md)
- [Baseline inventory](../Evidence/M00/M00-E01/Inventory.md)
- [Review handoff](../Evidence/M00/M00-E01/Handoff.md)

Live Editor checks belong to M00-E02, project inventory to M00-E03 and compilation and test runs to M00-E04. See the [five preparation episodes](../../FIRST-TASK.md).

## Episode branches

- Use the exact stable episode ID, such as M00-E01, CS01-E02 or CF-E01, without a number prefix.
- Start each new episode from the current main branch. Verify prerequisites before implementation.
- Make focused changes, run applicable checks and obtain independent review.
- After owner approval, merge into main. Retain the episode branch and do not move, delete or rewrite it after completion.
- Refer to the completed branch for lesson source and evidence. Use branch links such as `https://github.com/erengaygusuz/unity-se/tree/M00-E01` only after the branch exists and access is verified.
- If a correction is needed after completion, use a separate approved correction branch and document the relationship; do not silently alter the completed episode branch.

The owner controls commits, pushes, merges and repository visibility unless explicitly delegated. A completed lesson is not automatically an accepted technical topic.

## Episode deliverables

Use the [brief template](../Codex/Templates/EPISODE.md) and [handoff template](../Codex/Templates/HANDOFF.md). Store the brief under `Documentation/Episodes/<ModuleID>/<EpisodeID>-brief.md` (M00 or CF for the first two sections). Record actual checks under `Documentation/Evidence/<ModuleID>/<EpisodeID>/` or link durable CI evidence. State the branch, starting files, Unity and package versions, actual commands, outcomes, limitations and remaining work. Do not invent missing evidence.

Check the [technical prerequisite register](Prerequisites.md) before dependent work. Complete C# Programming Fundamentals (CF-E01–CF-E20) before CS01-E01; finish X01–X04 after section 10. The [pattern scope guide](PatternLessonScope.md) describes focused learning goals and possible follow-up exercises.
