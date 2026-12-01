# Start here

Use this guide to begin Unity Software Engineering. The [course overview](README.md) explains the curriculum structure.

## Learning path

1. Start with [M00-E01](Documentation/Episodes/README.md#m00-e01). Compare the version in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) with the Editor installed through Unity Hub.
2. Follow the [five preparation episodes](FIRST-TASK.md) in order. M00-E04 introduces Unity Test Runner and NUnit assertions.
3. If variables, assignment, methods and classes are unfamiliar, complete the optional CF-E01–CF-E20 track before starting CS01.
4. Find CS01 in [Level 1](Documentation/MasterRoadmap.md#learn-level-1), inspect its catalog row and look up the same ID in [Module Status](Documentation/ModuleStatus.md).
5. In CS01-E01, predict what happens when an inventory struct is copied and the copy's quantity changes. CS01-E02 repeats the experiment with a class; CS01-E03 examines a reference field inside a copied struct.

## Source branches

The branch name is the episode ID. For example, use `CS01-E01` for the first value-type lesson once the branch exists.

```sh
git fetch origin
git switch CS01-E01
```

If the branch is not yet available, consult the status ledger and continue with the available prerequisite lessons. Completed branches are retained unchanged. See the [episode guide](Documentation/Episodes/README.md).

## Check the environment

From the repository root:

```sh
git remote get-url origin
git status --short --branch
python3 Tools/Codex/check_roadmap.py
```

The last command checks module IDs, learning order, the status ledger and selected prerequisites. It does not run Unity tests.

## Contribute

Read [AGENTS.md](AGENTS.md), [project rules](PROJECT_RULES.md), [engineering standards](Documentation/EngineeringStandards.md) and the [episode workflow](Documentation/Codex/EPISODE-WORKFLOW.md). Use the [toolchain guide](Documentation/Codex/TOOLCHAIN.md) for actual Unity operations. Work on one authorized episode at a time and record its evidence.
