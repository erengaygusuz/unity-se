# CF-E04 — Arithmetic Operators

| Lesson | Section | Target | Exercise |
|---|---|---|---|
| 009 / 536 | 02 — C# Programming Fundamentals · 04 / 20 | Unity Editor | 10–15 minutes |

**Learning objective.** Predict and verify how grouping the same three integers changes the damage dealt to two identical targets.

**Prerequisites.** Complete [CF-E03 — Basic Data Types](CF-E03.md). Use Unity **6000.3.31f1**, the Built-In Render Pipeline, a C# editor, Git and Git LFS. This checkpoint includes the scene, art and sound.

## Get the lesson

Save your work and close Unity before switching branches. In a POSIX terminal at the repository root, check the working tree and Git LFS.

```sh
git status --short --branch
git lfs version
```

Stop if Git LFS is missing or if the working tree has changes. Preserve your work and use a clean checkout with Git LFS configured. The following fetch works even in a single-branch clone.

```sh
git fetch origin refs/heads/CF-E04:refs/remotes/origin/CF-E04 &&
if git show-ref --verify --quiet refs/heads/CF-E04; then
    git switch CF-E04
else
    git switch --no-track -c CF-E04 origin/CF-E04
fi &&
git merge --ff-only origin/CF-E04 &&
git rev-parse HEAD origin/CF-E04
```

Stop on any error or if the two commit IDs differ. Download the lesson files before opening Unity.

```sh
git lfs pull origin &&
git lfs ls-files &&
git status --short --branch
```

Check that each LFS object has a `*` beside its ID and that the working tree is clean. Open the project and wait for import and compilation.

## Predict the damage before pressing Play

Open `ArithmeticOperatorsDemo` from the **Project** window. Select **DamageLesson** in the Hierarchy and open [DamageExample.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E04_ArithmeticOperators/DamageExample.cs) from the Inspector. Read the following statements inside `Start()`.

```csharp
int attack = 8;
int multiplier = 2;
int armor = 3;

int damageA = attack * multiplier - armor;
int damageB = (attack - armor) * multiplier;

Debug.Log(damageA);
Debug.Log(damageB);

presenter.Prepare(attack, multiplier, armor, damageA, damageB);
```

Write down two predictions. Which calculation subtracts the armor before multiplication? Does the multiplier also affect the amount removed by armor? Both targets start with 20 health points (HP). Neither calculation changes the three input variables.

## Run the comparison

1. Set the **Game** view to 16:9. Use 1920 × 1080 to match the recording.
2. Open **Window → General → Console**. Enable normal log messages, turn off **Collapse** and click **Clear**.
3. Enter **Play Mode**. Look at the two Console entries first. The matching targets show `?` for damage and two full bars.
4. Press **Compare**. Read the damage and remaining HP for each target. Listen for one impact.
5. Press **Replay**. Both bars return to full and the damage values are hidden again. The reset is silent.
6. Press **Compare** again. Check that the results repeat and there are still only two lesson messages. Stop Play Mode.

Expected Console messages, in order, once per start of the scene

```text
13
10
```

| Action | Target A damage | A remaining HP | Target B damage | B remaining HP | Available control |
|---|---:|---:|---:|---:|---|
| Play | ? | 20 / 20 | ? | 20 / 20 | Compare |
| Compare | 13 | 7 / 20 | 10 | 10 / 20 | Replay |
| Replay | ? | 20 / 20 | ? | 20 / 20 | Compare |

**Why does the Console already contain the answers?** Unity calls `Start()` when the enabled example begins running. The script calculates both values, then logs A followed by B. The last line hands both results and the shared inputs to [DamagePresenter.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E04_ArithmeticOperators/DamagePresenter.cs). The **Compare** button reveals those saved results. **Replay** resets the view. Neither button runs `Start()` or adds another log message. Stop and re-enter Play Mode to run the code again.

## Work through the arithmetic

| | A · Multiply first | B · Subtract first |
|---|---|---|
| Expression | `attack * multiplier - armor` | `(attack - armor) * multiplier` |
| Substitute | `8 * 2 - 3` | `(8 - 3) * 2` |
| First operation | `8 * 2` gives 16 | `8 - 3` gives 5 |
| Damage | `16 - 3` gives **13** | `5 * 2` gives **10** |
| Remaining HP | `20 - 13` gives **7** | `20 - 10` gives **10** |
| Fraction of the full bar | `7 / 20f` gives 35% | `10 / 20f` gives 50% |

In A the armor reduces the doubled attack by 3. In B the armor reduces the attack before it is doubled, so its effect is doubled too. That accounts for the 3-point difference. Each target loses health from its own full bar.

