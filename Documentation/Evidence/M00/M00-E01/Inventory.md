# M00-E01 baseline inventory

Observed on 27 November 2026 on the local CachyOS workstation. The teaching checkpoint is the merged source tree at [21a22c6](https://github.com/erengaygusuz/unity-se/tree/21a22c6119a701d7fe2acf960ea0589b41bf69c8). This episode examines documents and installed tools.

## Source and curriculum

| Check | Observation |
|---|---|
| Repository and integration | The origin resolves to `erengaygusuz/unity-se`. [PR #1](https://github.com/erengaygusuz/unity-se/pull/1) reported MERGED at 2026-11-27 07:37:39 UTC, with tested PR head `acdfd6175507d55154afc613fde9dfacf3c47a43`. Local main and origin/main both pointed to the full teaching SHA above. |
| Working tree | The episode started on a clean branch named `docs/m00-e01-environment-inventory` at that SHA. The episode records were added after taking this baseline. |
| Governing files | Git tracks PROJECT_RULES.md and Documentation/{MasterRoadmap,DeliveryPlan,EngineeringStandards,PlatformDemoStandards,ModuleStatus}.md at this checkpoint. AGENTS.md, FIRST-TASK.md, the episode workflow and the recording prerequisite register are also present. |
| Catalog / sequence / status | The structural checker passed. All 214 IDs match across the catalog, sequence and ledger. A separate comparison matched all 214 catalog topic names and levels to their numbered entries. Status counts: 201 PLANNED, 13 historical REAUDIT and 0 ACCEPTED. CS01 is first in Level 1 and PLANNED; its example is a 2D inventory with Web as primary target. |
| Prerequisites | The recording register resolved all 516 numbered lessons. There were 0 unconditional later-checkpoint references and 248 distinct conditional later references. For example, lesson 295 can teach measurement procedure before 304–305, but a performance improvement claim requires the PERF01 baseline. M00-E01 requires read access to the checkout and roadmap. |
| Package pins | Manifest and lock agree on Input System 1.20.0 and UniTask 2.5.11. The lock contains Unity Test Framework 1.6.0. Neither file lists com.unity.pipeline. Live CLI/MCP capability in this project remains to be checked during E02. |

To repeat the source checks from the repo root:

```sh
git remote get-url origin
git status --short --branch
git rev-parse HEAD main origin/main
git rev-list --left-right --count main...origin/main
python3 Tools/Codex/check_roadmap.py
python3 Tools/Codex/check_episode_prerequisites.py /run/media/ereng/files/videos/courses/unity/unity-se
```

The divergence command returned two zeros at inventory time. If main advances, use the fixed SHA to reproduce this lesson. The recording checker additionally needs the separately maintained publication folder.

## Installed tools

| Item | Observation and source |
|---|---|
| Workstation | CachyOS Linux, x86_64, kernel 6.18.60-3-cachyos-lts (`uname -smr`); the project volume showed 674 GiB available (`df -h .`, point-in-time). Git 2.56.1, Python 3.14.10, Codex CLI 0.162.1 and Unity Hub package 3.21.0-1. |
| Official Codex plugin | The host's `codex plugin list` reported `unity@openai-curated-remote` installed and enabled at 0.1.10-beta. Its package manifest names Unity Technologies. The installed using-unity index and unity-cli editor-install guide were consulted. |
| Unity CLI | `unity --version` returned 1.0.0-beta.5. Local help lists `editors`, `install-path` and `mcp`; `unity mcp --help` lists project-path selection. The installed CLI rejected `self-update --check` as an unknown command. No freshness claim or update was made. |
| Editor discovery | In the sandbox the install path was the default home path and the CLI returned an empty list. In the actual user context `unity install-path --get --format json` returned `/run/media/ereng/files/unity/editors`; `unity editors --installed --format json` listed 6000.3.21f1, 2022.3.62f3 and 2021.3.45f2. Hub's configured secondary install directory matched the host CLI. |
| Pinned Editor | ProjectVersion.txt requests 6000.3.21f1 (c02631ffc030). The executable from the matching installation returned 6000.3.21f1 with `-version`. Its release version was confirmed directly; the revision hash is the project's pin. |
| Android Build Support | AndroidPlayer directory, Android build program and Editor extension exist. SDK platforms android-34, android-35 and android-36, build-tools 36.0.0 and platform-tools 36.0.0 are present. The bundled NDK reports 27.2.12479018. The bundled Java executable reports Eclipse Temurin OpenJDK 17.0.18+8. |
| ADB | The selected installation's SDK binary returned Android Debug Bridge 1.0.41, build 36.0.0-13206524. Device enumeration, authorization, and the Editor's configured External Tools paths remain E02 observations. |
| Web | WebGLSupport contains the Editor extension, build tools and player variations. Firefox 160.0.1 and Chromium 158.0.8127.36 reported their versions. Browser playback awaits a Web build of the relevant lesson. |
| iOS | This host runs Linux, xcodebuild was absent from PATH and the pinned installation's module metadata marked iOS unselected. Access to a remote Mac, signing environment or physical iOS device was not established. Android device availability was not probed in E01. |

To inspect the same installation without opening a project, run these on the host:

```sh
unity --version
unity install-path --get --format json
unity editors --installed --format json
codex plugin list
editor_dir=/run/media/ereng/files/unity/editors/6000.3.21f1/Editor
android_dir="$editor_dir/Data/PlaybackEngines/AndroidPlayer"
"$editor_dir/Unity" -version
ls "$android_dir/SDK/platforms" "$android_dir/SDK/build-tools"
cat "$android_dir/NDK/source.properties"
"$android_dir/OpenJDK/bin/java" -version
"$android_dir/SDK/platform-tools/adb" version
ls "$editor_dir/Data/PlaybackEngines/WebGLSupport/BuildTools"
```

The inventory records local installation evidence. E02 owns live project identity, configured SDK paths, licensing and authorized device observation. E04 owns baseline compile, console and fresh EditMode/PlayMode reports. E01 ran no gameplay demo. Video recording and publication remain pending.
