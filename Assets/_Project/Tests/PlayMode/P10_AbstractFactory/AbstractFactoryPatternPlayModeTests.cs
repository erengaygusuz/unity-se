using System.Collections;
using Fotbiler.UnityDesignPatterns.AbstractFactoryPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace Fotbiler.UnityDesignPatterns.Tests.AbstractFactoryPattern
{
    public sealed class AbstractFactoryPatternPlayModeTests
    {
#if UNITY_EDITOR
        private const string DemoScenePath =
            "Assets/_Project/Demos/Scenes/P10_AbstractFactory/AbstractFactoryDemo.unity";

        [UnityTearDown]
        public IEnumerator UnloadDemoSceneAfterTest()
        {
            Scene demoScene =
                SceneManager.GetSceneByPath(DemoScenePath);

            if (!demoScene.IsValid() || !demoScene.isLoaded)
            {
                yield break;
            }

            AsyncOperation unloadOperation =
                SceneManager.UnloadSceneAsync(demoScene);

            if (unloadOperation != null)
            {
                yield return unloadOperation;
            }
        }

        [UnityTest]
        public IEnumerator DemoScene_LoadsAndAssemblesBothConfiguredFamilies()
        {
            Scene demoScene =
                EditorSceneManager.LoadSceneInPlayMode(
                    DemoScenePath,
                    new LoadSceneParameters(LoadSceneMode.Additive));

            yield return null;

            Assert.That(demoScene.IsValid(), Is.True);
            Assert.That(demoScene.isLoaded, Is.True);

            AbstractFactoryFamilyStation fantasyStation = null;
            AbstractFactoryFamilyStation sciFiStation = null;
            int stationCount = 0;

            AbstractFactoryFamilyStation[] stations =
                Object.FindObjectsByType<AbstractFactoryFamilyStation>(
                    FindObjectsSortMode.None);

            foreach (AbstractFactoryFamilyStation station in stations)
            {
                if (station.gameObject.scene != demoScene)
                {
                    continue;
                }

                stationCount++;

                if (station.Factory.Theme == CombatKitTheme.Fantasy)
                {
                    fantasyStation = station;
                }
                else if (station.Factory.Theme == CombatKitTheme.SciFi)
                {
                    sciFiStation = station;
                }
            }

            Assert.That(stationCount, Is.EqualTo(2));
            Assert.That(fantasyStation, Is.Not.Null);
            Assert.That(sciFiStation, Is.Not.Null);
            Assert.That(fantasyStation.enabled, Is.True);
            Assert.That(sciFiStation.enabled, Is.True);

            AbstractFactoryDemoControls controls =
                Object.FindFirstObjectByType<AbstractFactoryDemoControls>();

            AbstractFactoryDemoHud hud =
                Object.FindFirstObjectByType<AbstractFactoryDemoHud>();

            Assert.That(controls, Is.Not.Null);
            Assert.That(controls.gameObject.scene, Is.EqualTo(demoScene));
            Assert.That(controls.enabled, Is.True);
            Assert.That(hud, Is.Not.Null);
            Assert.That(hud.gameObject.scene, Is.EqualTo(demoScene));
            Assert.That(hud.enabled, Is.True);

            bool fantasyAssembled =
                fantasyStation.TryAssemble(
                    CombatKitRole.Support,
                    out CombatKitReceipt fantasyReceipt);

            bool sciFiAssembled =
                sciFiStation.TryAssemble(
                    CombatKitRole.Support,
                    out CombatKitReceipt sciFiReceipt);

            Assert.That(fantasyAssembled, Is.True);
            Assert.That(sciFiAssembled, Is.True);
            Assert.That(
                fantasyReceipt.Theme,
                Is.EqualTo(CombatKitTheme.Fantasy));
            Assert.That(
                sciFiReceipt.Theme,
                Is.EqualTo(CombatKitTheme.SciFi));
            Assert.That(
                fantasyStation.TryAssemble(
                    CombatKitRole.Frontline,
                    out _),
                Is.False);
            Assert.That(
                sciFiStation.TryAssemble(
                    CombatKitRole.Frontline,
                    out _),
                Is.False);

            int presenterCount = 0;
            AbstractFactoryKitPresenter[] presenters =
                Object.FindObjectsByType<AbstractFactoryKitPresenter>(
                    FindObjectsSortMode.None);

            foreach (AbstractFactoryKitPresenter presenter in presenters)
            {
                if (presenter.gameObject.scene != demoScene)
                {
                    continue;
                }

                presenterCount++;
                Assert.That(
                    presenter.transform.childCount,
                    Is.EqualTo(3));
            }

            Assert.That(presenterCount, Is.EqualTo(2));

            fantasyStation.ClearActiveKit();
            sciFiStation.ClearActiveKit();
            yield return null;

            AsyncOperation unloadOperation =
                SceneManager.UnloadSceneAsync(demoScene);

            Assert.That(unloadOperation, Is.Not.Null);
            yield return unloadOperation;
        }
#endif

        [UnityTest]
        public IEnumerator Station_WithFantasyFactory_AssemblesThreePartFantasyKit()
        {
            AbstractFactoryFamilyStation station =
                CreateStation(
                    new FantasyCombatKitFactory(),
                    1f,
                    out GameObject root);

            yield return null;

            bool assembled =
                station.TryAssemble(
                    CombatKitRole.Frontline,
                    out CombatKitReceipt receipt);

            Assert.That(assembled, Is.True);
            Assert.That(
                receipt.Theme,
                Is.EqualTo(CombatKitTheme.Fantasy));

            AbstractFactoryKitPresenter presenter =
                Object.FindFirstObjectByType<AbstractFactoryKitPresenter>();

            Assert.That(presenter, Is.Not.Null);
            Assert.That(
                presenter.transform.childCount,
                Is.EqualTo(3));

            Assert.That(
                presenter.transform.Find("Unit - Knight"),
                Is.Not.Null);

            Assert.That(
                presenter.transform.Find("Weapon - Sword"),
                Is.Not.Null);

            Assert.That(
                presenter.transform.Find("Ability - Guard Aura"),
                Is.Not.Null);

            station.ClearActiveKit();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator DifferentFactories_AssembleDifferentProductFamilies()
        {
            AbstractFactoryFamilyStation fantasy =
                CreateStation(
                    new FantasyCombatKitFactory(),
                    1f,
                    out GameObject fantasyRoot);

            AbstractFactoryFamilyStation sciFi =
                CreateStation(
                    new SciFiCombatKitFactory(),
                    1f,
                    out GameObject sciFiRoot);

            yield return null;

            bool fantasyAssembled =
                fantasy.TryAssemble(
                    CombatKitRole.Support,
                    out CombatKitReceipt fantasyReceipt);

            bool sciFiAssembled =
                sciFi.TryAssemble(
                    CombatKitRole.Support,
                    out CombatKitReceipt sciFiReceipt);

            Assert.That(fantasyAssembled, Is.True);
            Assert.That(sciFiAssembled, Is.True);

            Assert.That(
                fantasyReceipt.Theme,
                Is.EqualTo(CombatKitTheme.Fantasy));

            Assert.That(
                sciFiReceipt.Theme,
                Is.EqualTo(CombatKitTheme.SciFi));

            Assert.That(
                fantasyReceipt.Unit,
                Is.TypeOf<FantasyUnitProduct>());

            Assert.That(
                sciFiReceipt.Unit,
                Is.TypeOf<SciFiUnitProduct>());

            AbstractFactoryKitPresenter[] presenters =
                Object.FindObjectsByType<AbstractFactoryKitPresenter>(
                    FindObjectsSortMode.None);

            Assert.That(presenters, Has.Length.EqualTo(2));

            fantasy.ClearActiveKit();
            sciFi.ClearActiveKit();

            yield return null;

            Object.Destroy(fantasyRoot);
            Object.Destroy(sciFiRoot);

            yield return null;
        }

        [UnityTest]
        public IEnumerator Station_WhenBusy_ReturnsFalseWithoutLogging()
        {
            AbstractFactoryFamilyStation station =
                CreateStation(
                    new SciFiCombatKitFactory(),
                    1f,
                    out GameObject root);

            yield return null;

            bool first =
                station.TryAssemble(
                    CombatKitRole.Ranged,
                    out _);

            bool second =
                station.TryAssemble(
                    CombatKitRole.Support,
                    out _);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(
                station.SuccessfulAssemblyCount,
                Is.EqualTo(1));

            station.ClearActiveKit();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator KitLifetime_CompletesAndStationBecomesReady()
        {
            AbstractFactoryFamilyStation station =
                CreateStation(
                    new FantasyCombatKitFactory(),
                    0.05f,
                    out GameObject root);

            yield return null;

            station.TryAssemble(
                CombatKitRole.Ranged,
                out _);

            Assert.That(station.IsBusy, Is.True);

            yield return new WaitForSeconds(0.12f);

            Assert.That(station.IsBusy, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Station_WithoutFactory_LogsErrorAndDisablesItself()
        {
            var root =
                new GameObject("Invalid Abstract Factory Station");

            var assemblyPoint =
                new GameObject("Assembly Point");

            assemblyPoint.transform.SetParent(root.transform);

            AbstractFactoryFamilyStation station =
                root.AddComponent<AbstractFactoryFamilyStation>();

            station.Configure(
                null,
                assemblyPoint.transform,
                null,
                null,
                null,
                null,
                1f);

            LogAssert.Expect(
                LogType.Error,
                "[AbstractFactoryFamilyStation] A concrete ICombatKitFactory is required.");

            yield return null;

            Assert.That(station.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Station_WithoutAssemblyPoint_LogsErrorAndDisablesItself()
        {
            var root =
                new GameObject("Invalid Assembly Point Station");

            AbstractFactoryFamilyStation station =
                root.AddComponent<AbstractFactoryFamilyStation>();

            station.Configure(
                new FantasyCombatKitFactory(),
                null,
                null,
                null,
                null,
                null,
                1f);

            LogAssert.Expect(
                LogType.Error,
                "[AbstractFactoryFamilyStation] An assembly point is required.");

            yield return null;

            Assert.That(station.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        private static AbstractFactoryFamilyStation CreateStation(
            ICombatKitFactory factory,
            float lifetime,
            out GameObject root)
        {
            root =
                new GameObject(
                    $"Abstract Factory Test - {factory.FamilyName}");

            var assemblyPoint =
                new GameObject("Assembly Point");

            assemblyPoint.transform.SetParent(root.transform);
            assemblyPoint.transform.localPosition =
                new Vector3(0f, 1f, 0f);

            AbstractFactoryFamilyStation station =
                root.AddComponent<AbstractFactoryFamilyStation>();

            station.Configure(
                factory,
                assemblyPoint.transform,
                null,
                null,
                null,
                null,
                lifetime);

            return station;
        }
    }
}
