# Verifying a course episode

Start with the behavior stated in the episode brief. Name the input, the action and the observable result. Check the module's catalog entry for any additional evidence required at acceptance. [Episode workflow](Codex/EPISODE-WORKFLOW.md) · [Module catalog](MasterRoadmap.md#catalog)

## Choose the check

| Claim | How to check it |
|---|---|
| A rule produces an outcome for a given input | Use NUnit in EditMode. Exercise normal inputs, relevant boundaries and failure cases. |
| A behavior depends on a frame, lifecycle, physics or a scene | Use a PlayMode test that exercises that interaction. Dispose subscriptions and destroy objects created by the test. |
| A build works on the target | Run that build on the named browser, OS or device and repeat the documented inputs. Record the observed output and Console or player logs. |
| A setup lesson identifies a tool or project file | Run the named command or inspect the file on the episode branch. Save the actual observation and environment. |

For the planned CS01-E01 exercise, copy an inventory struct whose quantity is one, change the copy to three and read both values. The assertions should find one in the original and three in the copy. CS01-E02 repeats the operation with two variables that reference one class instance. Both should then read three. The tests answer different questions even though the inputs are identical. [C# learning sequence](MasterRoadmap.md#learn-level-1)

## Make failures reproducible

Name the scenario and expected outcome in each test. Control time, randomness and external state when they affect the result. Define empty input, repeated calls and invalid values according to the module's contract. For lifecycle behavior, exercise acquisition and release and observe the effect after cleanup. If the component intentionally logs an error, assert the expected log and investigate any additional messages. [Error handling](ErrorHandling.md)

## Record the outcome

In M00-E04, select the EditMode smoke fixture in Test Runner and locate its NUnit assertion. Then select the PlayMode fixture, which creates a GameObject, waits one frame and checks that the object is active. These checks establish that the runners execute tests in their respective modes.

Record the checkout, exact Editor version, commands, process exit codes, fresh XML output and passed, failed and skipped counts. An empty suite means that no test ran. A failed required test or unavailable required environment remains visible in the handoff. [M00 task sequence](../FIRST-TASK.md) · [Toolchain and test commands](Codex/TOOLCHAIN.md)

A later core module reaches acceptance when its tests pass, its catalog and platform criteria are verified, an independent reviewer has reviewed the change and the owner approves. Record the decision and evidence against the completed episode branch. [Platform standards](PlatformDemoStandards.md) · [Module status](ModuleStatus.md)
