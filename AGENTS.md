# Unity Software Engineering — Codex repository instructions

## Mission and authoritative context
Build a reproducible educational reference, not a collection of disconnected snippets. The curriculum contains 214 core modules in 23 phases, eight prerequisite-ordered learning levels, and four optional integration showcases. Before modifying anything, read `PROJECT_RULES.md`, `Documentation/MasterRoadmap.md`, `Documentation/DeliveryPlan.md`, `Documentation/EngineeringStandards.md`, `Documentation/PlatformDemoStandards.md` and `Documentation/ModuleStatus.md`. These documents govern scope, evidence and status. If missing or conflicting, stop implementation and reconcile with the owner. Read relevant existing docs and any scoped AGENTS.md.

## Task boundary
- Deliver one owner-authorized episode per task. Use a focused branch or worktree based on current `main`, or continue from the owner-approved module checkpoint. Preserve uncommitted work and recorded commits. Never force-push, run `git reset --hard` or run `git clean -fdx`. The owner controls commits, pushes and merges unless explicitly delegated. Release and production access require their own authorization.
- Start at M00 and develop each module from its catalog brief when its prerequisites and episode are approved. M00-E05 identifies the starting state, evidence and open checks for CS01-E01.
- Use learning sequence plus mandatory prerequisites, not ascending IDs. A dependency must be accepted or explicitly waived by owner with rationale; do not silently skip gates. Record blockers. Do not begin another episode or module until the current episode is handed back and the owner authorizes next. Independent agents may investigate in parallel, but one writer per file and one Editor writer per project.

## Engineering contract
- Use the pinned Unity Editor 6000.3.21f1, Built-In Render Pipeline and Input System 1.20.0. Verify dependency versions in Packages/manifest.json and Packages/packages-lock.json for the checkout under review. Do not upgrade or switch render pipeline by convenience.
- Pure C# domain/algorithm contracts when possible, Unity presentation and composition separated. Explicit dependencies, focused classes, correct lifecycle, meaningful validation; no needless interfaces/global state. Follow EngineeringStandards for module namespaces and assembly dependencies. No UnityEditor references in runtime. No external art; use original/built-in/procedural visuals. Write source, demo UI and engineering documentation in English. Write learner-facing course introductions (including the root README), recording notes and YouTube metadata in Turkish. Preserve Unity terms and source identifiers. Owner reports may be Turkish.
- Demo follows catalog genre, dimension and primary target. A genuine interaction, visible result, reset and concise controls; varied scenarios. For 2.5D document plane and physics. Shared infrastructure must not hide teaching topic. Editor-only examples need no fake player scene. No unsupported platform claims.
- Use official Unity plugin skills first, then CLI; use live MCP for scene inspection and manipulation if needed. Unity Editor batchmode and test XML are independent evidence. Read `Documentation/Codex/TOOLCHAIN.md`. Never edit Unity YAML by guesswork, use Unity serialization/APIs and inspect diff. Do not execute arbitrary downloaded code or expose tokens, license files, signing keys or MCP ports.
- Packages: add only required pinned packages after license, maintenance, compatibility, AOT and isolated profile review. Zenject/Extenject separate; legacy UniRx separate as needed. Do not install all 23 packages. No production monetization/analytics credentials.

## Mandatory workflow

For M00, [FIRST-TASK.md](FIRST-TASK.md) assigns each check to a specific episode. E01 collects the read-only inventory, E02 checks the live connection, E03 inspects project contents, and E04 runs the baseline compile and tests. Apply the steps below to the authorized episode and record later checks as pending.

1. Preflight: `git status --short`, current branch/base, project version, manifest/lock, actual tools/Editor/project connection. Read module entry, prerequisite status and relevant skill. Write task plan and acceptance criteria using templates.
2. Implement domain logic and tests, then presentation/scene/tool. Use deterministic seeds and lifecycle cleanup. Verify actual compile after Unity refresh. Run relevant EditMode and PlayMode; run suite regressions before acceptance. No reducing tests to hide defects.
3. Test primary platform (physical Android/iOS where claimed; actual browser build; desktop OS-specific; Editor-only N/A with reason). Capture evidence: commit or dirty-tree identifier, exact commands, tool versions, test XML and counts, logs, controls and screenshots/video if relevant, actual benchmark/device/browser. Evidence goes under Documentation/Evidence/<ID>/ or CI links; raw generated outputs ignored. No fabricated numbers or inferred passes. Mark BLOCKED for missing environment or unresolved errors.
4. Have a separate review pass (prefer independent Codex context) examine diff, behavior, tests, architecture, platform and docs. Fix verified findings; rerun affected checks. Run `git diff --check`; inspect untracked files, meta/GUIDs, no secrets/build/cache noise. Update status only to supported stage; ACCEPTED requires owner approval and all applicable gates.
5. Deliver a report using `Documentation/Codex/Templates/HANDOFF.md`: changed paths, decisions, commands/results, blockers, review findings, remaining manual verification, status recommendation. Stop after task. Never claim a PR merged or test passed without evidence.

## Skills and reviewer roles
Project skills live in `.agents/skills/*/SKILL.md`. Invoke explicitly by name if auto discovery is unavailable. Role prompts in `Documentation/Codex/Agents/` can be used in separate Codex sessions or supported subagents. They are not automatically registered agents; do not assume concurrency or shared state. Do not duplicate the official Unity skills; these enforce project-specific gates.

## Video-first task granularity (mandatory)
Read `Documentation/Codex/EPISODE-WORKFLOW.md` and use `use-episode-delivery` for episode work. Match the authorized ID to the existing recording plan. Propose a new episode only for a missing learning objective or a lesson that needs splitting. Preserve assigned IDs, playlist positions and module gates. Plan one learning goal, tests for new behavior, an observable checkpoint and a short Turkish narration. Use the EPISODE and VIDEO-NOTES templates to record actual checks, files, demo steps, title, description, tags and limitations. M00 follows the sequence in FIRST-TASK.md. Stop after each episode for owner review. The module ledger tracks final acceptance separately.

## Publishing records

Follow [Documentation/Episodes/README.md](Documentation/Episodes/README.md) for the stable tested code link, Turkish recording record, publication URL and prerequisite lookup. CF is a supplementary publishing track. Record only the evidence for the authorized episode.
