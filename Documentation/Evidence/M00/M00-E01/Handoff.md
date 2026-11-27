# M00-E01 handoff

**Episode status: READY_FOR_OWNER_REVIEW.** The objective is to identify the curriculum baseline and inventory the tools for recording. The six governing documents, measured versions, structural results, exact commands and open checks are in the [inventory](Inventory.md). The [episode brief](../../../Episodes/M00/M00-E01-brief.md) and [Turkish script and YouTube draft](../../../Episodes/M00/M00-E01-video-tr.md) refer to the same source checkpoint.

| Item | Result |
|---|---|
| Starting source | `docs/m00-e01-environment-inventory` from `21a22c6119a701d7fe2acf960ea0589b41bf69c8` on main. This is the verified teaching checkout. |
| Changes for E01 | Added the brief, Turkish video notes, this handoff and inventory. Updated the first lesson’s presenter notes in the separate recording package. No Unity source, package, scene, project setting or module state changed. |
| Structural verification | Roadmap checker passed; 214 catalog/sequence/ledger entries. Recording prerequisites resolved for all 516 numbered lessons; zero unconditional later references. |
| Tool verification | Matching Editor and CLI versions observed. Android and Web support and the bundled Android dependency versions were checked locally. Host CLI discovery and executable version output agreed. |
| Compile, EditMode, PlayMode and platform smoke | Not run in E01. See the scoped evidence limits in the inventory. No test counts or platform acceptance claimed. |
| Course progress | 201 PLANNED and 13 REAUDIT. No core module accepted. M00-E01 is a setup episode outside the 214 modules. |

Pre-merge review of PR #1 found malformed prerequisite rules and swapped entries in a playlist index that the validators previously accepted. Commit `acdfd6175507d55154afc613fde9dfacf3c47a43` corrected the checks and empty-note diagnostics. Five targeted bad inputs and four earlier regression inputs were rejected; the real publication package passed before integration.

An independent reviewer checked the E01 records and the presenter card against FIRST-TASK.md and the toolchain guide. The review identified a missing on-screen step for the project and official Unity skills and an ambiguous statement about legacy gameplay. The presenter notes now show AGENTS.md, the episode skill, FIRST-TASK.md and using-unity. The inventory explicitly scopes the unperformed gameplay check to E01. The full publication validator was rerun after the recording-card update.

E02 requires separate owner authorization. Its next observation is whether a live Editor for this checkout is reachable and which Android paths/device it actually uses.
