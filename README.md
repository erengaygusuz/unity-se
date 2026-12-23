# Unity Software Engineering

A practical C# and Unity course covering programming, computer science, software engineering and game development. Learn through focused examples, automated tests and playable projects.

**11 sections · 536 lessons · one learning sequence**

## Start here

Begin with [M00-E01 — Repository, roadmap and installed tools](Documentation/Lessons/01-Preparation/M00-E01.md) in [Section 01 — Preparation](Documentation/MasterRoadmap.md#section-01). Follow the sections below in order. After the five preparation lessons, continue with [CF-E01 — First C# Example and Console](Documentation/Lessons/02-CSharpProgrammingFundamentals/CF-E01.md).

## Course outline

| Section | Topic | Lessons | Lesson numbers |
|---:|---|---:|---:|
| 01 | [Preparation](Documentation/MasterRoadmap.md#section-01) | 5 | 1–5 |
| 02 | [C# Programming Fundamentals](Documentation/MasterRoadmap.md#section-02) | 20 | 6–25 |
| 03 | [C# and Unity Essentials](Documentation/MasterRoadmap.md#section-03) | 49 | 26–74 |
| 04 | [Basic Data Structures and Algorithms](Documentation/MasterRoadmap.md#section-04) | 37 | 75–111 |
| 05 | [Software Engineering Principles and Foundational Patterns](Documentation/MasterRoadmap.md#section-05) | 51 | 112–162 |
| 06 | [Advanced Patterns and Modern Libraries](Documentation/MasterRoadmap.md#section-06) | 63 | 163–225 |
| 07 | [Gameplay, Architecture and Editor Tools](Documentation/MasterRoadmap.md#section-07) | 88 | 226–313 |
| 08 | [Mobile Development, Performance and LiveOps](Documentation/MasterRoadmap.md#section-08) | 69 | 314–382 |
| 09 | [Advanced Data Structures and Algorithms](Documentation/MasterRoadmap.md#section-09) | 104 | 383–486 |
| 10 | [Data-Oriented Unity and Advanced Technologies](Documentation/MasterRoadmap.md#section-10) | 31 | 487–517 |
| 11 | [Integration Projects](Documentation/MasterRoadmap.md#section-11) | 19 | 518–536 |
| | **Total** | **536** | **1–536** |

The [course roadmap](Documentation/MasterRoadmap.md) describes each topic and its demonstration. Use the [ordered lesson IDs](Documentation/Lessons/LessonOrder.txt) to find the exact sequence and [course progress](Documentation/Progress.md) to track the status of each lesson.

## Episode branches

A lesson branch uses its ID, such as `M00-E01`, `CF-E01` or `CS01-E01`. Use GitHub's branch selector to look up the lesson you are studying. A completed lesson branch stays available as a reference and `main` follows the integrated course.

To list an exact lesson branch and clone it once it exists, run these commands in order:

```sh
git ls-remote --exit-code --heads https://github.com/erengaygusuz/unity-se.git refs/heads/M00-E01
git clone --branch M00-E01 --single-branch https://github.com/erengaygusuz/unity-se.git
```

If the first command exits with status 2, the remote has no branch by that name yet. You can still read the roadmap and course progress while waiting for lesson branches to become available.

## Getting started

- Unity Editor **6000.3.31f1 (Unity 6.3)**, Built-In Render Pipeline.
- C#, Input System 1.20.2 and Unity Test Framework 1.6.0 at the baseline.
- Git for source control.
- Android and Web Build Support when required by the lesson.

When following an earlier branch, use the Editor version recorded on that branch. Open the folder containing `Assets`, `Packages` and `ProjectSettings` in Unity Hub with the specified Editor version. Wait for package resolution and script compilation to finish. The [project version](ProjectSettings/ProjectVersion.txt), [manifest](Packages/manifest.json) and [package lock](Packages/packages-lock.json) record the required versions.

## Try the starter tests

Open **Window → General → Test Runner**. In **EditMode**, run `StarterScene_IsAvailableInTheAssetDatabase` to check that Unity can load the starter scene as an asset. In **PlayMode**, run `TestInfrastructure_CanRunPlayModeTest` to create a GameObject and inspect it after a frame. Read the two [test fixtures](Assets/_Project/Tests) alongside the runner results.

The [engineering standards](Documentation/EngineeringStandards.md) explain how later lessons test C# behavior, Unity runtime interactions and platform builds.

## License

The course's original code and documentation use the [MIT License](LICENSE). Unity and packages listed in the manifest retain their respective licenses.
