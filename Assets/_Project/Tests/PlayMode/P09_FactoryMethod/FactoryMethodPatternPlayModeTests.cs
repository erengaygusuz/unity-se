using System.Collections;
using Fotbiler.UnityDesignPatterns.FactoryMethodPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.FactoryMethodPattern
{
    public sealed class FactoryMethodPatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator Station_WithScoutCreator_DeploysCapsuleProduct()
        {
            FactoryMethodCreatorStation station =
                CreateStation(
                    new ScoutDeploymentCreator(),
                    1f,
                    out GameObject root);

            yield return null;

            bool deployed =
                station.TryDeploy(
                    out DeploymentReceipt receipt);

            Assert.That(deployed, Is.True);
            Assert.That(
                receipt.Product,
                Is.TypeOf<ScoutEnemy>());

            FactoryMethodProductPresenter presenter =
                Object.FindFirstObjectByType<FactoryMethodProductPresenter>();

            Assert.That(presenter, Is.Not.Null);
            Assert.That(
                presenter.GetComponent<CapsuleCollider>(),
                Is.Not.Null);

            station.ClearActiveProduct();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator DifferentCreators_DeployDifferentPrimitiveShapes()
        {
            FactoryMethodCreatorStation scout =
                CreateStation(
                    new ScoutDeploymentCreator(),
                    1f,
                    out GameObject scoutRoot);

            FactoryMethodCreatorStation brute =
                CreateStation(
                    new BruteDeploymentCreator(),
                    1f,
                    out GameObject bruteRoot);

            FactoryMethodCreatorStation drone =
                CreateStation(
                    new DroneDeploymentCreator(),
                    1f,
                    out GameObject droneRoot);

            yield return null;

            scout.TryDeploy(out _);
            brute.TryDeploy(out _);
            drone.TryDeploy(out _);

            FactoryMethodProductPresenter[] presenters =
                Object.FindObjectsByType<FactoryMethodProductPresenter>(
                    FindObjectsSortMode.None);

            Assert.That(presenters, Has.Length.EqualTo(3));

            bool hasCapsule = false;
            bool hasCube = false;
            bool hasSphere = false;

            foreach (FactoryMethodProductPresenter presenter in presenters)
            {
                hasCapsule |=
                    presenter.GetComponent<CapsuleCollider>() != null;

                hasCube |=
                    presenter.GetComponent<BoxCollider>() != null;

                hasSphere |=
                    presenter.GetComponent<SphereCollider>() != null;
            }

            Assert.That(hasCapsule, Is.True);
            Assert.That(hasCube, Is.True);
            Assert.That(hasSphere, Is.True);

            scout.ClearActiveProduct();
            brute.ClearActiveProduct();
            drone.ClearActiveProduct();

            yield return null;

            Object.Destroy(scoutRoot);
            Object.Destroy(bruteRoot);
            Object.Destroy(droneRoot);

            yield return null;
        }

        [UnityTest]
        public IEnumerator Station_WhenBusy_ReturnsFalse()
        {
            FactoryMethodCreatorStation station =
                CreateStation(
                    new BruteDeploymentCreator(),
                    1f,
                    out GameObject root);

            yield return null;

            bool first =
                station.TryDeploy(out _);

            bool second =
                station.TryDeploy(out _);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(
                station.SuccessfulDeploymentCount,
                Is.EqualTo(1));

            station.ClearActiveProduct();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ProductLifetime_CompletesAndStationBecomesReady()
        {
            FactoryMethodCreatorStation station =
                CreateStation(
                    new DroneDeploymentCreator(),
                    0.05f,
                    out GameObject root);

            yield return null;

            station.TryDeploy(out _);

            Assert.That(station.IsBusy, Is.True);

            yield return new WaitForSeconds(0.12f);

            Assert.That(station.IsBusy, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Station_WithoutCreator_LogsErrorAndDisablesItself()
        {
            var root =
                new GameObject("Invalid Creator Station");

            var launchPoint =
                new GameObject("Launch Point");

            launchPoint.transform.SetParent(root.transform);

            FactoryMethodCreatorStation station =
                root.AddComponent<FactoryMethodCreatorStation>();

            station.Configure(
                null,
                launchPoint.transform,
                null,
                null,
                1f);

            LogAssert.Expect(
                LogType.Error,
                "[FactoryMethodCreatorStation] A concrete EnemyDeploymentCreator is required.");

            yield return null;

            Assert.That(station.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Station_WithoutLaunchPoint_LogsErrorAndDisablesItself()
        {
            var root =
                new GameObject("Invalid Launch Station");

            FactoryMethodCreatorStation station =
                root.AddComponent<FactoryMethodCreatorStation>();

            station.Configure(
                new ScoutDeploymentCreator(),
                null,
                null,
                null,
                1f);

            LogAssert.Expect(
                LogType.Error,
                "[FactoryMethodCreatorStation] A launch point is required.");

            yield return null;

            Assert.That(station.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        private static FactoryMethodCreatorStation CreateStation(
            EnemyDeploymentCreator creator,
            float lifetime,
            out GameObject root)
        {
            root =
                new GameObject(
                    $"Factory Method Test - {creator.CreatorName}");

            var launchPoint =
                new GameObject("Launch Point");

            launchPoint.transform.SetParent(root.transform);
            launchPoint.transform.localPosition =
                new Vector3(0f, 1f, 0f);

            FactoryMethodCreatorStation station =
                root.AddComponent<FactoryMethodCreatorStation>();

            station.Configure(
                creator,
                launchPoint.transform,
                null,
                null,
                lifetime);

            return station;
        }
    }
}
