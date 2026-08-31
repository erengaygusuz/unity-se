# UniTask

## Version

`2.5.11`

## Package

Package id:

`com.cysharp.unitask`

The project pins UniTask to the `2.5.11` Git tag in `Packages/manifest.json`.

## License

UniTask is distributed under the MIT License.

The package is consumed as a project dependency and is not copied into this repository as project source code.

## Why It Is Included

UniTask provides production-oriented asynchronous programming integrated with the Unity PlayerLoop.

The first module using it is:

`07 — Command Pattern`

The Command demo uses UniTask for:

- Sequential replay execution
- Frame-based presentation animation
- Replay camera transitions
- Cancellation
- Cancellation tied to GameObject lifetime

## Architectural Rule

Core design-pattern logic must not depend on UniTask merely because the package exists.

In `07 — Command`, the Command implementation is pure C#.

UniTask appears only in the Unity replay and presentation layer.

Later modules may use UniTask only when asynchronous Unity behaviour materially improves the educational example.
