#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Fotbiler.UnitySoftwareEngineering.Tests.PlayMode
{
    public sealed class ArithmeticOperatorsTests
    {
        private const string Path =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E04_ArithmeticOperators/ArithmeticOperatorsDemo.unity";

        private readonly List<string> messages = new List<string>();
        private Scene scene;
        private PhysicsScene physics;
        private Rigidbody a;
        private Rigidbody b;

        private void Record(string message, string stack, LogType type)
        {
            messages.Add(message);
        }

        [UnitySetUp]
        public IEnumerator LoadRink()
        {
            messages.Clear();
            Application.logMessageReceived += Record;
            // An isolated 3D physics scene lets each test step the real solver at a fixed interval.
            var options = new LoadSceneParameters(LoadSceneMode.Additive, LocalPhysicsMode.Physics3D);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Path, options);
            scene = SceneManager.GetSceneByPath(Path);
            physics = scene.GetPhysicsScene();
            var roots = scene.GetRootGameObjects();
            a = roots.Single(root => root.name == "Target A").GetComponent<Rigidbody>();
            b = roots.Single(root => root.name == "Target B").GetComponent<Rigidbody>();
            yield return null;
            CollectionAssert.AreEqual(new[] { "13", "10" }, messages);
        }

        [UnityTest]
        public IEnumerator FirstStep_WithoutSurfaceFriction_AppliesEachImpulseExactlyOnce()
        {
            // Isolate the impulse from the contact response for this measurement only.
            scene.GetRootGameObjects().Single(root => root.name == "Rink").GetComponent<Collider>().enabled = false;
            for (int i = 0; i < 2; i++)
            {
                physics.Simulate(Time.fixedDeltaTime);
                Assert.That(a.linearVelocity.x, Is.EqualTo(6.5f).Within(0.001f));
                Assert.That(b.linearVelocity.x, Is.EqualTo(5f).Within(0.001f));
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator OnIce_BothAdvanceInTheirOwnLanes_AndATravelsFarther()
        {
            var startA = a.position;
            var startB = b.position;
            Assert.That(startA.x, Is.EqualTo(startB.x));

            for (int i = 0; i < 50; i++)
            {
                physics.Simulate(Time.fixedDeltaTime);
            }

            Assert.That(a.position.x - startA.x, Is.GreaterThan(b.position.x - startB.x));
            Assert.That(b.position.x - startB.x, Is.GreaterThan(1f));
            Assert.That(a.linearVelocity.x, Is.GreaterThan(b.linearVelocity.x));
            Assert.That(a.position.z, Is.EqualTo(startA.z).Within(0.001f));
            Assert.That(b.position.z, Is.EqualTo(startB.z).Within(0.001f));
            Assert.That(a.position.y, Is.EqualTo(startA.y).Within(0.03f));
            Assert.That(b.position.y, Is.EqualTo(startB.y).Within(0.03f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator AfterSliding_BothRestOnTheRink_InTheExpectedOrder()
        {
            for (int i = 0; i < 350; i++)
            {
                physics.Simulate(Time.fixedDeltaTime);
            }

            var rink = scene.GetRootGameObjects().Single(root => root.name == "Rink").GetComponent<Collider>();
            Assert.That(a.position.x, Is.GreaterThan(b.position.x + 1f));
            foreach (var body in new[] { a, b })
            {
                Assert.That(body.linearVelocity.magnitude, Is.LessThan(0.05f));
                var bounds = body.GetComponent<Collider>().bounds;
                Assert.That(bounds.min.y, Is.EqualTo(rink.bounds.max.y).Within(0.03f));
                Assert.That(bounds.max.x, Is.LessThan(rink.bounds.max.x));
            }

            yield return null;
        }

        [UnityTearDown]
        public IEnumerator UnloadRink()
        {
            Application.logMessageReceived -= Record;
            if (scene.isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(scene);
            }

            CollectionAssert.AreEqual(new[] { "13", "10" }, messages);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
#endif