**Precedence** determines which operators bind more tightly. Multiplication, division and remainder bind more tightly than addition and subtraction. **Parentheses** group the subtraction in B. **Associativity** resolves a tie. For the binary arithmetic operators in this lesson, equal precedence groups from left to right.

- `8 - 3 * 2` means `8 - (3 * 2)` and gives 2.
- `12 / 3 * 2` means `(12 / 3) * 2` and gives 8. Writing `12 / (3 * 2)` gives 2.
- `10 - 3 - 2` means `(10 - 3) - 2` and gives 5.

Grouping and operand evaluation are different questions. C# reads the operands of these expressions from left to right. The groupings above tell you which values to combine.

## Try one change

With Play Mode stopped, change only `armor` to `2`. Keep the attack and multiplier at 8 and 2. Predict both messages and both remaining HP values, save the file, wait for compilation, clear the Console and play again.

<details>
<summary>Check your prediction</summary>

A gives `8 * 2 - 2 = 14` damage, leaving 6 HP. B gives `(8 - 2) * 2 = 12` damage, leaving 8 HP. Both start at 20. Replay restores 20 HP on each target.

</details>

Stop Play Mode and restore `int armor = 3;` before testing. Use nonnegative damage results for this demonstration. The display caps lost HP at 20 and rejects negative damage. It does not simulate combat.

**Practical checkpoint.** With the original values restored, show the two entries and the two bars. Explain which calculation doubles the effect of armor. The following material is for reference and practice.

## Arithmetic reference

The [runnable EditMode examples](../../../Assets/_Project/Tests/EditMode/ArithmeticOperatorsExamples.cs) keep these extra cases separate from the scene. Each row below starts with its own values.

| Operator | Numeric operation | Example | Result |
|---|---|---|---|
| `+` | Add | `8 + 2` | 10 |
| `-` | Subtract | `8 - 3` | 5 |
| `*` | Multiply | `8 * 2` | 16 |
| `/` | Divide | `7 / 2` | 3 with two integers |
| `%` | Find the remainder | `7 % 3` | 1 |
| `++` | Increase a variable by one | `int value = 3; value++;` | `value` becomes 4 |
| `--` | Decrease a variable by one | `int value = 3; value--;` | `value` becomes 2 |

### Division and remainder

The types **at the point of division** determine the calculation. With integers, division truncates toward zero. Both `7 / 2` and `-7 / 2` lose the fractional part, giving 3 and −3. In `float result = 7 / 2;` the integer division has already produced 3 when the conversion to `float` happens. Use `7 / 2f` to get 3.5.

This matters for the two health bars. `7 / 20` gives zero. Dividing a `float` value by 20 gives the fraction you want. The presenter converts the remaining health to `float` before division and uses that fraction of the bar's width.

For integers, `%` returns what remains after division. Picture seven tokens shared in groups of three. Two groups use six tokens, leaving one. A nonzero remainder has the sign of the dividend, the number on the left.

| Expression | Result |
|---|---:|
| `7 % 3` | 1 |
| `-7 % 3` | −1 |
| `7 % -3` | 1 |
| `-7 % -3` | −1 |
| `6 % 3` | 0 |

### What if the divisor is zero?

A constant integer expression such as `7 / 0` is a compile-time error. The test uses a local variable holding zero to check runtime behavior.

| Operands | What happens at run time |
|---|---|
| `int` or `decimal` with zero as the divisor | Division or remainder throws `DivideByZeroException`. |
| `float` or `double`, nonzero finite number divided by positive zero | Positive or negative infinity, depending on the numerator. |
| Floating-point zero divided by zero | `NaN`, short for “not a number”. |
| Floating-point remainder with a zero divisor | `NaN`. |

The test uses `Assert.Throws` to verify expected exceptions and `float.IsNaN` to check invalid floating-point results. No exception needs to escape into the demo.

### Prefix and postfix

Both forms change the variable by one. The difference is the value you receive from the expression. Follow these four lines **in sequence**, starting with `int value = 3;`.

| Statement | Value received | Value stored afterward |
|---|---|---|
| `int a = value++;` | `a` gets 3 | 4 |
| `int b = ++value;` | `b` gets 5 | 5 |
| `int c = value--;` | `c` gets 5 | 4 |
| `int d = --value;` | `d` gets 3 | 3 |

Postfix returns the original value. Prefix returns the updated value. When the change is all you need, a single statement such as `value++;` makes that intention easy to see.

## Run the examples

With Play Mode stopped, open **Window → General → Test Runner**. Select **EditMode**, find `ArithmeticOperatorsExamples` and run the fixture. Each row is a complete test you can open in your code editor.

