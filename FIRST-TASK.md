# Codex task M00 — baseline audit and setup (only)

You are Codex, the implementation team for Unity Software Engineering. Execute only the owner-authorized M00 episode, never the entire milestone in one task. Read root AGENTS.md and all six governing documents. Use the official Unity plugin, its CLI guidance and the `use-baseline-audit` and `use-unity-verification` skills. Do not implement CS01 or rewrite any existing module in this task.


## M00 episode sequence (one at a time)
| Episode | Scope from the audit checklist below | Deliverable for video/review |
|---|---|---|
| M00-E01 | Step 1 + read-only environment inventory from step 2 | Identify the checkout and roadmap, run the structural check and record the installed Android/Web tools for the pinned Editor |
| M00-E02 | Remaining step 2 | Check the live Editor connection, configured Android tools and authorized device availability; record Web support and remaining platform blockers |
| M00-E03 | Step 3 | Repository and scene/assembly/package inventory; report reference checks and missing evidence |
| M00-E04 | Step 4 | Baseline compile, EditMode/PlayMode, console and representative smoke evidence |
| M00-E05 | Steps 5–7 | Historical context and minimal foundation plan, consolidated baseline audit and CS01 episode proposal |

Start **M00-E01 only**. Each episode uses EPISODE and VIDEO-NOTES templates, separate handoff, and stops for owner approval. If its required evidence cannot be collected, document the blocker and do not advance automatically. The checklist below describes the whole milestone, not a single authorized task. Compile/tests belong in E04 for this read-only audit; earlier steps must not imply that checks not yet run have passed. M00 remains incomplete until all audit gates and owner approval are satisfied.


1. Verify Git remote/current slug, branch, HEAD, working tree, roadmap PR merge and all required revision-3 docs. If roadmap is not merged into main, report exact state and ask owner to merge; read its branch for planning only. No destructive checkout or merge. Verify `python3 Tools/Codex/check_roadmap.py` output; identify prerequisite-order contradictions beyond what the script checks.
2. In E01 inventory the host, Git, Python, official Codex plugin, CLI and installed Editor matching ProjectVersion.txt. Use the [platform preparation table](Documentation/Codex/TOOLCHAIN.md#platform-preparation-during-m00) to record module presence, exact tool versions where available, and missing or unchecked items. In E02 verify licensing and the active Editor for this exact checkout, compare its configured Android paths with the inventory and record physical device availability. Record which CLI or MCP observation was actually made. Record missing support and the specific remedy before the first affected target check.
3. Inventory tracked Runtime/Editor/Demos/Tests/Documentation/Packages/ProjectSettings; asmdefs/references, scene builders, missing scripts and meta/GUID pairs, baseline dependencies, package lock and existing CI. Use Unity APIs/MCP for real scene reference checks; static scans alone do not prove absence of broken references. Inspect actual scene and test counts for P01–P13, not earlier claims.
4. Capture clean compile/import and current EditMode/PlayMode results using Editor batchmode or installed verified equivalent. Do not open a second Editor on locked project. Logs/XML in ignored artifacts directory; commit summary only. If tools unavailable, explicitly mark blocked and do not count tests as passed. Inspect representative demos and console (input/reset/scene unload) where possible; list manual/device/browser work pending.
5. Record P01–P13 as historical material in the baseline inventory. Teach the new course from scratch. If an old example is proposed for reuse, review that example against its new scenario and platform criteria in its own authorized episode and record the decision there. P14–P41 planned; no need to retrieve old review ZIPs. Preserve all existing assets.
6. Propose minimal foundational changes for next task: launcher/HUD, build profiles, naming/namespace ADR if needed, reproducible CLI test wrapper, ignore/evidence policy, status workflow, CI licensing prerequisites. No unrelated scaffolding or package upgrades. Propose a concrete initial CS01 brief and identify prerequisites.
7. Save `Documentation/Evidence/M00/BaselineAudit.md` (redacted, actual evidence) and handoff report. If docs/working tree constraints prevent writing there, report findings in response. Report structural check, compile/tests separately, exact command/results, issues by severity, owner actions. Stop and wait for owner approval; do not move to the next module or commit/push by default.

For the recording sequence see the [episode guide](Documentation/Episodes/README.md). E02 uses the installed CLI for a read-only project and scene check. A supported MCP client may show the same observation when appropriate. E04 introduces how to read an NUnit assertion in the Test Runner before CS01 uses it. Keep the original episode boundaries and record only actual observations.
