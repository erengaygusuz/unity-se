# Unity Software Engineering

A practical C# and Unity course covering programming, computer science, software engineering and game development. Learn through focused examples, automated tests and playable projects.

**11 sections · 536 planned lessons · one learning sequence**

## Start here

Start with [M00-E01](Documentation/Episodes/README.md#m00-e01) and follow the course in order. Each lesson builds on the previous work. The [onboarding guide](START-HERE.md) explains how to open the project and find lesson branches.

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


The [complete roadmap](Documentation/MasterRoadmap.md) lists the topics in teaching order. [Progress](Documentation/ModuleStatus.md) records verified work.

## Episode branches

Each episode has its own Git branch named exactly after its stable ID, such as `M00-E01`, `CS01-E01` or `CF-E01`. Branches are created from `main`, reviewed and merged, then retained unchanged. Use the branch for the lesson you want to study. The `main` branch contains the integrated course. 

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
| [Master roadmap](Documentation/MasterRoadmap.md) | Ordered course sections and topic details |
| [Progress](Documentation/ModuleStatus.md) | Implementation and acceptance evidence |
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

All repository documentation, source code and demo UI use English. The course starts from a minimal Unity project. Consult the progress record for actual completion.
