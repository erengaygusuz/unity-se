# CF-E04 — Arithmetic Operators

| Lesson | Section | Target | Exercise |
|---|---|---|---|
| 009 / 536 | 02 — C# Programming Fundamentals · 04 / 20 | Unity Editor | 10–15 minutes |

**Learning objective.** Predict and verify how grouping the same three integers changes the damage dealt to two identical targets.

**Prerequisites.** Complete [CF-E03 — Basic Data Types](CF-E03.md). Use Unity **6000.3.31f1**, the Built-In Render Pipeline, a C# editor, Git and Git LFS. The scene and its materials are included.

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


## Predict before pressing Play

Open [ArithmeticOperatorsDemo.unity](../../../Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E04_ArithmeticOperators/ArithmeticOperatorsDemo.unity) in the **Project** window. In the **Hierarchy**, select **Launch** and open [DamageExample.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E04_ArithmeticOperators/DamageExample.cs) from the Inspector. Read the body of `Start()`.

```csharp
int attack = 8;
int multiplier = 2;
int armor = 3;

int damageA = attack * multiplier - armor;
int damageB = (attack - armor) * multiplier;

Debug.Log(damageA);
Debug.Log(damageB);

targetA.AddForce(Vector3.right * damageA, ForceMode.Impulse);
targetB.AddForce(Vector3.right * damageB, ForceMode.Impulse);
```

Write down the two damage values. In which expression does the multiplier also affect armor? Predict which target will slide farther.

## Launch the targets

1. Set the **Game** view to 16:9. Find A in the upper lane and B in the lower lane. Both centers start at the red zero line.
2. Select **Target A** and **Target B** together. In the Inspector, check that both have a **Rigidbody** with **Mass** set to 2. On **Launch**, check that the two fields reference the corresponding bodies.
3. Open **Window → General → Console**, enable log messages, turn off **Collapse** and click **Clear**. Keep the **Game** view visible.
4. Enter **Play Mode**. Both targets launch immediately. Watch their centers move past the same scale. Which one reaches the 6 mark first? Which one stops farther to the right?
5. Read the two Console messages in order. Stop Play Mode to return both targets to the start. Clear the Console and enter Play Mode again to repeat the experiment.

Expected output once per run, A followed by B

```text
13
10
```

A passes 6 first and comes to rest beyond 12. B stops between 6 and 8. The numbers on the ice measure **distance**. Read the exact **damage** values in the Console.

Unity runs `Start()` once when the example begins. Each `Debug.Log` prints a result. Each `AddForce` uses that same result to give the corresponding target one push to the right. Both targets have the same mass, collider and contact material, so the larger impulse sends A farther. Friction slows both down. The exact stopping positions can vary slightly.

## Work through the arithmetic

| | A · Multiply first | B · Subtract first |
|---|---|---|
| Expression | `attack * multiplier - armor` | `(attack - armor) * multiplier` |
| Substitute | `8 * 2 - 3` | `(8 - 3) * 2` |
| First operation | `8 * 2` gives 16 | `8 - 3` gives 5 |
| Damage | `16 - 3` gives **13** | `5 * 2` gives **10** |

In A the armor reduces the doubled attack by 3. In B the armor reduces the attack before it is doubled, so its effect is doubled too. That accounts for the 3-point difference.

**Precedence** determines which operators bind more tightly. Multiplication, division and remainder bind more tightly than addition and subtraction. **Parentheses** group the subtraction in B. **Associativity** resolves a tie. For the binary arithmetic operators in this lesson, equal precedence groups from left to right.

- `8 - 3 * 2` means `8 - (3 * 2)` and gives 2.
- `12 / 3 * 2` means `(12 / 3) * 2` and gives 8. Writing `12 / (3 * 2)` gives 2.
- `10 - 3 - 2` means `(10 - 3) - 2` and gives 5.

Grouping and operand evaluation are different questions. C# reads the operands of these expressions from left to right. The groupings above tell you which values to combine.

## Try one change

Stop Play Mode. Change only `int multiplier = 2;` to `int multiplier = 1;`. Predict the two damage values and where the targets will stop relative to each other. Save the script, wait for compilation, clear the Console and enter Play Mode.

