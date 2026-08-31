using System.Collections;
using Fotbiler.UnityDesignPatterns.BuilderPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace Fotbiler.UnityDesignPatterns.Tests.BuilderPattern
{
    public sealed class BuilderPatternPlayModeTests
    {
#if UNITY_EDITOR
        private const string DemoScenePath =
            "Assets/_Project/Demos/Scenes/P12_Builder/BuilderDemo.unity";
#endif

        [UnityTearDown]
        public IEnumerator CleanUp()
        {
#if UNITY_EDITOR
            Scene demoScene =
                SceneManager.GetSceneByPath(DemoScenePath);

            if (demoScene.IsValid() && demoScene.isLoaded)
            {
                AsyncOperation unload =
                    SceneManager.UnloadSceneAsync(demoScene);

                if (unload != null)
                {
                    yield return unload;
                }
            }
#endif

            RobotAssemblyPresenter[] presenters =
                Object.FindObjectsByType<RobotAssemblyPresenter>(
                    FindObjectsSortMode.None);

            foreach (RobotAssemblyPresenter presenter in presenters)
            {
                if (presenter != null)
                {
                    Object.Destroy(presenter.gameObject);
                }
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator Workshop_BuildScout_CreatesConfiguredPresenter()
        {
            RobotAssemblyWorkshop workshop =
                CreateWorkshop(3, out GameObject root);

            yield return null;

            bool built =
                workshop.TryBuild(
                    RobotRecipe.Scout,
                    out RobotAssemblyPresenter presenter);

            Assert.That(built, Is.True);
            Assert.That(presenter, Is.Not.Null);
            Assert.That(presenter.Blueprint.DisplayName, Is.EqualTo("Swift Recon"));
            Assert.That(presenter.transform.childCount, Is.GreaterThanOrEqualTo(4));

            workshop.ClearBuiltRobots();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Workshop_BuildDifferentRecipes_ReturnsDifferentBlueprints()
        {
            RobotAssemblyWorkshop workshop =
                CreateWorkshop(3, out GameObject root);

            yield return null;

            workshop.TryBuild(
                RobotRecipe.Worker,
                out RobotAssemblyPresenter worker);

            workshop.TryBuild(
                RobotRecipe.Guardian,
                out RobotAssemblyPresenter guardian);

            Assert.That(
                worker.Blueprint.Chassis,
                Is.EqualTo(RobotChassis.Utility));

            Assert.That(
                guardian.Blueprint.Chassis,
                Is.EqualTo(RobotChassis.Heavy));

            Assert.That(
                worker.Blueprint.Sensor,
                Is.EqualTo(RobotSensor.None));

            Assert.That(
                guardian.Blueprint.Sensor,
                Is.EqualTo(RobotSensor.Proximity));

            workshop.ClearBuiltRobots();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Workshop_WhenAtCapacity_ReturnsFalseWithoutLogging()
        {
            RobotAssemblyWorkshop workshop =
                CreateWorkshop(1, out GameObject root);

            yield return null;

            bool first =
                workshop.TryBuild(
                    RobotRecipe.Scout,
                    out _);

            bool second =
                workshop.TryBuild(
                    RobotRecipe.Worker,
                    out _);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(workshop.BuiltRobotCount, Is.EqualTo(1));

            workshop.ClearBuiltRobots();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Workshop_WithoutOutputOrigin_LogsErrorAndDisables()
        {
            var root =
                new GameObject("Builder Test Missing Origin");

            RobotAssemblyWorkshop workshop =
                root.AddComponent<RobotAssemblyWorkshop>();

            workshop.Configure(
                null,
                null,
                null,
                null,
                null,
                2);

            LogAssert.Expect(
                LogType.Error,
                "[RobotAssemblyWorkshop] An output origin is required.");

            yield return null;

            Assert.That(workshop.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator DemoScene_LoadsAndBuildsAllRecipes()
        {
            Scene scene =
                EditorSceneManager.LoadSceneInPlayMode(
                    DemoScenePath,
                    new LoadSceneParameters(LoadSceneMode.Additive));

            yield return null;

            RobotAssemblyWorkshop workshop =
                Object.FindFirstObjectByType<RobotAssemblyWorkshop>();

            BuilderDemoControls controls =
                Object.FindFirstObjectByType<BuilderDemoControls>();

            BuilderDemoHud hud =
                Object.FindFirstObjectByType<BuilderDemoHud>();

            Assert.That(scene.IsValid(), Is.True);
            Assert.That(workshop, Is.Not.Null);
            Assert.That(workshop.gameObject.scene, Is.EqualTo(scene));
            Assert.That(workshop.enabled, Is.True);
            Assert.That(controls, Is.Not.Null);
            Assert.That(controls.enabled, Is.True);
            Assert.That(hud, Is.Not.Null);
            Assert.That(hud.enabled, Is.True);

            Assert.That(
                workshop.TryBuild(RobotRecipe.Scout, out _),
                Is.True);

            Assert.That(
                workshop.TryBuild(RobotRecipe.Worker, out _),
                Is.True);

            Assert.That(
                workshop.TryBuild(RobotRecipe.Guardian, out _),
                Is.True);

            Assert.That(workshop.BuiltRobotCount, Is.EqualTo(3));

            workshop.ClearBuiltRobots();
            yield return null;
        }
#endif

        private static RobotAssemblyWorkshop CreateWorkshop(
            int capacity,
            out GameObject root)
        {
            root = new GameObject("Builder Test Workshop");

            var origin =
                new GameObject("Output Origin");

            origin.transform.SetParent(root.transform);

            RobotAssemblyWorkshop workshop =
                root.AddComponent<RobotAssemblyWorkshop>();

            workshop.Configure(
                origin.transform,
                null,
                null,
                null,
                null,
                capacity);

            return workshop;
        }
    }
}
