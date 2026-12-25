# CF-E03 — Basic Data Types

| Lesson | Section | Target | Exercise |
|---|---|---|---|
| 008 / 536 | 02 — C# Programming Fundamentals · 03 / 20 | Unity Editor | 10–15 minutes |

**Learning objective.** Pick a C# type for each of four character values. Change the movement speed from `2.5f` to `2.75f` and check that the lives, name and key status stay the same.

**Prerequisites.** Complete [CF-E02 — Variables and Assignment](CF-E02.md). Use Unity **6000.3.31f1** with the Built-In Render Pipeline, a C# editor, Git and Git LFS. All required character, interface and audio files are included.

## Get the lesson

Save your work and close Unity before switching branches. In a POSIX terminal at the repository root, check the working tree and Git LFS.

```sh
git status --short --branch
git lfs version
```

Stop if Git LFS is missing or if the working tree has changes. Preserve your work and use a clean checkout with Git LFS configured. The following fetch works even in a single-branch clone.

```sh
git fetch origin refs/heads/CF-E03:refs/remotes/origin/CF-E03 &&
if git show-ref --verify --quiet refs/heads/CF-E03; then
    git switch CF-E03
else
    git switch --no-track -c CF-E03 origin/CF-E03
fi &&
git merge --ff-only origin/CF-E03 &&
git rev-parse HEAD origin/CF-E03
```

Stop on any error or if the two commit IDs differ. Download the lesson files before opening Unity.

```sh
git lfs pull origin &&
git lfs ls-files &&
git status --short --branch
```

Check that each LFS object has a `*` beside its ID and that the working tree is clean. Open the project and wait for import and compilation.

## Predict what will change

1. Search for `BasicDataTypesDemo` in the **Project** window and open the scene.
2. Select **CharacterLesson** in the **Hierarchy**. Open **Basic Data Types Example** from the Inspector.
3. Read the following lines in `Start()`. The panel is wired for you. Leave the presenter calls in place.

```csharp
int lives = 3;
float speed = 2.5f;
string characterName = "Arthur";
bool hasKey = false;

presenter.ShowInitial(lives, speed, characterName, hasKey);

speed = 2.75f;
presenter.SetNext(lives, speed, characterName, hasKey);
```

| What do we need to store? | Choice | Why it fits |
|---|---|---|
| A count of remaining lives | `int` | A whole number is enough. This example counts complete lives. |
| A movement speed | `float` | Fractional values are meaningful. The `f` makes the literal a `float`. |
| A character name | `string` | Double quotes enclose the text, including its original case. |
| Whether the character has a key | `bool` | The two possibilities are `true` and `false`. These are unquoted values. |

The first four statements declare four variables. The line `speed = 2.75f;` assigns a new value to the existing `speed`. Can you find a second assignment to any of the other three names?

## Run the two views

Use a 16:9 **Game** view. Clear the Console, then press **Play**. Read the panel before clicking anything.

| Action | Name | Lives | Speed | Has key | Button available |
|---|---|---:|---:|---|---|
| Start Play Mode | Arthur | 3 | 2.5 | false | Show change |
| Click **Show change** | Arthur | 3 | 2.75 | false | Replay |
| Click **Replay** | Arthur | 3 | 2.5 | false | Show change |

Only **Speed** changes among the four character values. Its new value appears in gold and a short sound plays. Replay is silent. Advance once more, then stop Play Mode.

**When does the assignment happen?** Both presenter calls run in the same `Start()`. The first call shows the initial values. The second call stores the updated values. The button lets you compare those two moments at your own pace. Arthur is a stationary model here. The speed is a number on his profile. This scene writes no messages to the Console during normal use.

## Where to look

| File | Location |
|---|---|
| [Scene](../../../Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E03_BasicDataTypes/BasicDataTypesDemo.unity) | `Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E03_BasicDataTypes/BasicDataTypesDemo.unity` |
| [Teaching example](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E03_BasicDataTypes/BasicDataTypesExample.cs) | `Assets/_Project/Runtime/CSharpFundamentals/CF-E03_BasicDataTypes/BasicDataTypesExample.cs` |
| [Display helper](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E03_BasicDataTypes/CharacterInfoPresenter.cs) | `Assets/_Project/Runtime/CSharpFundamentals/CF-E03_BasicDataTypes/CharacterInfoPresenter.cs` |
| [Runnable type examples](../../../Assets/_Project/Tests/EditMode/BuiltInTypesExamples.cs) | `Assets/_Project/Tests/EditMode/BuiltInTypesExamples.cs` |

