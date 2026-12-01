# Start here

Use this guide to begin Unity Software Engineering. The [course overview](README.md) explains the curriculum structure.

## Learning path

1. Complete the five preparation lessons, M00-E01 through M00-E05.
2. Complete C# Programming Fundamentals, CF-E01 through CF-E20.
3. Continue with CS01-E01 in [section 03](Documentation/MasterRoadmap.md#section-03), then follow sections 03–10 in order.
4. Finish the four integration projects in [section 11](Documentation/MasterRoadmap.md#section-11).

The [course roadmap](Documentation/MasterRoadmap.md) is the single learning sequence for everyone. No separate route or skipped section is needed.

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
