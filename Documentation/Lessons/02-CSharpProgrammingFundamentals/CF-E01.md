# CF-E01 — First C# Example and Console

| Lesson | Section | Target | Exercise |
|---|---|---|---|
| 006 / 536 | 02 — C# Programming Fundamentals · 01 / 20 | Unity Editor | 10–15 minutes |

**Learning objective.** Run a C# script in Unity and show that it writes exactly one new `Hello, Unity!` message to the Console on each of two separate Play Mode runs.

**Prerequisites.** Complete the [Preparation baseline](../01-Preparation/M00-E05.md). You need the course checkout, Unity **6000.3.31f1** and a C# editor. No previous C# experience or additional packages are required.

## Get the lesson

If you already have the published `CF-E01` checkout open, go to [Find the script](#find-the-script). Otherwise, save your work and close Unity before switching branches. In a POSIX terminal at the repository root, check your working tree.

```sh
git status --short --branch
```

If you see any changed or untracked files, preserve them and use a clean checkout for this exercise. With a clean checkout, fetch the lesson explicitly. This works even if you cloned only the Preparation branch.

```sh
git fetch origin refs/heads/CF-E01:refs/remotes/origin/CF-E01 &&
if git show-ref --verify --quiet refs/heads/CF-E01; then
    git switch CF-E01
else
    git switch --no-track -c CF-E01 origin/CF-E01
fi &&
git merge --ff-only origin/CF-E01 &&
git rev-parse HEAD origin/CF-E01
```

Stop on any error or if the two commit IDs differ. Open this checkout in Unity Hub and wait for import and compilation to finish.

## Find the script

1. In the **Project** window, search for `FirstExampleDemo`. Double-click the scene. In the **Hierarchy**, look for **Main Camera** and **Greeting**.
2. Select **Greeting**. In the **Inspector**, check that the GameObject and its single **Hello Unity (Script)** component are enabled. The starter scene from Preparation has no greeting.
3. Open `HelloUnity.cs` from the Project window. The script is already attached. Adding a second copy can print a second message.

| File | Path in the Project window |
|---|---|
| [FirstExampleDemo.unity](../../../Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E01_FirstExample/FirstExampleDemo.unity) | `Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E01_FirstExample/FirstExampleDemo.unity` |
| [HelloUnity.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E01_FirstExample/HelloUnity.cs) | `Assets/_Project/Runtime/CSharpFundamentals/CF-E01_FirstExample/HelloUnity.cs` |

## Your first C# example

```csharp
using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.FirstExample
{
    public sealed class HelloUnity : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("Hello, Unity!");
            // Debug.LogError("This is an error message.");
            // Debug.LogWarning("This is a warning message.");
        }
    }
}
```

Start with the line inside `Start`. Read it as “send this message to the Unity Console.”

- `Debug.Log("Hello, Unity!");` writes the text between the quotation marks. The quotes mark the text in the source. The semicolon ends the instruction.
- The two lines beginning with `//` are comments. Leave them commented so `Debug.LogError` and `Debug.LogWarning` produce no extra Console entries.
- `Start` is a name Unity recognizes. Unity calls it once for this enabled component before its first update. Leaving Play Mode and starting the saved scene again gives you a fresh instance in this project.
- `HelloUnity : MonoBehaviour` makes the script usable as a component on a GameObject. The name `HelloUnity` matches the file name.
- `using UnityEngine;` lets the script use Unity names such as `Debug` and `MonoBehaviour`. The namespace groups this example with the course code. Leave the surrounding lines in place.

Predict what you will see if you let the scene run for several seconds.

## Observe two separate runs

Open **Window → General → Console**. Select **Editor** as the log source if needed. Clear the search box, enable the regular log messages and turn **Collapse** off so identical entries remain separate. Check for compiler errors before continuing.

1. **Clear.** With Play Mode stopped, click **Clear** in the Console. Confirm that no greeting is visible.
2. **Play.** Click the Play button in the Editor toolbar. Let the scene run for a few seconds. The camera shows a plain background. The output appears in the Console.
3. **Stop and read.** Click Play again to stop. If the Game view occupied the whole window, return to the Console now. Look for exactly one line with the message below. Select it and find `HelloUnity:Start` and `HelloUnity.cs` in the details when stack traces are enabled.
4. **Repeat.** Click **Clear** again. Verify the greeting is gone, then enter and exit Play Mode a second time. Count the new greetings.

```text
Hello, Unity!
```

| Run | After Clear, before Play | After playing and stopping |
|---|---:|---:|
| 1 | 0 greetings | 1 new greeting |
| 2 | 0 greetings | 1 new greeting |

**Checkpoint.** You should be able to point from a Console entry to the line of C# that produced it. The second clear gives the second run its own starting point. Waiting longer during either run should leave the count at one.

**If you ran the tests first**, the [EditMode smoke test](../../../Assets/_Project/Tests/EditMode/FoundationSmokeTests.cs) prints `Scene 'SampleScene' is available in the AssetDatabase.` after its assertion passes. Clear that test output before playing the demo. The greeting comes from `HelloUnity.Start` in `FirstExampleDemo`.

## Small exercise

With Play Mode stopped, replace only `Hello, Unity!` inside the quotes with `Hello, Console!`. Save the script, return to Unity and wait for compilation. Clear the Console and run the scene. Which message appears now?

Stop Play Mode. Restore `Hello, Unity!` exactly, save, wait for compilation and repeat the two-run check. Keep the original text for the automated test.

## Troubleshooting

| Observation | Next check |
|---|---|
| No greeting | Confirm `FirstExampleDemo` is active, `Greeting` and its component are enabled, and the Console search and log filters allow the message. |
| The Game view fills the screen | Stop Play Mode and reopen the Console. |
| More than one greeting | Turn Collapse off, clear old entries, and check for duplicate objects, components or extra `Debug.Log` lines. |
| The old text appears after editing | Save the correct script, let Unity finish compiling and start a fresh run. |
| Unity reports a compilation error | Open the first error and check the quotation marks, parentheses, semicolon and braces against the example. Clear does not fix compiler errors. |

## Verified result

On 25 December 2026, Unity 6000.3.31f1 loaded the saved demo with one enabled `HelloUnity` component. Two independent Play Mode runs each started with an empty Console and produced one `Hello, Unity!` entry. Both ended with zero Console errors or warnings.

All three tests passed in the Editor and in batch mode (1 EditMode, 2 PlayMode). The [greeting test](../../../Assets/_Project/Tests/PlayMode/HelloUnityTests.cs) checks the component across frames. The separate two-run check above covers the actual saved scene.

## Self-check

1. Which object owns the script, and which line produces the greeting?
2. Why clear the Console before the second run?
3. If you wait longer in Play Mode, how many greetings should you see?

**Summary.** You ran a C# component and traced its single startup message to the Unity Console. Stop Play Mode and clear the Console to reset the demonstration.

## Official references and next lesson

- [Unity 6.3 — MonoBehaviour](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/MonoBehaviour.html) and [Start](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/MonoBehaviour.Start.html)
- [Unity 6.3 — Debug.Log](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Debug.Log.html) and [Console window](https://docs.unity3d.com/6000.3/Documentation/Manual/Console.html)

Next lesson — [CF-E02 — Variables and Assignment](../../MasterRoadmap.md#section-02).