**Hierarchy.** `CharacterLesson` holds the example, presenter and AudioSource. `CharacterCanvas/Profile` holds the name, three rows and button. `EventSystem` uses the existing UI input map. `Knight`, `Podium`, `StudioLights` and `Main Camera` show the 3D character. The camera also has an AudioListener.

## Small exercise

With Play Mode stopped, change only the second assignment to `speed = 3.25f;`. Save, let Unity compile and run the demo. Predict the panel before you click. You should see speed 2.5, then 3.25. Check all three unchanged values one by one. Replay should show 2.5 again. Stop Play Mode, restore `speed = 2.75f;` and save.

## Common mistakes

| Symptom | Fix |
|---|---|
| The compiler rejects `float speed = 2.5;` | Write `2.5f`. A real literal with a decimal point defaults to `double`. |
| The compiler rejects `2,75f` | Use a period in C# source, even if your regional settings use a comma. |
| The name is rejected | Use `"Arthur"`. Single quotes delimit one `char`, such as `'A'`. |
| The key value is rejected | Use `false`. The quoted value `"false"` is a string. |
| The panel still reads 2.5 | Click **Show change**. If you edited the code, save and enter Play Mode again after compilation. |
| The knight or texture is missing | Stop, check Git LFS with the commands above and let Unity finish importing. |

**Checkpoint.** Explain each type choice, point to the single reassignment and show the three values that stayed the same. This completes the practical exercise. Use the tables below for later lookup.

## Type reference for review

### Whole numbers

A bit has two possible values. Eight bits make a byte. With `b` bits, an unsigned integer can represent 0 through 2ᵇ − 1. A signed integer can represent −2ᵇ⁻¹ through 2ᵇ⁻¹ − 1. Both have the same number of possible values. For example, `byte` and `sbyte` each have 256 possible values. The choice determines which 256 values you get.

| C# type | Signed | Bits | Bytes | Minimum | Maximum |
|---|---|---:|---:|---:|---:|
| `byte` | No | 8 | 1 | 0 | 255 |
| `sbyte` | Yes | 8 | 1 | −128 | 127 |
| `short` | Yes | 16 | 2 | −32,768 | 32,767 |
| `ushort` | No | 16 | 2 | 0 | 65,535 |
| `int` | Yes | 32 | 4 | −2,147,483,648 | 2,147,483,647 |
| `uint` | No | 32 | 4 | 0 | 4,294,967,295 |
| `long` | Yes | 64 | 8 | −9,223,372,036,854,775,808 | 9,223,372,036,854,775,807 |
| `ulong` | No | 64 | 8 | 0 | 18,446,744,073,709,551,615 |
| `nint` | Yes | 32 or 64 | 4 or 8 | Same as `int` or `long` | Same as `int` or `long` |
| `nuint` | No | 32 or 64 | 4 or 8 | 0 | Same as `uint` or `ulong` |

For the last two rows use the first alternative for a 32-bit process and the second for a 64-bit process. The running process determines the width. Check `System.IntPtr.Size` and `System.UIntPtr.Size` for the size in bytes. Use fixed widths when a file format requires them.

The limits describe the storage type. A game can have much tighter rules. An `int` can hold −1 even when the game only allows 0 to 3 lives. Pick a suitable type and decide the game rules separately.

### Fractional numbers

Precision describes how many significant digits survive rounding. Range describes how far the numbers can extend. The minimum below is the most negative finite value. The smallest positive value is a different limit.

| Type | Bits / bytes | Minimum finite | Maximum finite | Smallest positive | Significant digits |
|---|---:|---:|---:|---:|---:|
| `float` | 32 / 4 | ≈ −3.403 × 10³⁸ | ≈ 3.403 × 10³⁸ | ≈ 1.401 × 10⁻⁴⁵ | About 6–9 |
| `double` | 64 / 8 | ≈ −1.798 × 10³⁰⁸ | ≈ 1.798 × 10³⁰⁸ | ≈ 4.941 × 10⁻³²⁴ | About 15–17 |
| `decimal` | 128 / 16 | −79,228,162,514,264,337,593,543,950,335 | 79,228,162,514,264,337,593,543,950,335 | 10⁻²⁸ | 28–29 |

