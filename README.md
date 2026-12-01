# Unity Software Engineering

A practical software engineering and computer science course using C# and Unity. Learn to design, implement, test and explain software through small, reproducible examples, from fundamental programming concepts to game architecture and production systems.

**Start with [M00-E01](Documentation/Episodes/README.md#m00-e01) and the [onboarding guide](START-HERE.md).**

## Curriculum

The curriculum contains **214 core modules**, grouped into **23 subject categories** and arranged into **eight learning levels**. The subject catalog is a reference by topic; the learning sequence is the recommended order of study. A module defines a topic and acceptance criteria, while an episode teaches one focused part of it.

| Learning track | Core modules | Planned lessons |
|---|---:|---:|
| Preparation (M00) | — | 5 |
| Core curriculum (Levels 1–8) | 214 | 492 |
| Optional integration projects (X01–X04) | — | 19 |
| Optional beginner C# track (CF) | — | 20 |
| Total | 214 | 536 |

The main learning route contains 516 lessons; the optional beginner track adds 20.

## Learning sequence

| Level | Focus | Modules | Lessons |
|---|---|---:|---:|
| [1](Documentation/MasterRoadmap.md#learn-level-1) | C# and Unity essentials | 19 | 49 |
| [2](Documentation/MasterRoadmap.md#learn-level-2) | Basic data structures and algorithms | 18 | 37 |
| [3](Documentation/MasterRoadmap.md#learn-level-3) | Engineering principles and foundational patterns | 25 | 51 |
| [4](Documentation/MasterRoadmap.md#learn-level-4) | Advanced patterns and modern libraries | 30 | 63 |
| [5](Documentation/MasterRoadmap.md#learn-level-5) | Gameplay, architecture and Editor tools | 35 | 88 |
| [6](Documentation/MasterRoadmap.md#learn-level-6) | Mobile production, performance and LiveOps | 29 | 69 |
| [7](Documentation/MasterRoadmap.md#learn-level-7) | Advanced algorithms for games | 47 | 104 |
| [8](Documentation/MasterRoadmap.md#learn-level-8) | Data-oriented Unity and advanced technologies | 11 | 31 |
| Total | | 214 | 492 |

Topics include OOP, SOLID, design patterns, data structures, sorting/searching, graph algorithms, game architecture, dependency injection, asynchronous and reactive programming, profiling, mobile development and delivery. Examples span 2D, 2.5D and 3D, targeting Web, desktop, mobile or Editor/test environments as appropriate.

## How to learn

1. Complete the [five preparation episodes](FIRST-TASK.md).
2. If new to C#, complete CF-E01–CF-E20 before CS01-E01.
3. Follow the [learning sequence](Documentation/MasterRoadmap.md#learning-path). Use the [subject catalog](Documentation/MasterRoadmap.md#catalog) to find each module's scenario, target and acceptance criteria.
4. Consult [Module Status](Documentation/ModuleStatus.md) to distinguish planned work from verified and accepted implementations.
5. Explore the [optional integration projects](Documentation/PlatformDemoStandards.md#showcases) when their prerequisites are met.

## Episode branches

Each episode has its own Git branch named exactly after its stable ID, such as `M00-E01`, `CS01-E01` or `CF-E01`. Branches are created from `main`, reviewed and merged, then retained unchanged. Use the branch for the lesson you want to study. The `main` branch contains the integrated course. No numerical prefix or Git tag is required.

Once an episode branch exists and is accessible, clone it using its name:

```sh
git clone --branch M00-E01 --single-branch https://github.com/erengaygusuz/unity-se.git
```

See the [episode guide](Documentation/Episodes/README.md) for branch conventions. The example does not imply the branch already exists.

## Getting started

- Unity Editor **6000.3.21f1 (Unity 6.3)**, Built-In Render Pipeline.
- C#, Input System 1.20.0 and Unity Test Framework 1.6.0 at the baseline.
- Git and Python 3 for source control and curriculum checks.
- Android and Web Build Support when required by the lesson.

Open the repository root with Unity Hub using the specified Editor version and allow packages to resolve. Inspect [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt), [manifest.json](Packages/manifest.json) and [packages-lock.json](Packages/packages-lock.json). Run applicable tests through Window > General > Test Runner.

```sh
python3 Tools/Codex/check_roadmap.py
```

This checks curriculum structure, not Unity compilation or platform compatibility. Libraries are introduced when needed; a planned target is not proof of support.

## Documentation

| Document | Purpose |
|---|---|
| [Start here](START-HERE.md) | Onboarding and first steps |
| [Master roadmap](Documentation/MasterRoadmap.md) | Learning order, subject categories and module catalog |
| [Module status](Documentation/ModuleStatus.md) | Implementation and acceptance evidence |
| [Delivery plan](Documentation/DeliveryPlan.md) | Milestones, dependencies and review |
| [Project rules](PROJECT_RULES.md) | Quality and acceptance requirements |
| [Engineering standards](Documentation/EngineeringStandards.md) | Code, architecture, algorithms and dependencies |
| [Architecture](Documentation/Architecture.md) | Domain, presentation and test boundaries |
| [Testing](Documentation/Testing.md) | Verification practices |
| [Error handling](Documentation/ErrorHandling.md) | Validation and failure contracts |
| [Platform standards](Documentation/PlatformDemoStandards.md) | Target-specific evidence and demo conventions |
| [Episode guide](Documentation/Episodes/README.md) | Lesson scope and branch workflow |
| [Episode prerequisites](Documentation/Episodes/Prerequisites.md) | Technical preparation and dependencies |
| [Contributor instructions](AGENTS.md) and [toolchain](Documentation/Codex/TOOLCHAIN.md) | Development and verification tooling |

All repository documentation, source code and demo UI use English. The curriculum starts from a minimal Unity project; consult the status ledger for actual progress.
