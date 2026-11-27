# Designing a course module

A module starts with a question the learner can answer by changing an input and observing a result. Use its catalog entry for the demonstration, target platform and acceptance criterion. The episode brief selects the single behavior to build in this recording. [Module catalog](MasterRoadmap.md#catalog) · [Episode workflow](Codex/EPISODE-WORKFLOW.md)

## Start with the behavior

For CS01-E01 the question is whether changing the quantity on a copied inventory item also changes the original. A struct with a numeric quantity and a test that reads both quantities are enough to exercise the behavior. CS01-E02 uses a class so the learner can observe two references to one instance. CS01 as a whole has a 2D Web demonstration and a separate player verification target. [C# foundations](MasterRoadmap.md#subject-14)

Keep rules that can run independently of Unity in ordinary C#. Pass the inputs into the operation and make its result inspectable. Add time, random or storage dependencies at the point where a lesson actually needs them.

## Place the code where its dependencies belong

| Responsibility | What belongs there |
|---|---|
| Domain | The state and rules the lesson teaches, including boundary conditions. |
| Unity presentation | Input, scene references, visuals and lifecycle. A presenter sends the user's action to the domain and displays the resulting state. |
| Editor tooling | Authoring, inspectors and validation that run in the Editor. Keep those references out of the player. |
| Tests | Assertions about the subject's public behavior. Select EditMode, PlayMode and target checks according to what the lesson claims. |

Introduce folders and assembly definitions as these boundaries become necessary. Name each module with its stable catalog ID and follow the course namespace and dependency rules. [Engineering standards](EngineeringStandards.md) · [Test guidance](Testing.md)

## Keep the example teachable

The brief identifies the starting files, any technical prerequisites and the result a learner should see. A module can build on a checkpoint from an earlier episode. An integration project records which modules it combines. At handoff, explain which objects own the changing state and where the reviewer can reproduce the result. [Technical prerequisites](Episodes/Prerequisites.md) · [Delivery plan](DeliveryPlan.md)
