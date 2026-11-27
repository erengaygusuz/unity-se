# Unity Software Engineering — Codex repository instructions

## Mission and authoritative context
Build a reproducible educational reference, not a collection of disconnected snippets. The curriculum contains 214 core modules in 23 phases, eight prerequisite-ordered learning levels, and four optional integration showcases. Before modifying anything, read `PROJECT_RULES.md`, `Documentation/MasterRoadmap.md`, `Documentation/DeliveryPlan.md`, `Documentation/EngineeringStandards.md`, `Documentation/PlatformDemoStandards.md` and `Documentation/ModuleStatus.md`. These revision-3 documents govern scope, evidence and status; historical pattern docs are baseline only. If missing or conflicting, stop implementation and reconcile with the owner. Read relevant existing docs and any scoped AGENTS.md. Do not replace these documents with older downloads.

## Task boundary
- Default: one small owner-authorized episode (within one module or infrastructure milestone) per task. Start from current main after owner merges the roadmap; use a focused branch/worktree. Never overwrite dirty work, force-push, reset --hard, clean -fdx, or merge without owner approval. The owner controls commit/push/merge unless explicitly delegated. Do not assume a request for implementation grants release or production access.
- M00 baseline first. Existing P01–P13 require fresh audit; retain/refactor/rebuild as warranted. P14–P41 external archives are optional, not accepted implementations and are not required. Preserve stable IDs, history, GUIDs and references where retained. No blanket deletion.
- Use learning sequence plus mandatory prerequisites, not ascending IDs. A dependency must be accepted or explicitly waived by owner with rationale; do not silently skip gates. Record blockers. Do not begin another episode or module until the current episode is handed back and the owner authorizes next. Independent agents may investigate in parallel, but one writer per file and one Editor writer per project.

## Engineering contract
- Keep pinned Unity baseline 6000.3.21f1 / Built-In / Input System 1.20.0 / UniTask 2.5.11 unless current checked-in settings or owner-approved ADR supersede. Inspect actual files. Do not upgrade or switch render pipeline by convenience.
- Pure C# domain/algorithm contracts when possible, Unity presentation and composition separated. Explicit dependencies, focused classes, correct lifecycle, meaningful validation; no needless interfaces/global state. Namespaces/asmdefs must follow EngineeringStandards and reviewed migration. No UnityEditor references in runtime. No external art; use original/built-in/procedural visuals. English source, UI and technical docs; owner reports may be Turkish.
- Demo follows catalog genre, dimension and primary target. A genuine interaction, visible result, reset and concise controls; varied scenarios. For 2.5D document plane and physics. Shared infrastructure must not hide teaching topic. Editor-only examples need no fake player scene. No unsupported platform claims.
- Use official Unity plugin skills first, then CLI; use live MCP for scene inspection and manipulation if needed. Unity Editor batchmode and test XML are independent evidence. Read `Documentation/Codex/TOOLCHAIN.md`. Never edit Unity YAML by guesswork, use Unity serialization/APIs and inspect diff. Do not execute arbitrary downloaded code or expose tokens, license files, signing keys or MCP ports.
- Packages: add only required pinned packages after license, maintenance, compatibility, AOT and isolated profile review. Zenject/Extenject separate; legacy UniRx separate as needed. Do not install all 23 packages. No production monetization/analytics credentials.

## Mandatory workflow

For M00, [FIRST-TASK.md](FIRST-TASK.md) assigns each check to a specific episode. E01 collects the read-only inventory, E02 checks the live connection, E03 inspects project contents, and E04 runs the baseline compile and tests. Apply the steps below to the authorized episode and record later checks as pending.

1. Preflight: `git status --short`, current branch/base, project version, manifest/lock, actual tools/Editor/project connection. Read module entry, prerequisite status and relevant skill. Write task plan and acceptance criteria using templates.
2. Implement domain logic and tests, then presentation/scene/tool. Use deterministic seeds and lifecycle cleanup. Verify actual compile after Unity refresh. Run relevant EditMode and PlayMode; run suite regressions before acceptance. No reducing tests to hide defects.
3. Test primary platform (physical Android/iOS where claimed; actual browser build; desktop OS-specific; Editor-only N/A with reason). Capture evidence: commit or dirty-tree identifier, exact commands, tool versions, test XML and counts, logs, controls and screenshots/video if relevant, actual benchmark/device/browser. Evidence goes under Documentation/Evidence/<ID>/ or CI links; raw generated outputs ignored. No fabricated numbers or inferred passes. Mark BLOCKED for missing environment or unresolved errors.
4. Have a separate review pass (prefer independent Codex context) examine diff, behavior, tests, architecture, platform and docs. Fix verified findings; rerun affected checks. Run `git diff --check`; inspect untracked files, meta/GUIDs, no secrets/build/cache noise. Update status only to supported stage; ACCEPTED requires owner approval and all applicable gates. Historical checkmarks are not current acceptance.
5. Deliver a report using `Documentation/Codex/Templates/HANDOFF.md`: changed paths, decisions, commands/results, blockers, review findings, remaining manual verification, status recommendation. Stop after task. Never claim a PR merged or test passed without evidence.

## Skills and reviewer roles
Project skills live in `.agents/skills/*/SKILL.md`. Invoke explicitly by name if auto discovery is unavailable. Role prompts in `Documentation/Codex/Agents/` can be used in separate Codex sessions or supported subagents. They are not automatically registered agents; do not assume concurrency or shared state. Do not duplicate the official Unity skills; these enforce project-specific gates.

## Video-first task granularity (mandatory)
Read `Documentation/Codex/EPISODE-WORKFLOW.md` and use `use-episode-delivery` for every task. Preserve curriculum IDs and all module gates. Split only the current authorized module into small teachable episodes (e.g. CS01-E01); do not bulk implement. Plan one learning goal, tests for new behavior, observable checkpoint, and a short Turkish narration plan. Use EPISODE and VIDEO-NOTES templates; record actual verification, files, demo steps, title/description/tags, limitations. No fake results or timestamps. M00 is also split into sequential episodes in FIRST-TASK.md; approval is required between them. Episode readiness never implies module acceptance. Stop after each episode.

## Publishing records

Follow [Documentation/Episodes/README.md](Documentation/Episodes/README.md) for the stable tested code link, Turkish recording record, publication URL and prerequisite lookup. CF is a supplementary publishing track. Record only the evidence for the authorized episode.
