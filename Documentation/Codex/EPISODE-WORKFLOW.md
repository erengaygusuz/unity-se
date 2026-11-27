# Episode delivery and recording

## Purpose and scope
The repository is an educational codebase and the owner records Turkish videos about each small piece of work. A curriculum module remains the unit of final acceptance; an episode is the smaller unit of implementation, review, and narration. The 214 stable module IDs, prerequisites and acceptance gates do not change. Optional integration showcases remain optional. Do not automatically generate all episodes or start another task without owner approval.

## Work size
- One episode = one primary learning objective, one coherent change, one inspectable outcome. Target a 10–20 minute explanation (a planning preference, not a recording guarantee); split a large or concept-heavy episode before implementation. A simple module may need only one or two episodes; complex modules may need more than four. Never pad the series to meet an arbitrary count.
- Use stable IDs: CS01-E01, CS01-E02, P13-E01, etc.; setup episodes use M00-E01, M00-E02, etc. Episode IDs are not new curriculum module IDs. Module order comes from the approved MasterRoadmap; video release numbers are independent and assigned by the owner.
- Before edits, locate the authorized episode by ID in the recording plan and check its brief and handoff if they exist. Use the planned objective to identify the prerequisites, starting files, demonstration and checks. If the objective is missing or the demonstration needs a second lesson, propose a focused addition for owner approval. Keep existing IDs and release positions stable.
- Prefer a vertical teaching slice: concept, minimal code and tests together, followed by the smallest useful demonstration if needed. Do not defer unit tests for newly implemented behavior to a distant episode. Avoid leaving compilation errors or intentionally failing tests in the delivered checkpoint. A deliberately bad example must be isolated, labeled and safe. Red/green examples may be shown in notes or a temporary local step; final episode checkpoint passes applicable checks.
- Pure C# or Editor-only lessons can end in tests, an inspector or an observable trace rather than an artificial game. For gameplay, use the catalog genre, dimension and platform, and evolve one coherent demo across its episodes. Do not create a new unrelated scene for every video.
- Review the actual diff and results. Every episode ends with a clean, reproducible checkpoint where possible. A blocked verification is explicitly recorded, never claimed as a pass; it can be narrated as a blocker, not as a completed demonstration. Full module acceptance requires all applicable tests, primary target evidence, independent review and owner approval. An episode may be ready for narration while the module remains IN_PROGRESS or REVIEW.

## Git and checkpoints
One focused module branch from current main (or owner-approved continuation of its existing branch); one episode-sized reviewable changeset. The owner controls commits/push/merge unless explicitly delegated. Suggested commit: `feat(CS01-E01): demonstrate value copies`. Preserve recorded checkpoints; no force-push/rewrite of a recorded commit. A module can be reviewed via multiple episode commits; only merge when the owner approves and the applicable acceptance rules permit it. Do not create branches for every minor edit by default. If an episode cannot be verified, report and stop. Never move to the next episode or module autonomously.

## Required episode artifacts
Use the [episode brief](Templates/EPISODE.md) to prepare the authorized lesson and the [recording notes](Templates/VIDEO-NOTES.md) to describe the verified result. Store them as `<EpisodeID>-brief.md` and `<EpisodeID>-video-tr.md` in `Documentation/Episodes/<ModuleID>/` (use `M00` for preparation or `CF` for optional C# foundations). Keep evidence in `Documentation/Evidence/<ModuleID>/<EpisodeID>/` or link durable CI artifacts. In the [handoff](Templates/HANDOFF.md), link the brief, Turkish notes, actual results and reproducible checkpoint. Keep raw videos, caches, builds and large screenshots outside Git by default. Exclude secrets from all artifacts. Use Turkish for recording notes and retain standard C#/Unity terms and exact source identifiers.

## Video recording standard
Open with one problem and observable result; explain the naive approach when useful, then the design and actual files. Show a short working demonstration and the exact checks that ran. Explain trade-offs, mistakes to avoid, platform limits and what is deferred. Include a proposed title, rough chapter order, on-screen paths and actual UI actions. Add one short practice question or exercise. Do not invent timestamps, performance figures, results, release dates or claim tests ran if they did not. Do not script a developer pretending to have authored or tested something that is unverified.

## Examples from the recording plan

| Episode | Teaching goal | Expected demonstration |
|---|---|---|
| CS01-E01 | Copy a struct with an integer quantity | Change the copy and compare the two quantities. |
| CS01-E02 | Read two aliases of one class instance | Update an inventory object and inspect both references. |
| CS01-E03 | Follow a reference field inside a copied struct | Mutate a shared list and inspect both structs. |
| S01-E01 | Trace one adjacent comparison in Bubble Sort | Show the neighboring values before and after a swap. |
| S01-E02 | Detect a pass with no swaps | Stop before a redundant pass on sorted input. |
| S01-E03 | Test whether equal scores preserve their order | Compare the identities of equal-score entries after the sort. |
| T03-E01 | Bind a mission service in VContainer | Resolve the interface and observe the selected implementation. |
| T03-E02 | Give a mission scene its own LifetimeScope | Observe a service instance within the scope. |
| T03-E03 | Observe the end of the mission scope | Unload the scene and check the relevant cleanup. |

Each row is a plan. The module still needs its catalog platform, behavior and evidence gates. A verified individual episode changes module acceptance only through the ledger and owner approval.

## Publication checkpoint

Follow the [episode record standard](../Episodes/README.md). Record the full tested code SHA separately from subsequent documentation commits. Include a viewer-accessible checkout link, version and actual test evidence in the Turkish video record. Add the real video URL after publication. Optional CF lessons have independent IDs and sequence. A new core follow-up keeps its own stable episode ID and needs owner scheduling before it gains a public number.
