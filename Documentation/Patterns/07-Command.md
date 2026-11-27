# 07 — Command Pattern

**P07 historical demo.** This page describes the original implementation. The course target is to undo moves and replay them deterministically in a 2D Web puzzle. [Pattern catalog](../MasterRoadmap.md#subject-01) · [Module status](../ModuleStatus.md)

## Problem

Input code often calls gameplay behaviour directly.

For a tactical robot, keys might immediately:

- Move the robot
- Rotate the robot
- Activate a tool

That is simple until the game needs:

- Undo
- Redo
- Command history
- Replay
- Input remapping
- Recording
- Deferred execution

Direct calls do not preserve the request as an object, so there is nothing to store, reverse or replay.

## Naive Solution

A tightly coupled input controller might do this:

```text
W -> robot.MoveForward()
S -> robot.MoveBackward()
A -> robot.TurnLeft()
D -> robot.TurnRight()
F -> beacon.Activate()
```

Undo then requires custom state tracking for every action.

Replay requires another duplicated representation of the same operations.

Input, domain behaviour, history and presentation become mixed together.

## Pattern Solution

The Command pattern represents a request as an object.

This module uses:

- `ICommand`
- `MoveForwardCommand`
- `MoveBackwardCommand`
- `TurnLeftCommand`
- `TurnRightCommand`
- `ActivateToolCommand`
- `CommandInvoker`

Each command knows how to execute and undo one request.

`CommandInvoker` stores successful commands and manages undo and redo history.

## Demo

Run:

`Unity Design Patterns > Build Demos > 07 - Command Pattern`

The builder creates:

`Assets/_Project/Demos/Scenes/P07_Command/CommandDemo.unity`

### Controls

- `W` — Move forward
- `S` — Move backward
- `A` — Turn left
- `D` — Turn right
- `F` — Activate the tool beacon when standing on cell `(3, 5)`
- `Z` — Undo
- `Y` — Redo
- `P` — Replay command history
- `C` — Clear command history
- `R` — Reset demo
- `Esc` — Cancel replay

### Behaviour

Successful commands are stored in history.

The yellow line visualizes the recorded command trace.

Undo reverses the most recent successful command.

Redo executes the most recently undone command again.

Replay resets the robot to the initial pose and executes the recorded command objects in order.

During replay:

- Manual commands are blocked.
- The camera moves to a replay view.
- Robot movement and rotation are animated.
- Commands execute sequentially.
- `Esc` cancels replay.
- Cancellation restores the pre-replay domain state.

## Structure

Pure C#:

```text
CommandInvoker
├── ExecuteCommand
├── Undo
├── Redo
├── SnapshotHistory
└── ClearHistory

             |
             v

          ICommand
      /      |       \
   Move     Turn     Tool
 Commands Commands  Command

             |
             v

RobotSimulation + ToolSimulation
```

Unity presentation:

```text
CommandDemoController
├── creates pure C# domain
├── maps Input System keys to commands
├── synchronizes presenters
└── starts replay

CommandRobotPresenter
├── grid-to-world mapping
└── UniTask animation

CommandReplayRunner
├── UniTask sequencing
├── CancellationToken
├── replay camera
└── cancellation restore

CommandGridVisualizer
└── MaterialPropertyBlock highlight

CommandPathRenderer
└── LineRenderer history

CommandToolPresenter
├── Light
└── ParticleSystem

CommandAudioFeedback
├── AudioSource
└── procedural AudioClips
```

## How It Works

### 1. A request becomes an object

Pressing `W` does not directly modify a Transform.

The controller creates:

`MoveForwardCommand`

and sends it to:

`CommandInvoker.ExecuteCommand`.

### 2. Commands operate on pure domain state

Movement and turning modify `RobotSimulation`.

Tool activation modifies `ToolSimulation`.

The command classes do not reference:

- GameObject
- Transform
- Camera
- AudioSource
- ParticleSystem
- Unity input

### 3. Successful commands are recorded

Commands return `false` when an expected runtime condition prevents execution.

Examples:

- Moving outside the grid
- Activating the beacon from the wrong cell

Failed expected operations are not added to history.

### 4. Undo calls the inverse operation

Each successful command stores enough prior state to restore its receiver.

Undo:

1. Removes the command from history.
2. Calls `Undo`.
3. Places the command on the redo stack.

### 5. Redo executes the command again

Redo calls the same command object's `Execute` method.

A new successful command after Undo clears the redo stack.

### 6. Replay uses the recorded commands

The invoker provides a defensive history snapshot.

Replay does not invent another instruction format.

It executes the recorded command objects in order from the initial robot state.

### 7. Presentation follows domain state

After command execution, Unity presenters read the pure domain model.

The Transform does not act as the source of truth.

This keeps Command logic testable and separates gameplay state from presentation.

## Pure C# Logic

These types have no Unity dependency:

- `GridDirection`
- `RobotPose`
- `RobotSimulation`
- `ToolSimulation`
- `ICommand`
- `MoveForwardCommand`
- `MoveBackwardCommand`
- `TurnLeftCommand`
- `TurnRightCommand`
- `ActivateToolCommand`
- `CommandInvoker`

Undo, redo, grid boundaries, tool requirements and command ordering are covered with EditMode tests.

## Production Library — UniTask

This module is the first pattern demo that uses an external production-oriented Unity library.

Version:

`UniTask 2.5.11`

The dependency is pinned in `Packages/manifest.json`.

UniTask is used only in the Unity presentation/replay layer.

It is not required by the core Command implementation.

### Why UniTask is used here

Replay is naturally asynchronous:

```text
move
wait
turn
wait
move
wait
tool
```

The demo also needs:

- Frame-by-frame robot animation
- Camera transitions
- Cancellation
- Cancellation on GameObject destruction
- Sequential asynchronous composition

`CommandReplayRunner` uses UniTask and `CancellationToken` for this production-oriented behaviour.

The Command pattern itself remains understandable and testable without UniTask.

## Unity Feature Coverage

This demo intentionally changes genre and presentation from previous modules.

It introduces or emphasizes:

- Procedural tactical grid
- `MaterialPropertyBlock` cell highlighting
- `LineRenderer` command history visualization
- Camera replay/cinematic movement
- `AudioSource`
- Runtime-generated `AudioClip` tones
- `ParticleSystem` tool feedback
- `Light` beacon state
- Input System
- UniTask asynchronous sequencing
- `CancellationToken`
- Runtime presentation synchronization

No third-party art or audio assets are required.

## Error Handling

### RobotSimulation

Rejects:

- Non-positive grid dimensions
- Initial poses outside the grid
- Explicit poses outside the grid

Moving beyond a grid boundary is an expected runtime condition and returns `false`.

### Commands

Commands reject null receivers.

`ActivateToolCommand` validates its required grid cell.

Trying to activate the tool from the wrong cell is expected and returns `false`.

### CommandInvoker

Rejects null commands.

Empty Undo and Redo return `false`.

Failed commands are not stored in history.

### Replay

Replay rejects null command arrays.

An empty history does not start replay.

Replay cancellation is expected behaviour and does not log an error.

Unexpected replay inconsistencies log a contextual error.

### Unity configuration

Missing required replay or demo dependencies log contextual errors and disable the affected component.

## Tests

### EditMode

Tests verify:

- Valid robot construction
- Invalid grid dimensions
- Initial pose validation
- Move Forward execute and undo
- Move Backward execute and undo
- Boundary movement failure
- Turn Left execute and undo
- Turn Right execute and undo
- Tool execute and undo
- Tool wrong-cell failure
- Tool cell validation
- Successful history recording
- Failed commands not recorded
- Undo stack behaviour
- Redo behaviour
- New command clears redo
- Empty Undo and Redo
- Null command validation
- Replay snapshot ordering
- History clearing

### PlayMode

Tests verify:

- Robot pose maps to Transform
- Grid cell highlight
- Path rendering
- Tool light and particles
- Execute, Undo and Redo presentation integration
- Command path updates
- Replay executes recorded commands in order
- Manual input/API execution is blocked during replay
- Replay cancellation restores the pre-replay pose
- Camera enters and exits replay mode
- Missing replay camera logs an error and disables the runner
- Missing demo dependencies log an error and disable the controller

## Command vs Strategy

Strategy chooses which algorithm should perform an operation.

Command represents a request as an object.

Strategy example:

```text
Weapon.Fire
├── Precision
├── Spread
└── Burst
```

Command example:

```text
Execute
├── MoveForwardCommand
├── TurnRightCommand
└── ActivateToolCommand
```

The key benefit of Command is that the request itself can be:

- Stored
- Undone
- Redone
- Queued
- Replayed

## When to Use

Command is useful when:

- Actions need Undo or Redo.
- Input should be decoupled from receivers.
- Actions need recording or replay.
- Requests need queuing or scheduling.
- Input remapping should create the same gameplay requests.
- Network or replay systems need serializable request concepts.

Common Unity examples include:

- Tactical games
- Turn-based games
- Editors
- Level-building tools
- Replays
- Input abstraction
- Ability queues
- Macro systems

## When Not to Use

Avoid Command when:

- A direct call is clearer and no request lifetime is needed.
- Undo, history, replay or queuing provide no value.
- Creating many tiny command objects adds complexity without benefit.

Do not turn every method call into a command.

## Related Patterns

- Strategy
- State
- Event Queue
- Memento
- Prototype
- Dependency Injection