- `float` and `double` store binary fractions. Both can represent 2.5 and 2.75 exactly. They round many other values, including 0.1. Both also have infinities and `NaN` (not a number).
- Look at `16_777_217f` in the example tests. It rounds to the same `float` as `16_777_216f`. The `double` versions are distinct. Large integer identifiers belong in an integer type.
- `decimal` stores decimal fractions with a scale from 0 through 28. It represents `0.10M` exactly and still has finite precision. It has no infinity or `NaN`. Reserve it for calculations that need decimal rounding, such as amounts in a financial tool.

### Read the numeric suffix

A literal is a value written directly in code. The suffix belongs to that literal. Underscores between digits help you read large values. Never use thousands separators in a C# numeric literal.

| Example | Meaning |
|---|---|
| `3` | The first fitting type among `int`, `uint`, `long` and `ulong` for an unsuffixed nonnegative integer literal. Here it is `int`. |
| `4_000_000_000U` | First fitting unsigned type, `uint` or `ulong`. |
| `5_000_000_000L` | First fitting type among `long` and `ulong`. |
| `12_000_000_000UL` | `ulong`. `LU` also works. |
| `2.5f` | `float`. |
| `2.5` or `2.5D` | `double`. |
| `0.10M` | `decimal`. |

Uppercase and lowercase suffixes are valid. Prefer uppercase `L` so it is easy to distinguish from the digit 1. Small integer types can take an integer constant that fits, such as `byte opacity = 255;`. There is no `byte` suffix.

### Truth values, characters, text and general values

| Type | Size or representation | Values and use |
|---|---|---|
| `bool` | `sizeof(bool)` is 1 byte (8 bits) | Exactly `false` and `true`. A yes/no answer has no numeric minimum or maximum. |
| `char` | 2 bytes (16 bits) | One UTF-16 code unit from `'\u0000'` to `'\uFFFF'` (0–65,535). Write `'A'` with single quotes. |
| `string` | A reference to a sequence of UTF-16 code units | Write `"Arthur"` with double quotes. The empty string has length 0. A null reference means there is no string to read. |
| `object` | A general reference that can also hold a boxed value | `object boxed = 3;` stores a boxed `int`. If you know it contains an `int`, `(int)boxed` reads that value. |
| `dynamic` | Uses `object` storage with operations bound at run time | `dynamic label = "Arthur";` allows `label.Length`. A value without that member can fail at run time. |

There is no common numeric range or fixed total payload size for the last three rows. A reference and the data it points to occupy different storage. A field can also have alignment or container overhead.

**Size and length answer different questions.** `sizeof(int)` returns 4 bytes whether the value is 3 or 30,000. `"Arthur".Length` returns 6 code units. Its text therefore uses 12 bytes of UTF-16 payload. The key symbol `"\U0001F511"` looks like one symbol and has length 2 because it uses a surrogate pair. Its UTF-16 payload is 4 bytes. These counts do not measure total heap usage or file size. `sizeof(string)` is invalid.

### What does `var` do?

`var` asks the compiler to infer the local variable's type from its initializer. It requires enough information at declaration. `var speed = 2.5f;` is a `float`, while `var preciseSpeed = 2.5;` is a `double`. Later assignments must fit the inferred type. `var speed;` and `var speed = null;` supply insufficient information. Keep the four explicit types visible in this lesson.

### Choose a type in Unity

Start with the meaning of the value, its limits and the API that consumes it. Use `int` for ordinary counts and `float` for speeds that you will eventually pass to common Unity vector APIs. Use `string` for the full character name and `bool` for the key. Consider `double` for greater precision and `long` for larger whole counts. Use `byte` for a known 0–255 data format, such as a color channel. Native integers are mainly useful with native APIs.

A valid C# local variable and a field Unity can serialize are separate concepts. The four variables in `Start()` are local. Read their results on the panel. Check Unity's serialization rules before choosing Inspector fields. The `dynamic` example runs only in the Editor test assembly. Use explicit types for gameplay and check platform support before relying on run-time binding.

