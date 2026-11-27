# UniTask in the P07 Command demo

## Package identity

The project consumes the MIT-licensed `com.cysharp.unitask` as a Git dependency. The manifest pins tag `2.5.11` and the lockfile records commit `2e993ff18f28c931602a07292df0b0804eebef99`. [Project manifest](../../Packages/manifest.json) · [Package lock](../../Packages/packages-lock.json)

## Following the historical implementation

The command model executes and undoes moves in pure C#. The Unity presentation layer uses UniTask to schedule the visible replay across frames. [Historical P07 example](../Patterns/07-Command.md)

- `CommandReplayRunner` sequences the recorded moves and camera transitions. Destroying the runner cancels the replay's token. [Replay runner](../../Assets/_Project/Runtime/Patterns/P07_Command/CommandReplayRunner.cs)
- `CommandRobotPresenter` animates the robot between poses. Its animation takes a cancellation token so it can stop alongside the replay. [Robot presenter](../../Assets/_Project/Runtime/Patterns/P07_Command/CommandRobotPresenter.cs)

## T07 course objective

T07 applies UniTask to loading a mission. Its catalog target is a 3D desktop adventure demo that cancels the operation on scene unload and observes exceptions. When that module is delivered, record its own test results and platform evidence. [Technology catalog](../MasterRoadmap.md#subject-06) · [Module status](../ModuleStatus.md)
