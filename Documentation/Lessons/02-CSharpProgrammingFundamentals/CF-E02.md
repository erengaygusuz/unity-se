# CF-E02 — Variables and Assignment

| Lesson | Section | Target | Exercise |
|---|---|---|---|
| 007 / 536 | 02 — C# Programming Fundamentals · 02 / 20 | Unity Editor | 10–15 minutes |

**Learning objective.** Declare one integer variable named `score`, give it an initial value of `5`, then assign `8` to that same variable. Predict and verify the two Console entries.

**Prerequisites.** Complete [CF-E01 — First C# Example and Console](CF-E01.md). Use Unity **6000.3.31f1**, a C# editor, Git and Git LFS. The lesson includes the scene, art, font and sound.

## Get the lesson

Save your work and close Unity before switching branches. In a POSIX terminal at the repository root, check the working tree and Git LFS.

```sh
git status --short --branch
git lfs version
```

Stop if Git LFS is missing or if the working tree has changes. Preserve your work and use a clean checkout with Git LFS configured. The following fetch works even in a single-branch clone.

```sh
git fetch origin refs/heads/CF-E02:refs/remotes/origin/CF-E02 &&
if git show-ref --verify --quiet refs/heads/CF-E02; then
    git switch CF-E02
else
    git switch --no-track -c CF-E02 origin/CF-E02
fi &&
git merge --ff-only origin/CF-E02 &&
git rev-parse HEAD origin/CF-E02
```

Stop on any error or if the two commit IDs differ. Download the lesson files before opening Unity.

```sh
git lfs pull origin &&
git lfs ls-files &&
git status --short --branch
```

Check that each LFS object has a `*` beside its ID and that the working tree is clean. Open the project and wait for import and compilation.

## Find the example

1. Search the **Project** window for `VariablesAndAssignmentDemo`. Double-click the scene.
2. Select **ScoreLesson** in the **Hierarchy**. Open **Score Example** from its Inspector.
3. Find `Start()`. Read the four lines below first. Leave the two calls to the presenter in the file.

| File | Project path |
|---|---|
| [Demo scene](../../../Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E02_VariablesAndAssignment/VariablesAndAssignmentDemo.unity) | `Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E02_VariablesAndAssignment/VariablesAndAssignmentDemo.unity` |
| [Student example](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E02_VariablesAndAssignment/ScoreExample.cs) | `Assets/_Project/Runtime/CSharpFundamentals/CF-E02_VariablesAndAssignment/ScoreExample.cs` |
| [Display helper](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E02_VariablesAndAssignment/ScorePresenter.cs) | `Assets/_Project/Runtime/CSharpFundamentals/CF-E02_VariablesAndAssignment/ScorePresenter.cs` |

## Read the same variable twice

```csharp
int score = 5;
Debug.Log(score);

score = 8;
Debug.Log(score);
```

- **Declaration.** `int score` introduces the name `score` for an integer. In this example, it holds a whole number.
- **Initialization.** The `= 5` on the first line gives that variable its first value. The first `Debug.Log(score)` reads it.
- **Assignment.** `=` assigns the value on the right to the variable on the left. In `score = 8;`, the same variable now holds `8`. The second log reads the new value. Writing `int` a second time here would try to declare the name again.

Predict the output before you press Play. Will the first Console entry change when the variable receives its new value?

## Run the demonstration

Open **Window → General → Console**. Clear the search and previous entries, enable ordinary logs and turn off **Collapse**. Keep **Game** and **Console** visible together. A 16:9 Game view works well.

1. Press **Play** once. Without touching the button, count the five coins on the left. The display stays at **Score: 5**. Both Console entries are already present, in this order.

   ```text
   5
   8
   ```

2. Click **Show change**. Three more coins appear on the right platform with sparkles. The display reads **Score: 8** and a short cue plays once. Check that there are still only two Console entries.
3. Click **Replay**. The display returns to five coins without playing the cue. Click **Show change** again to revisit the second view.
4. Stop Play Mode. To run the C# statements again, clear the Console and enter Play Mode again.

**Why are both numbers already there?** `Start()` runs both assignments in order during startup. After the first log, `presenter.ShowInitial(score)` shows the first value. After the second, `presenter.SetNext(score)` stores the updated value for later display. The button switches between the recorded values. It never assigns to the local variable or adds Console entries.

## Use the Hierarchy as a map

| GameObject | What to look for |
|---|---|
| `ScoreLesson` | `ScoreExample` runs the lesson. `ScorePresenter` drives the label and coin visibility from the same score. An AudioSource holds the cue. |
| `Coins` | Eight SpriteRenderers on child objects. The last three have sparkle children. |
| `ScoreCanvas` | A Canvas contains the score and one button. Its label switches between **Show change** and **Replay**. |
| `EventSystem` | The Input System UI module uses the project's existing UI actions. |
| `Main Camera` and `Meadow` | An orthographic camera and AudioListener face a static pixel art scene. |

## Small exercise

With Play Mode stopped, replace only `score = 8;` with `score = 7;`. Predict the two numbers and the number of coins on the right. Save, wait for compilation, clear the Console and press Play. You should see `5` then `7`. **Show change** reveals two additional coins. This display has eight slots.

Restore `score = 8;`, save and repeat the original check. Leave Play Mode stopped.

## Common mistakes

| Observation | What to check |
|---|---|
| The name is already declared | Keep `int` only on the first line. |
| The Console prints the word `score` | Use `Debug.Log(score);` without quotation marks around the name. |
| The Console shows 8 while the display still shows 5 | Both logs happen immediately. Click **Show change** to view the second value. |
| The output includes a greeting or old test lines | Open the correct scene and clear the Console before pressing Play. |
| Sprites or audio are missing | Close Unity and check the Git LFS steps above. Reopen after all files are present. |

## Verified result

On 25 December 2026, Unity 6000.3.31f1 passed the full Editor and clean batch mode suites (2 EditMode and 4 PlayMode tests in each). The [scene test](../../../Assets/_Project/Tests/EditMode/VariablesSceneTests.cs) checks saved references. The [PlayMode tests](../../../Assets/_Project/Tests/PlayMode/VariablesAndAssignmentTests.cs) cover the ordered logs, both views, replay and alternative values.

In the saved scene (1920 × 1080 Game view, 1280 × 720 captures), two advances and one replay produced the same five-coin and eight-coin views each time. The Console kept just `5` and `8` with zero warnings or errors. The cue played once per advance and stayed silent on replay.

## Art and sound

Kenney created the following assets and released them under [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The archives came from Kenney’s [Pixel Platformer](https://kenney.nl/assets/pixel-platformer), [UI Pack](https://kenney.nl/assets/ui-pack) and [Interface Sounds](https://kenney.nl/assets/interface-sounds) download pages. The shared root is `Assets/ThirdParty/Kenney/`. The lesson uses only these files from the original packs.

| Pack | Included files relative to the pack folder | License |
|---|---|---|
| [Pixel Platformer 1.2](https://kenney-assets.itch.io/pixel-platformer) · `PixelPlatformer/` | `Tiles/tile_NNNN.png` with IDs `0000`, `0001`, `0002`, `0003`, `0016`, `0124`, `0128`, `0151` (coin), `0158` (sparkle) and `Tiles/Backgrounds/tile_0008.png`, `tile_0009.png` | [License.txt](../../../Assets/ThirdParty/Kenney/PixelPlatformer/License.txt) |
| [UI Pack 2.0](https://kenney-assets.itch.io/ui-pack) · `UIPack/` | `Font/Kenney Future.ttf`, `Grey/button_rectangle_depth_flat.png`, `Yellow/button_rectangle_depth_flat.png`. The two PNGs come from `PNG/<color>/Default/` in the archive. | [License.txt](../../../Assets/ThirdParty/Kenney/UIPack/License.txt) |
| [Interface Sounds 1.0](https://kenney.nl/assets/interface-sounds) · `InterfaceSounds/` | `Audio/confirmation_001.ogg` | [License.txt](../../../Assets/ThirdParty/Kenney/InterfaceSounds/License.txt) |

## Self-check and next lesson

1. Which line introduces the name `score`? Which line changes its value?
2. Why does the first log keep its original number?
3. What changes when you click **Replay**?

**Checkpoint.** Point to one declaration, two values and two matching Console entries. Explain why the visual step can wait even though both logs have already appeared.

**Summary.** You declared and initialized one variable, read it, assigned a new value and read it again.

- Microsoft Learn — [Declaration statements](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/declarations) and [assignment operator](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/assignment-operator)
- Unity 6.3 — [Debug.Log](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Debug.Log.html) and [Console window](https://docs.unity3d.com/6000.3/Documentation/Manual/Console.html)

Next lesson — [CF-E03 — Basic Data Types](../../MasterRoadmap.md#section-02).