<details>
<summary>Check your prediction</summary>

A gives `8 * 1 - 3 = 5`. B gives `(8 - 3) * 1 = 5`. You should see two entries of 5 with **Collapse** off. Both targets receive equal impulses and stop side by side.

</details>

Stop Play Mode and restore `int multiplier = 2;`. Save and wait for compilation before running the tests.

**Practical checkpoint.** Show the original two messages and the final positions. Explain which calculation doubles the effect of armor and why that target stops sooner.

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

For example, try calculating the speed change from the impulse and mass on paper. `13 / 2` gives 6, while `13 / 2f` gives 6.5. Unity applies the impulse to the Rigidbody for you.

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

All seven examples should pass. To check the complete project at this checkpoint, run **Run All** in **EditMode** and then in **PlayMode**. Expect 15 and 10 passing tests respectively, including earlier lessons. The suite loads the scene more than once. To observe the two-message result, run the lesson manually once with a clear Console.

## Files and scene

| Resource | Role |
|---|---|
| [ArithmeticOperatorsDemo.unity](../../../Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E04_ArithmeticOperators/ArithmeticOperatorsDemo.unity) | Ice rink, two targets, camera and lighting |
| [DamageExample.cs](../../../Assets/_Project/Runtime/CSharpFundamentals/CF-E04_ArithmeticOperators/DamageExample.cs) | Check the two references, calculate, print and apply each result |
| [IceFriction.asset](../../../Assets/_Project/Demos/Materials/CSharpFundamentals/CF-E04_ArithmeticOperators/IceFriction.asset) | Shared physics material for both targets and the rink |
| [ArithmeticOperatorsExamples.cs](../../../Assets/_Project/Tests/EditMode/ArithmeticOperatorsExamples.cs) | Seven runnable arithmetic examples |
| [ArithmeticOperatorsSceneTests.cs](../../../Assets/_Project/Tests/EditMode/ArithmeticOperatorsSceneTests.cs) | Saved references and matching target settings |
| [ArithmeticOperatorsTests.cs](../../../Assets/_Project/Tests/PlayMode/ArithmeticOperatorsTests.cs) | Console output, individual impulses, motion and stopping positions |

**Optional Inspector check.** Select a target and inspect its **Box Collider** and **Rigidbody**. Each target has a mass of 2 kg. An impulse of 13 N·s changes the speed of a stationary body by 6.5 m/s along the push, and 10 N·s gives 5 m/s. These values describe the impulse alone. Surface contact can slow the targets from the first physics step.

## Common mistakes

| Symptom | Check |
|---|---|
| Both predictions are 10 | In A, multiply before subtracting. |
| The final positions differ from 13 and 10 | Read the damage in the Console. The scale shows how far the targets slid. |
| You missed the launch | Stop, bring the Game view to the front and press Play again. |
| The Console reports a missing or duplicate target | On Launch, assign Target A and Target B to their respective fields. |
| Only one 5 appears in the exercise | Turn off Collapse to see both identical entries. |
| You expected 1 for `-7 % 3` | The dividend is negative. The remainder is −1. |
| The variable changed but the received value looks old | Check whether you used the postfix form. |
| The original tests fail after the exercise | Restore the multiplier to 2 and let the script recompile. |

## Self-check

1. Why does the multiplier affect the armor deduction only in B?
2. What result do you expect from `12 / 3 * 2`? Which parentheses would produce 2?
3. Why does assigning `7 / 2` to a `float` still give 3?
4. Why is it important to keep the two masses equal for this experiment?

**Summary.** With the same three inputs, changing the grouping produces 13 or 10 damage. The Console gives you the exact numbers. The two launches show how the difference affects the game.

## Official references

- Microsoft Learn — [Arithmetic operators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/arithmetic-operators) and [precedence, associativity and operand evaluation](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/)
- Unity 6.3 — [MonoBehaviour.Start](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/MonoBehaviour.Start.html) and [Debug.Log](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Debug.Log.html)
- Unity 6.3 — [Rigidbody.AddForce](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Rigidbody.AddForce.html) and [ForceMode.Impulse](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/ForceMode.Impulse.html)

Next lesson — [CF-E05 — If / Else](../../MasterRoadmap.md#section-02).
