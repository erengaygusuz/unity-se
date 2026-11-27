# M00-E01 baseline inventory

## Source and curriculum

Record the full Git SHA used on camera and compare the catalog, sequence and ledger at that revision. Read CS01 in the catalog and in the ledger. Run the structural and numbered-episode prerequisite checks from the course repository root.

```sh
git remote get-url origin
git rev-parse HEAD
python3 Tools/Codex/check_roadmap.py
python3 Tools/Codex/check_episode_prerequisites.py /run/media/ereng/files/videos/courses/unity/unity-se
```

The second Python command uses the separate publication directory. A planned primary platform identifies the evidence needed for module acceptance.

## Installed tools

The following observations were collected on the local CachyOS workstation on 27 November 2026.

| Item | Observation |
|---|---|
| Host | Linux 6.18.60-3-cachyos-lts, x86_64. Git 2.56.1, Python 3.14.10, Codex CLI 0.162.1, Unity Hub 3.21.0-1. |
| Official Unity Codex Plugin | The host’s `codex plugin list` reported `unity@openai-curated-remote` installed and enabled at 0.1.10-beta. |
| Unity CLI and Editor | CLI 1.0.0-beta.5. The user-context CLI reported the install root `/run/media/ereng/files/unity/editors`. Its installed list included 6000.3.21f1, 2022.3.62f3 and 2021.3.45f2. The selected executable returned 6000.3.21f1, matching ProjectVersion.txt. |
| Android | SDK platforms android-34, android-35 and android-36, build-tools 36.0.0, NDK 27.2.12479018, Temurin OpenJDK 17.0.18+8 and ADB 1.0.41 (36.0.0-13206524). |
| Web | Web Build Support was listed for 6000.3.21f1 and its BuildTools directory was present. Firefox 160.0.1 and Chromium 158.0.8127.36 reported their versions. |

To reproduce the installation checks in a host terminal:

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

E02 owns the live project identity, configured Android paths, licensing and device observation. E04 owns baseline compile, Console and fresh EditMode/PlayMode results. Mobile and browser playback require target evidence from their respective lessons.