## Run the examples and check your work

Restore the original speed before running tests. Stop Play Mode. Open **Window → General → Test Runner**, select **EditMode**, find [BuiltInTypesExamples](../../../Assets/_Project/Tests/EditMode/BuiltInTypesExamples.cs) and run its four tests. Open that file in your code editor to compare each declaration with the expected result. No extra scene scripts are needed.

| Example | Look for |
|---|---|
| `IntegerExamples_ShowSizesSignsAndSuffixes` | Ten integer declarations, signed values, `byte.MaxValue`, fixed sizes and the process width |
| `FractionalExamples_CompareSignificantDigits` | The large whole number that rounds as a `float`, decimal arithmetic and the sizes of three types |
| `TextAndBooleanExamples_CountUtf16CodeUnits` | `false`, the first letter of Arthur, and the lengths of the name and key symbol |
| `InferenceExamples_DistinguishStaticTypesAndRuntimeBinding` | Inferred `float` and `double`, a boxed integer and a string accessed via `dynamic` |

To verify the complete lesson, use **Run All** in **EditMode**, then **Run All** in **PlayMode**. At this checkpoint expect seven passing tests in each tab. [Scene checks](../../../Assets/_Project/Tests/EditMode/BasicDataTypesSceneTests.cs) inspect the saved references. [Play Mode checks](../../../Assets/_Project/Tests/PlayMode/BasicDataTypesTests.cs) compare all four values across repeated clicks, supply different values to the presenter, and verify that disabling and re-enabling it does not create duplicate actions. Earlier lessons also run, so their normal Console messages may appear during the suite.

## Scene credits

The files below are included under `Assets/ThirdParty/` with their CC0 notices. The studio, materials and scene are under `Assets/_Project/Demos/`.

| Source | Files used | License |
|---|---|---|
| Kay Lousberg · [KayKit Adventurers 1.0](https://kaylousberg.itch.io/kaykit-adventurers) · [source revision](https://github.com/KayKit-Game-Assets/KayKit-Character-Pack-Adventures-1.0/tree/672074b73ba276876a19e8816ecdc5241817ab47) | `KayKit/Adventurers/KnightIdle.fbx` is a static mesh exported from the free `Knight.glb` in its idle pose. It uses the original `knight_texture.png`. | [LICENSE.txt](../../../Assets/ThirdParty/KayKit/Adventurers/LICENSE.txt) |
| Kenney · [UI Pack 2.0](https://kenney-assets.itch.io/ui-pack) | `Kenney/UIPack/Font/Kenney Future.ttf` and `Kenney/UIPack/Yellow/button_rectangle_depth_flat.png` | [License.txt](../../../Assets/ThirdParty/Kenney/UIPack/License.txt) |
| Kenney · [Interface Sounds 1.0](https://kenney.nl/assets/interface-sounds) | `Kenney/InterfaceSounds/Audio/confirmation_001.ogg` | [License.txt](../../../Assets/ThirdParty/Kenney/InterfaceSounds/License.txt) |

## Self-check

1. Which of the four variables could represent half a unit without changing its type?
2. What would change if you wrote `var speed = 2.5;` instead of `var speed = 2.5f;`?
3. If the assignment already ran in `Start()`, why does the first view still show 2.5?
4. Which three values should you compare after pressing **Show change** and **Replay**?

**Summary.** Choose a type that matches what the value means. The example uses a whole count, a fractional speed, text and a yes/no flag. One assignment changes the speed. The two views let you verify exactly what stayed the same.

## Official references

- Microsoft Learn — [Built-in types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/built-in-types), [integers and native sizes](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types) and [floating-point numbers](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types)
- Microsoft Learn — [bool](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool), [char](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/char), [reference types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/reference-types) and [local declarations and var](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/declarations)
- Microsoft Learn — [sizeof](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/sizeof) and [String.Length](https://learn.microsoft.com/en-us/dotnet/api/system.string.length)
- Unity 6.3 — [C# compiler](https://docs.unity3d.com/6000.3/Documentation/Manual/csharp-compiler.html) and [serialization rules](https://docs.unity3d.com/6000.3/Documentation/Manual/script-serialization-rules.html)

Next lesson — [CF-E04 — Arithmetic Operators](../../MasterRoadmap.md#section-02).
