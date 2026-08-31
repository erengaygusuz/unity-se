using System.Collections;
using Fotbiler.UnityDesignPatterns.SimpleFactoryPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.SimpleFactoryPattern
{
    public sealed class SimpleFactoryPatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator Spawner_SpawnScout_CreatesScoutPresenter()
        {
            SimpleFactorySpawner spawner =
                CreateConfiguredSpawner(
                    4,
                    out GameObject root);

            yield return null;

            bool spawned =
                spawner.TrySpawn(
                    EnemyType.Scout,
                    out SimpleFactoryEnemyPresenter presenter);

            Assert.That(spawned, Is.True);
            Assert.That(presenter, Is.Not.Null);
            Assert.That(
                presenter.Product.Type,
                Is.EqualTo(EnemyType.Scout));

            Assert.That(
                presenter.GetComponent<CapsuleCollider>(),
                Is.Not.Null);

            Assert.That(spawner.ActiveCount, Is.EqualTo(1));

            spawner.ClearSpawned();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Spawner_SpawnsDifferentProducts_WithDifferentPrimitiveShapes()
        {
            SimpleFactorySpawner spawner =
                CreateConfiguredSpawner(
                    6,
                    out GameObject root);

            yield return null;

            spawner.TrySpawn(
                EnemyType.Scout,
                out SimpleFactoryEnemyPresenter scout);

            spawner.TrySpawn(
                EnemyType.Brute,
                out SimpleFactoryEnemyPresenter brute);

            spawner.TrySpawn(
                EnemyType.Drone,
                out SimpleFactoryEnemyPresenter drone);

            Assert.That(
                scout.GetComponent<CapsuleCollider>(),
                Is.Not.Null);

            Assert.That(
                brute.GetComponent<BoxCollider>(),
                Is.Not.Null);

            Assert.That(
                drone.GetComponent<SphereCollider>(),
                Is.Not.Null);

            Assert.That(spawner.ActiveCount, Is.EqualTo(3));

            spawner.ClearSpawned();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Spawner_WhenAtCapacity_ReturnsFalseWithoutLoggingError()
        {
            SimpleFactorySpawner spawner =
                CreateConfiguredSpawner(
                    1,
                    out GameObject root);

            yield return null;

            bool first =
                spawner.TrySpawn(
                    EnemyType.Scout,
                    out _);

            bool second =
                spawner.TrySpawn(
                    EnemyType.Brute,
                    out _);

            Assert.That(first, Is.True);
            Assert.That(second, Is.False);
            Assert.That(spawner.ActiveCount, Is.EqualTo(1));

            spawner.ClearSpawned();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ClearSpawned_DestroysAllActiveProducts()
        {
            SimpleFactorySpawner spawner =
                CreateConfiguredSpawner(
                    4,
                    out GameObject root);

            yield return null;

            spawner.TrySpawn(
                EnemyType.Scout,
                out _);

            spawner.TrySpawn(
                EnemyType.Drone,
                out _);

            Assert.That(spawner.ActiveCount, Is.EqualTo(2));

            spawner.ClearSpawned();

            yield return null;

            Assert.That(spawner.ActiveCount, Is.Zero);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Spawner_WithoutSpawnPoint_LogsErrorAndDisablesItself()
        {
            var root =
                new GameObject("Invalid Spawner");

            LogAssert.Expect(
                LogType.Error,
                "[SimpleFactorySpawner] A spawn point is required.");

            SimpleFactorySpawner spawner =
                root.AddComponent<SimpleFactorySpawner>();

            yield return null;

            Assert.That(spawner.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Spawner_WithInvalidMaximum_LogsErrorAndDisablesItself()
        {
            var root =
                new GameObject("Invalid Maximum Fixture");

            var spawnObject =
                new GameObject("Spawn Point");

            spawnObject.transform.SetParent(root.transform);
            spawnObject.transform.position =
                new Vector3(0f, 1f, -2f);

            SimpleFactorySpawner spawner =
                root.AddComponent<SimpleFactorySpawner>();

            spawner.Configure(
                spawnObject.transform,
                2f,
                null,
                null,
                null,
                0);

            LogAssert.Expect(
                LogType.Error,
                "[SimpleFactorySpawner] Maximum active products must be greater than zero. Received: 0.");

            yield return null;

            Assert.That(spawner.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

        private static SimpleFactorySpawner CreateConfiguredSpawner(
            int maximumActive,
            out GameObject root)
        {
            root =
                new GameObject("Simple Factory Test Root");

            var spawnObject =
                new GameObject("Spawn Point");

            spawnObject.transform.SetParent(root.transform);
            spawnObject.transform.position =
                new Vector3(0f, 1f, -3f);

            var spawnerObject =
                new GameObject("Spawner");

            spawnerObject.transform.SetParent(root.transform);

            SimpleFactorySpawner spawner =
                spawnerObject.AddComponent<SimpleFactorySpawner>();

            spawner.Configure(
                spawnObject.transform,
                4f,
                null,
                null,
                null,
                maximumActive);

            return spawner;
        }
    }
}
