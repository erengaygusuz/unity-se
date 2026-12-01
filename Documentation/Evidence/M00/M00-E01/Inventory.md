# M00-E01 baseline inventory

## Technical baseline

The following observations were collected on 27 November 2026 from an earlier repository checkout. They are historical evidence, not verification of the new M00-E01 episode branch. Repeat the applicable read-only checks on that branch before owner approval.

| Check | Historical observation |
|---|---|
| Repository identity | The remote identified erengaygusuz/unity-se; the six governing documents were present. |
| Curriculum | The structural roadmap check passed. The catalog, learning order and ledger contained 214 core modules, with 214 PLANNED and 0 ACCEPTED. CS01 is the first core module, a 2D Web inventory example. |
| Project configuration | Editor 6000.3.21f1; Input System 1.20.0; Unity Test Framework 1.6.0. |

## Installed tools

| Item | Observed version or state |
|---|---|
| Host | Linux x86_64; Git 2.56.1; Python 3.14.10; Codex CLI 0.162.1; Unity Hub 3.21.0-1 |
| Unity plugin | Installed and enabled, 0.1.10-beta |
| Unity CLI | 1.0.0-beta.5 |
| Unity Editor | 6000.3.21f1 matched ProjectVersion.txt |
| Android | SDK platforms 34–36; build-tools 36.0.0; NDK 27.2.12479018; OpenJDK 17.0.18+8; ADB 1.0.41 |
| Web | Web Build Support present; Firefox 160.0.1 and Chromium 158.0.8127.36 |

## Reproduce the checks

Run the following in a checkout of the episode branch when available:

```sh
git remote get-url origin
git status --short --branch
python3 Tools/Codex/check_roadmap.py
git --version
python3 --version
codex --version
codex plugin list
unity --version
unity install-path --get --format json
unity editors --installed --format json
```

Compare the actual Editor with ProjectVersion.txt. Use the installed Editor directory reported on the current host:

```sh
: "${EDITOR_DIR:?Set the directory containing the Unity executable}"
android_dir="$EDITOR_DIR/Data/PlaybackEngines/AndroidPlayer"
"$EDITOR_DIR/Unity" -version
ls "$android_dir/SDK/platforms" "$android_dir/SDK/build-tools"
cat "$android_dir/NDK/source.properties"
"$android_dir/OpenJDK/bin/java" -version
"$android_dir/SDK/platform-tools/adb" version
ls "$EDITOR_DIR/Data/PlaybackEngines/WebGLSupport/BuildTools"
```

Use the [toolchain guide](../../../Codex/TOOLCHAIN.md) for platform-specific paths. E02 owns live Editor identity, configured Android paths, licensing and device observation. E04 owns baseline compilation, Console and fresh EditMode/PlayMode results. Record current results separately; do not infer mobile or Web build success from installed tools.
