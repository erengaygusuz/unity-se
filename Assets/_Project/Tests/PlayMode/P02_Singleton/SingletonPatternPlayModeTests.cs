using System.Collections;
using Fotbiler.UnityDesignPatterns.SingletonPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.SingletonPattern
{
    public sealed class SingletonPatternPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            GameClock[] clocks = Object.FindObjectsByType<GameClock>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (GameClock clock in clocks)
            {
                if (clock != null)
                {
                    Object.Destroy(clock.gameObject);
                }
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator GameClock_FirstInstance_BecomesSingletonInstance()
        {
            var clockObject = new GameObject("GameClock");
            var clock = clockObject.AddComponent<GameClock>();

            yield return null;

            Assert.That(GameClock.Instance, Is.SameAs(clock));
        }

        [UnityTest]
        public IEnumerator GameClock_DuplicateInstance_LogsErrorAndIsDestroyed()
        {
            var primaryObject = new GameObject("PrimaryGameClock");
            var primary = primaryObject.AddComponent<GameClock>();

            yield return null;

            var duplicateObject = new GameObject("DuplicateGameClock");

            LogAssert.Expect(
                LogType.Error,
                "[GameClock] Duplicate singleton detected. Only one GameClock may exist.");

            var duplicate = duplicateObject.AddComponent<GameClock>();

            yield return null;

            Assert.That(GameClock.Instance, Is.SameAs(primary));
            Assert.That(duplicate == null, Is.True);
        }

        [UnityTest]
        public IEnumerator GameClock_WhenSingletonIsDestroyed_ClearsInstance()
        {
            var clockObject = new GameObject("GameClock");
            clockObject.AddComponent<GameClock>();

            yield return null;

            Object.Destroy(clockObject);
            yield return null;

            Assert.That(GameClock.Instance, Is.Null);
        }

        [UnityTest]
        public IEnumerator ClockRotator_WithoutGameClock_LogsErrorAndDisablesItself()
        {
            GameObject consumer = GameObject.CreatePrimitive(PrimitiveType.Cube);
            consumer.name = "ClockRotatorWithoutClock";
            consumer.SetActive(false);

            var rotator = consumer.AddComponent<ClockRotator>();

            LogAssert.Expect(
                LogType.Error,
                "[ClockRotator] GameClock.Instance is required.");

            consumer.SetActive(true);
            yield return null;

            Assert.That(rotator.enabled, Is.False);

            Object.Destroy(consumer);
        }

        [UnityTest]
        public IEnumerator Consumers_WithGameClock_RemainEnabledAndUseSameSingleton()
        {
            var clockObject = new GameObject("GameClock");
            var clock = clockObject.AddComponent<GameClock>();

            yield return null;

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var rotator = cube.AddComponent<ClockRotator>();

            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var pulse = sphere.AddComponent<ClockPulse>();

            yield return null;

            Assert.That(GameClock.Instance, Is.SameAs(clock));
            Assert.That(rotator.enabled, Is.True);
            Assert.That(pulse.enabled, Is.True);

            Object.Destroy(cube);
            Object.Destroy(sphere);
        }
    }
}