| Test | Check |
|---|---|
| `WholeNumbers_AddSubtractAndMultiply` | The first three binary operations |
| `SameInputs_ChangeTheGrouping_ProduceThirteenAndTen` | Both lesson predictions |
| `MixedOperators_UsePrecedenceThenLeftAssociativity` | Mixed and equal precedence |
| `Division_UsesTheTypesOfTheOperands` | Integer truncation and fractional division |
| `Remainder_WhenNonzero_FollowsTheDividendSign` | All sign combinations and exact division |
| `PrefixAndPostfix_ReturnDifferentValues` | The four consecutive updates above |
| `ZeroDivisor_DistinguishesExceptionsInfinityAndNaN` | Integer division and remainder, decimal division and special float results |

All seven examples should pass. To check the complete project at this checkpoint, run **Run All** in **EditMode** and then in **PlayMode**. Expect 15 and 12 passing tests respectively, including earlier lessons. The suite loads the scene more than once. To observe the two-message result, run the lesson manually once with a clear Console.

## Files and scene

| Resource | Role |
|---|---|
| [ArithmeticOperatorsDemo.unity](../../../Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E04_ArithmeticOperators/ArithmeticOperatorsDemo.unity) | The saved training yard, two identical targets and UI |
| [DamageExample.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E04_ArithmeticOperators/DamageExample.cs) | The two formulas in `Start()` |
| [DamagePresenter.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E04_ArithmeticOperators/DamagePresenter.cs) | The shared values, two independent displays and button behavior |
| [ArithmeticOperatorsExamples.cs](../../../Assets/_Project/Tests/EditMode/ArithmeticOperatorsExamples.cs) | Runnable arithmetic reference |
| [ArithmeticOperatorsSceneTests.cs](../../../Assets/_Project/Tests/EditMode/ArithmeticOperatorsSceneTests.cs) | Saved bindings, art, sound, inputs and scripts |
| [ArithmeticOperatorsTests.cs](../../../Assets/_Project/Tests/PlayMode/ArithmeticOperatorsTests.cs) | Console order, alternate inputs, health limits, component lifecycle and Replay |

In the Hierarchy, `DamageLesson` owns the scripts and audio source. `DamageCanvas` contains the shared inputs, buttons and cards. `DummyA` and `DummyB` are separate models. The knight, yard, camera and lights provide the visual setting. `EventSystem` connects the buttons to the existing Input System actions.

The scene uses Kay Lousberg's [KayKit Adventurers](https://kaylousberg.itch.io/kaykit-adventurers) knight and texture ([CC0 notice](../../../Assets/ThirdParty/KayKit/Adventurers/LICENSE.txt)) and the Kenney Future font and two buttons from [Kenney UI Pack](https://kenney-assets.itch.io/ui-pack) ([CC0 notice](../../../Assets/ThirdParty/Kenney/UIPack/License.txt)). The yard and targets use Unity primitives. [WoodImpact.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E04_ArithmeticOperators/WoodImpact.cs) generates a short impact sound once when the presenter loads. The AudioSource clip slot is empty in Edit Mode. The presenter releases the generated clip when destroyed.

## Common mistakes

| Symptom | Check |
|---|---|
| Both damage predictions are 10 | In A, multiply before subtracting. |
| B appears to have negative health | Start B at 20 HP. A's result belongs only to A. |
| A bar is empty when health is positive | Check whether both operands of the division were integers. |
| You expected 1 for `-7 % 3` | The dividend is negative. The remainder is −1. |
| The variable changed but the received value looks old | Check whether you used the postfix form. |
| Compare is inactive | Use Replay to return to the prediction view. Check that the presenter is enabled. |
| The Console has more than two messages | Finish the test run, clear the Console and start the scene once. |
| Art or sound is missing | Stop, verify Git LFS content, wait for import and check that Game view audio is enabled. |

## Self-check

1. Why does the multiplier affect the armor deduction only in B?
2. What result do you expect from `12 / 3 * 2`? Which parentheses would produce 2?
3. Why does assigning `7 / 2` to a `float` still give 3?
4. How many new Console entries should Replay produce?

**Summary.** The same attack, multiplier and armor produce 13 or 10 damage depending on grouping. Predict the first operation, work through it, then verify the result against the Console and each target's remaining HP.

## Official references

- Microsoft Learn — [Arithmetic operators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/arithmetic-operators) and [precedence, associativity and operand evaluation](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/)
- Unity 6.3 — [MonoBehaviour.Start](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/MonoBehaviour.Start.html) and [Debug.Log](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Debug.Log.html)

Next lesson — [CF-E05 — If / Else](../../MasterRoadmap.md#section-02).
