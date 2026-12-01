# Codex task M00 — baseline audit and setup (only)

M00 establishes the starting point for the course. Read [AGENTS.md](AGENTS.md) and its six governing documents. Use a branch named exactly after the authorized episode ID. Use the official Unity plugin, its CLI guidance and the project skills `use-episode-delivery`, `use-baseline-audit` and `use-unity-verification`. Follow the authorized episode’s row below. The first core implementation starts with CS01-E01 after the preparation milestone.

## M00 episode sequence (one at a time)
| Episode | Scope from the audit checklist below | Deliverable for video/review |
|---|---|---|
| M00-E01 | Step 1 + read-only environment inventory from step 2 | Identify the checkout and roadmap, run the structural check and record the installed Android/Web tools for the pinned Editor |
| M00-E02 | Remaining step 2 | Check the live Editor connection, configured Android tools and authorized device availability; record Web support and remaining platform blockers |
| M00-E03 | Step 3 | Repository and scene/assembly/package inventory; report reference checks and missing evidence |
| M00-E04 | Step 4 | Baseline compile, EditMode/PlayMode, console and representative smoke evidence |
| M00-E05 | Steps 5–7 | Consolidated setup evidence, outstanding prerequisites and the CS01-E01 brief |

Begin the sequence at M00-E01. When resuming, read the existing episode handoff and the owner’s decision before selecting another row. Each episode has an English technical brief and its own handoff. Record missing evidence and stop for review. E04 owns the baseline compile and test runs. M00 requires evidence for the whole milestone and owner approval.

1. Identify the Git remote, exact episode branch and working-tree state. Record how the teaching checkpoint relates to `main` and confirm that the six governing documents are present at that revision. Run `python3 Tools/Codex/check_roadmap.py` and record its output. Inspect the prerequisite order separately for conflicts outside the structural check.
2. In E01 inventory the host, Git, Python, official Codex plugin, CLI and installed Editor matching ProjectVersion.txt. Use the [platform preparation table](Documentation/Codex/TOOLCHAIN.md#platform-preparation-during-m00) to record module presence, exact tool versions where available, and missing or unchecked items. In E02 verify licensing and the active Editor for this exact checkout, compare its configured Android paths with the inventory and record physical device availability. Record which CLI or MCP observation was actually made. Record missing support and the specific remedy before the first affected target check.
3. Inventory tracked assets, project settings, packages and documentation. List the scenes, scripts, assemblies, test fixtures and CI configuration present at the selected checkout. Check asset references and meta/GUID pairs. Inspect scene references in Unity when a scene is present. Record counts and distinguish static checks from Editor observations.
4. Capture clean compile/import and current EditMode/PlayMode results using Editor batchmode or installed verified equivalent. Do not open a second Editor on locked project. Logs/XML in ignored artifacts directory; commit summary only. If tools unavailable, explicitly mark blocked and do not count tests as passed. Inspect the starting scene and Console for the applicable smoke check. Record the actual observation and list any pending manual, device or browser checks.
5. Use the M00 evidence to identify what a learner needs to start CS01-E01. Record the checkout, required tools, observed test-runner result and any blocker.
6. Draft the CS01-E01 brief using its planned objective: change the quantity in a copied inventory struct and inspect both values. List only the files, prerequisites, setup and checks needed for this experiment. Leave implementation to the authorized CS01-E01 task.
7. Save `Documentation/Evidence/M00/BaselineAudit.md` (redacted, actual evidence) and handoff report. If docs/working tree constraints prevent writing there, report findings in response. Report structural check, compile/tests separately, exact command/results, issues by severity, owner actions. Stop and wait for owner approval; do not move to the next module or commit/push by default.

For the learning and branch workflow see the [episode guide](Documentation/Episodes/README.md). E02 uses the installed CLI for a read-only project and scene check. A supported MCP client may show the same observation when appropriate. E04 introduces how to read an NUnit assertion in the Test Runner before CS01 uses it. Keep the original episode boundaries and record only actual observations.
