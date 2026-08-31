using System.Collections;
using Fotbiler.UnityDesignPatterns.PrototypePattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace Fotbiler.UnityDesignPatterns.Tests.PrototypePattern
{
    public sealed class PrototypePatternPlayModeTests
    {
#if UNITY_EDITOR
        private const string DemoScenePath =
            "Assets/_Project/Demos/Scenes/P11_Prototype/PrototypeDemo.unity";
#endif

        [UnityTearDown]
        public IEnumerator CleanUpAfterTest()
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

            PrototypeDronePresenter[] presenters =
                Object.FindObjectsByType<PrototypeDronePresenter>(
                    FindObjectsSortMode.None);

            foreach (PrototypeDronePresenter presenter in presenters)
            {
                if (presenter != null &&
                    presenter.gameObject.scene.IsValid())
                {
                    Object.Destroy(presenter.gameObject);
                }
            }

            PrototypeCloneLab[] labs =
                Object.FindObjectsByType<PrototypeCloneLab>(
                    FindObjectsSortMode.None);

            foreach (PrototypeCloneLab lab in labs)
            {
                if (lab != null &&
                    lab.gameObject.name.StartsWith("Prototype Test"))
                {
                    Object.Destroy(lab.gameObject);
                }
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator Lab_ClonesConfiguredPrototypeWithDeepCopiedModules()
        {
            PrototypeCloneLab lab =
                CreateLab(4, out GameObject root);

            yield return null;

            bool cloned =
                lab.TryClone(
                    PrototypeSource.SwiftScout,
                    out PrototypeDronePresenter presenter);

            Assert.That(cloned, Is.True);
            Assert.That(presenter, Is.Not.Null);
            Assert.That(lab.ActiveCloneCount, Is.EqualTo(1));
            Assert.That(
                presenter.Prototype,
                Is.Not.SameAs(lab.SwiftScoutPrototype));
            Assert.That(
                presenter.Prototype.Modules[0],
                Is.Not.SameAs(lab.SwiftScoutPrototype.Modules[0]));
            Assert.That(presenter.transform.childCount, Is.EqualTo(4));

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator UpgradeLatestClone_DoesNotChangeSourceOrEarlierClone()
        {
            PrototypeCloneLab lab =
                CreateLab(4, out GameObject root);

            yield return null;

            lab.TryClone(
                PrototypeSource.SwiftScout,
                out PrototypeDronePresenter first);

            lab.TryClone(
                PrototypeSource.SwiftScout,
                out PrototypeDronePresenter second);

            bool upgraded = lab.TryUpgradeLatestClone(5);

            Assert.That(upgraded, Is.True);
            Assert.That(first.Prototype.Modules[0].Power, Is.EqualTo(18));
            Assert.That(second.Prototype.Modules[0].Power, Is.EqualTo(23));
            Assert.That(
                lab.SwiftScoutPrototype.Modules[0].Power,
                Is.EqualTo(18));

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Lab_WhenAtCapacity_ReturnsFalseWithoutLogging()
        {
            PrototypeCloneLab lab =
                CreateLab(1, out GameObject root);

            yield return null;

            bool first =
                lab.TryClone(PrototypeSource.SwiftScout, out _);
            bool second =
                lab.TryClone(PrototypeSource.BulwarkGuardian, out _);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(lab.ActiveCloneCount, Is.EqualTo(1));

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ClearClones_RemovesAllRuntimeClones()
        {
            PrototypeCloneLab lab =
                CreateLab(4, out GameObject root);

            yield return null;

            lab.TryClone(PrototypeSource.SwiftScout, out _);
            lab.TryClone(PrototypeSource.BulwarkGuardian, out _);

            lab.ClearClones();
            yield return null;

            Assert.That(lab.ActiveCloneCount, Is.Zero);
            Assert.That(lab.LastClone, Is.Null);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator UpgradeWithoutClone_ReturnsFalse()
        {
            PrototypeCloneLab lab =
                CreateLab(2, out GameObject root);

            yield return null;

            Assert.That(lab.TryUpgradeLatestClone(5), Is.False);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Lab_WithoutPrototypeAssets_LogsErrorAndDisablesItself()
        {
            var root = new GameObject("Prototype Test Invalid Lab");
            var origin = new GameObject("Clone Origin");
            origin.transform.SetParent(root.transform);

            PrototypeCloneLab lab =
                root.AddComponent<PrototypeCloneLab>();

            lab.Configure(
                null,
                null,
                origin.transform,
                null,
                null,
                null,
                2);

            LogAssert.Expect(
                LogType.Error,
                "[PrototypeCloneLab] Both prototype assets are required.");

            yield return null;

            Assert.That(lab.enabled, Is.False);
            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Lab_WithoutCloneOrigin_LogsErrorAndDisablesItself()
        {
            var root = new GameObject("Prototype Test Missing Origin Lab");

            DronePrototypeAsset swift =
                CreateAsset(
                    "Swift Scout",
                    PrototypeFrameStyle.Capsule,
                    0.82f,
                    70,
                    "Pulse Drive",
                    18);

            DronePrototypeAsset bulwark =
                CreateAsset(
                    "Bulwark Guardian",
                    PrototypeFrameStyle.Cube,
                    1.12f,
                    160,
                    "Barrier Core",
                    28);

            PrototypeCloneLab lab =
                root.AddComponent<PrototypeCloneLab>();

            lab.Configure(
                swift,
                bulwark,
                null,
                null,
                null,
                null,
                2);

            LogAssert.Expect(
                LogType.Error,
                "[PrototypeCloneLab] A clone origin is required.");

            yield return null;

            Assert.That(lab.enabled, Is.False);
            Object.Destroy(root);
            Object.Destroy(swift);
            Object.Destroy(bulwark);
            yield return null;
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator DemoScene_LoadsAndClonesBothSavedPrototypes()
        {
            Scene demoScene =
                EditorSceneManager.LoadSceneInPlayMode(
                    DemoScenePath,
                    new LoadSceneParameters(LoadSceneMode.Additive));

            yield return null;

            PrototypeCloneLab lab = null;
            PrototypeCloneLab[] labs =
                Object.FindObjectsByType<PrototypeCloneLab>(
                    FindObjectsSortMode.None);

            foreach (PrototypeCloneLab candidate in labs)
            {
                if (candidate.gameObject.scene == demoScene)
                {
                    lab = candidate;
                    break;
                }
            }

            Assert.That(demoScene.IsValid(), Is.True);
            Assert.That(lab, Is.Not.Null);
            Assert.That(lab.enabled, Is.True);
            Assert.That(
                lab.SwiftScoutPrototype.ModelName,
                Is.EqualTo("Swift Scout"));
            Assert.That(
                lab.BulwarkGuardianPrototype.ModelName,
                Is.EqualTo("Bulwark Guardian"));

            Assert.That(
                lab.TryClone(PrototypeSource.SwiftScout, out _),
                Is.True);
            Assert.That(
                lab.TryClone(PrototypeSource.BulwarkGuardian, out _),
                Is.True);
            Assert.That(lab.ActiveCloneCount, Is.EqualTo(2));

            PrototypeDemoControls controls =
                Object.FindFirstObjectByType<PrototypeDemoControls>();
            PrototypeDemoHud hud =
                Object.FindFirstObjectByType<PrototypeDemoHud>();

            Assert.That(controls, Is.Not.Null);
            Assert.That(controls.gameObject.scene, Is.EqualTo(demoScene));
            Assert.That(controls.enabled, Is.True);
            Assert.That(hud, Is.Not.Null);
            Assert.That(hud.gameObject.scene, Is.EqualTo(demoScene));
            Assert.That(hud.enabled, Is.True);

            lab.ClearClones();
            yield return null;
        }
#endif

        private static PrototypeCloneLab CreateLab(
            int capacity,
            out GameObject root)
        {
            root = new GameObject("Prototype Test Lab");

            var origin = new GameObject("Clone Origin");
            origin.transform.SetParent(root.transform);
            origin.transform.localPosition = Vector3.up;

            DronePrototypeAsset swift =
                CreateAsset(
                    "Swift Scout",
                    PrototypeFrameStyle.Capsule,
                    0.82f,
                    70,
                    "Pulse Drive",
                    18);

            DronePrototypeAsset bulwark =
                CreateAsset(
                    "Bulwark Guardian",
                    PrototypeFrameStyle.Cube,
                    1.12f,
                    160,
                    "Barrier Core",
                    28);

            PrototypeCloneLab lab =
                root.AddComponent<PrototypeCloneLab>();

            lab.Configure(
                swift,
                bulwark,
                origin.transform,
                null,
                null,
                null,
                capacity);

            return lab;
        }

        private static DronePrototypeAsset CreateAsset(
            string modelName,
            PrototypeFrameStyle frameStyle,
            float scale,
            int integrity,
            string moduleName,
            int modulePower)
        {
            DronePrototypeAsset asset =
                ScriptableObject.CreateInstance<DronePrototypeAsset>();

            asset.Configure(
                modelName,
                frameStyle,
                scale,
                integrity,
                new[]
                {
                    new PrototypeModuleConfiguration(
                        moduleName,
                        modulePower),
                    new PrototypeModuleConfiguration(
                        "Secondary Module",
                        10)
                });

            return asset;
        }
    }
}
