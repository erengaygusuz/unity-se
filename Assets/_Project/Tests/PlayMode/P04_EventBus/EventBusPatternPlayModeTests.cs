using System.Collections;
using Fotbiler.UnityDesignPatterns.EventBusPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.EventBusPattern
{
    public sealed class EventBusPatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator ScoreEventListener_AfterEnemyDefeated_UpdatesScoreAndScale()
        {
            var hubObject = new GameObject("Hub");
            var hub = hubObject.AddComponent<EventBusHub>();
            var meterObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var listenerObject = new GameObject("Score Listener");
            var listener = listenerObject.AddComponent<ScoreEventListener>();
            listener.Configure(hub, meterObject.transform);

            Vector3 initialScale = meterObject.transform.localScale;

            yield return null;

            hub.Bus.Publish(new EnemyDefeatedEvent(10));

            Assert.That(listener.Score, Is.EqualTo(10));
            Assert.That(meterObject.transform.localScale.x, Is.GreaterThan(initialScale.x));

            Object.Destroy(listenerObject);
            Object.Destroy(meterObject);
            Object.Destroy(hubObject);
        }

        [UnityTest]
        public IEnumerator DamageEventListener_AfterPlayerDamaged_UpdatesDamageAndVisual()
        {
            var hubObject = new GameObject("Hub");
            var hub = hubObject.AddComponent<EventBusHub>();
            GameObject targetObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Renderer renderer = targetObject.GetComponent<Renderer>();
            var listener = targetObject.AddComponent<DamageEventListener>();
            listener.Configure(hub, renderer);

            yield return null;

            Color initialColor = renderer.material.color;
            Vector3 initialScale = targetObject.transform.localScale;

            hub.Bus.Publish(new PlayerDamagedEvent(25));

            Assert.That(listener.TotalDamage, Is.EqualTo(25));
            Assert.That(renderer.material.color, Is.Not.EqualTo(initialColor));
            Assert.That(targetObject.transform.localScale.x, Is.GreaterThan(initialScale.x));

            Object.Destroy(targetObject);
            Object.Destroy(hubObject);
        }

        [UnityTest]
        public IEnumerator ScoreEventListener_WhenDisabled_UnsubscribesFromBus()
        {
            var hubObject = new GameObject("Hub");
            var hub = hubObject.AddComponent<EventBusHub>();
            var meterObject = new GameObject("Meter");
            var listenerObject = new GameObject("Score Listener");
            var listener = listenerObject.AddComponent<ScoreEventListener>();
            listener.Configure(hub, meterObject.transform);

            yield return null;

            Assert.That(
                hub.Bus.SubscriberCount<EnemyDefeatedEvent>(),
                Is.EqualTo(1));

            listener.enabled = false;
            yield return null;

            Assert.That(
                hub.Bus.SubscriberCount<EnemyDefeatedEvent>(),
                Is.Zero);

            Object.Destroy(listenerObject);
            Object.Destroy(meterObject);
            Object.Destroy(hubObject);
        }

        [UnityTest]
        public IEnumerator ScoreEventListener_WithoutHub_LogsErrorAndDisablesItself()
        {
            var meterObject = new GameObject("Meter");
            var listenerObject = new GameObject("Score Listener");
            var listener = listenerObject.AddComponent<ScoreEventListener>();
            listener.Configure(null, meterObject.transform);

            LogAssert.Expect(
                LogType.Error,
                "[ScoreEventListener] An EventBusHub is required.");

            yield return null;

            Assert.That(listener.enabled, Is.False);

            Object.Destroy(listenerObject);
            Object.Destroy(meterObject);
        }

        [UnityTest]
        public IEnumerator EventBusDemoControls_WithoutHub_LogsErrorAndDisablesItself()
        {
            var controlsObject = new GameObject("Controls");
            var controls = controlsObject.AddComponent<EventBusDemoControls>();

            LogAssert.Expect(
                LogType.Error,
                "[EventBusDemoControls] An EventBusHub is required.");

            yield return null;

            Assert.That(controls.enabled, Is.False);

            Object.Destroy(controlsObject);
        }

        [UnityTest]
        public IEnumerator MultipleListeners_SubscribeToIndependentEventTypes()
        {
            var hubObject = new GameObject("Hub");
            var hub = hubObject.AddComponent<EventBusHub>();

            var meterObject = new GameObject("Meter");
            var scoreObject = new GameObject("Score Listener");
            var scoreListener = scoreObject.AddComponent<ScoreEventListener>();
            scoreListener.Configure(hub, meterObject.transform);

            GameObject damageObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var damageListener = damageObject.AddComponent<DamageEventListener>();
            damageListener.Configure(hub, damageObject.GetComponent<Renderer>());

            var hudObject = new GameObject("HUD");
            var hud = hudObject.AddComponent<EventBusDemoHud>();
            hud.Configure(hub);

            yield return null;

            Assert.That(
                hub.Bus.SubscriberCount<EnemyDefeatedEvent>(),
                Is.EqualTo(2));
            Assert.That(
                hub.Bus.SubscriberCount<PlayerDamagedEvent>(),
                Is.EqualTo(2));
            Assert.That(
                hub.Bus.SubscriberCount<DemoResetEvent>(),
                Is.EqualTo(3));

            Object.Destroy(hudObject);
            Object.Destroy(damageObject);
            Object.Destroy(scoreObject);
            Object.Destroy(meterObject);
            Object.Destroy(hubObject);
        }

        [UnityTest]
        public IEnumerator DemoResetEvent_ResetsListenerState()
        {
            var hubObject = new GameObject("Hub");
            var hub = hubObject.AddComponent<EventBusHub>();

            var meterObject = new GameObject("Meter");
            var scoreObject = new GameObject("Score Listener");
            var scoreListener = scoreObject.AddComponent<ScoreEventListener>();
            scoreListener.Configure(hub, meterObject.transform);

            GameObject damageObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var damageListener = damageObject.AddComponent<DamageEventListener>();
            damageListener.Configure(hub, damageObject.GetComponent<Renderer>());

            yield return null;

            hub.Bus.Publish(new EnemyDefeatedEvent(10));
            hub.Bus.Publish(new PlayerDamagedEvent(25));
            hub.Bus.Publish(new DemoResetEvent());

            Assert.That(scoreListener.Score, Is.Zero);
            Assert.That(damageListener.TotalDamage, Is.Zero);

            Object.Destroy(damageObject);
            Object.Destroy(scoreObject);
            Object.Destroy(meterObject);
            Object.Destroy(hubObject);
        }
    }
}
