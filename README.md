# Unity Software Engineering

A practical computer science and software engineering reference for Unity and C# developers. Learn by implementing, testing, visualizing and explaining independent examples, from programming fundamentals to production architecture and game algorithms.

**Scope:** 214 core modules across 23 phases, eight learning levels, plus four optional cross-platform integration showcases. **Current status:** planning revision 3; 13 historical pattern implementations require re-audit, 201 modules planned (including 28 with prior external draft packages), zero accepted under the new standard. Existing code can be retained, refactored or rebuilt. Nothing is accepted merely because it existed or a ZIP was produced.

## Start here

| Document | Purpose |
|---|---|
| [Master Roadmap](Documentation/MasterRoadmap.md) | Every ID, demo genre, dimension, primary platform, level, specific acceptance and learning order |
| [Delivery and Learning Plan](Documentation/DeliveryPlan.md) | Milestones, prerequisites, migration, career priorities and work sequence |
| [Module Status](Documentation/ModuleStatus.md) | Authoritative revision-3 acceptance ledger |
| [Project Rules](PROJECT_RULES.md) | Mandatory quality and owner review policy |
| [Engineering Standards](Documentation/EngineeringStandards.md) | Architecture, code, algorithms, packages, tests, performance and delivery |
| [Platform and Demo Standards](Documentation/PlatformDemoStandards.md) | Web, mobile, desktop and Editor verification; 2D/2.5D/3D; optional integration games |
| [Pattern Index](Documentation/PatternIndex.md) | Historical pattern roadmap |
| [Technology Index](Documentation/TechnologyIndex.md) | Existing technology usage and new catalog pointer |
| [Architecture](Documentation/Architecture.md) / [Testing](Documentation/Testing.md) | Existing pattern-specific conventions, supplemented by revision 3 |

## Curriculum
| Phase | Track | Modules |
|---|---|---:|
| 01 | Fundamentals | 7 |
| 02 | Object Creation | 6 |
| 03 | Structural Patterns | 8 |
| 04 | Behavioral Patterns | 7 |
| 05 | Game Programming & Architecture Patterns | 13 |
| 06 | Production Libraries & Technologies | 23 |
| 07 | Architecture Examples | 10 |
| 08 | Data Structures | 14 |
| 09 | Sorting | 10 |
| 10 | Searching | 8 |
| 11 | Graph & Pathfinding | 10 |
| 12 | Algorithm Design Techniques | 10 |
| 13 | Game-Specific Algorithms | 12 |
| 14 | C# Foundations | 10 |
| 15 | Engineering Principles | 8 |
| 16 | Unity Foundations & Mathematics | 8 |
| 17 | Gameplay Systems | 8 |
| 18 | Editor Tooling | 8 |
| 19 | Mobile Development | 8 |
| 20 | Profiling & Optimization | 8 |
| 21 | LiveOps & Remote Content | 8 |
| 22 | Testing, Git & Delivery | 8 |
| 23 | Portfolio Capstones | 2 |
| | Total | **214** |

Learning starts with C#, Unity and tests; progresses through data structures, basic algorithms, SOLID/patterns, modern libraries, mobile gameplay and production; finishes with advanced algorithms, DOTS and legacy studies. Stable module IDs are not the learning order. See Master Roadmap.

## Technology and compatibility
Existing baseline: Unity 6.3 (6000.3.21f1), Built-In Render Pipeline, C#, Input System 1.20.0, NUnit/Unity Test Framework and UniTask 2.5.11. Keep the baseline until a verified upgrade is approved. New packages are planned, not installed. Use isolated sample profiles where dependencies conflict. No third-party art assets; use Unity primitives, built-in visuals and original procedural content.

## Open and run
Clone the repository, install the recorded Unity version and required target build support through Unity Hub, open the project root and allow package resolution. Existing pattern scenes live in Assets/_Project/Demos/Scenes; existing scene builders are available under Unity Design Patterns/Build Demos in the Editor. New launcher, build profiles and scenes are planned. Run tests from Window > General > Test Runner; verify actual results and Console. Platform labels are targets, not guarantees. No new build/test result is claimed by this roadmap.

## Project organization
Assets/_Project/Runtime holds independent domain and presentation modules; Editor holds tools/builders; Demos contains scenes and materials; Tests contains EditMode, PlayMode and planned performance suites. Documentation holds the curriculum and evidence. Existing IDs, namespaces, GUIDs and history are preserved unless a reviewed change explicitly requires migration. New modules use stable category/ID folders.

## Project principles
One clear learning goal, correct C# core, meaningful Unity demo, documented trade-offs, reproducible tests, safe lifecycle, measured performance where relevant, target-specific evidence, owner-reviewed commits. Use the appropriate example genre and dimension (2D, 2.5D, 3D) instead of repeating identical primitive interactions. Planned primary targets: 75 Web, 70 desktop, 49 Android-first mobile, one iOS-specific, 19 Editor/test. Secondary support requires separate evidence.

The repository is [erengaygusuz/unity-se](https://github.com/erengaygusuz/unity-se). Start with the [course setup](START-HERE.md) and [episode recording guide](Documentation/Episodes/README.md).
