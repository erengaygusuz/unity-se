using System.Collections;
using System.Reflection;
using Fotbiler.UnityDesignPatterns.ComponentPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.ComponentPattern
{
    public sealed class ComponentPatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator ActorHealth_WhenAddedToGameObject_InitializesWithDefaultHealth()
        {
            var actor = new GameObject("Actor");
            var actorHealth = actor.AddComponent<ActorHealth>();

            yield return null;

            Assert.That(actorHealth.Current, Is.EqualTo(100));
            Assert.That(actorHealth.Maximum, Is.EqualTo(100));

            Object.Destroy(actor);
        }

        [UnityTest]
        public IEnumerator ActorMovement_WhenAdded_AddsRequiredRigidbody()
        {
            var actor = new GameObject("Actor");

            actor.AddComponent<ActorMovement>();

            yield return null;

            Assert.That(actor.TryGetComponent<Rigidbody>(out _), Is.True);

            Object.Destroy(actor);
        }

        [UnityTest]
        public IEnumerator ActorDamageVisual_AfterDamage_UpdatesRendererColor()
        {
            GameObject actor = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            var actorHealth = actor.AddComponent<ActorHealth>();
            actor.AddComponent<ActorDamageVisual>();

            Renderer targetRenderer = actor.GetComponent<Renderer>();
            var propertyBlock = new MaterialPropertyBlock();

            yield return null;

            targetRenderer.GetPropertyBlock(propertyBlock);
            Color healthyColor = propertyBlock.GetColor("_Color");

            actorHealth.TakeDamage(100);

            yield return null;

            targetRenderer.GetPropertyBlock(propertyBlock);
            Color depletedColor = propertyBlock.GetColor("_Color");

            Assert.That(depletedColor, Is.Not.EqualTo(healthyColor));

            Object.Destroy(actor);
        }

        [UnityTest]
        public IEnumerator DamageZone_WhenActorEntersTrigger_DamagesActor()
        {
            GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            zone.name = "DamageZone";

            BoxCollider zoneCollider = zone.GetComponent<BoxCollider>();
            zoneCollider.isTrigger = true;
            zone.AddComponent<DamageZone>();

            GameObject actor = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            actor.name = "Actor";
            actor.transform.position = new Vector3(0f, 0f, -3f);

            Rigidbody body = actor.AddComponent<Rigidbody>();
            body.useGravity = false;

            var actorHealth = actor.AddComponent<ActorHealth>();

            yield return new WaitForFixedUpdate();

            body.position = Vector3.zero;

            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            Assert.That(actorHealth.Current, Is.EqualTo(75));

            Object.Destroy(actor);
            Object.Destroy(zone);
        }

        [UnityTest]
        public IEnumerator ActorHealth_WithInvalidSerializedMaximum_LogsErrorAndDisablesItself()
        {
            var actor = new GameObject("InvalidHealthActor");
            actor.SetActive(false);

            var actorHealth = actor.AddComponent<ActorHealth>();

            FieldInfo maximumHealthField = typeof(ActorHealth).GetField(
                "maximumHealth",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.That(maximumHealthField, Is.Not.Null);
            maximumHealthField.SetValue(actorHealth, 0);

            LogAssert.Expect(
                LogType.Error,
                "[ActorHealth] Maximum health must be greater than zero. Received: 0.");

            actor.SetActive(true);

            yield return null;

            Assert.That(actorHealth.enabled, Is.False);

            Object.Destroy(actor);
        }

        [UnityTest]
        public IEnumerator DamageZone_WithNonTriggerCollider_LogsErrorAndDisablesItself()
        {
            GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            zone.name = "InvalidDamageZone";
            zone.SetActive(false);

            BoxCollider collider = zone.GetComponent<BoxCollider>();
            Assert.That(collider.isTrigger, Is.False);

            var damageZone = zone.AddComponent<DamageZone>();

            LogAssert.Expect(
                LogType.Error,
                "[DamageZone] The attached collider must be configured as a trigger.");

            zone.SetActive(true);

            yield return null;

            Assert.That(damageZone.enabled, Is.False);

            Object.Destroy(zone);
        }
    }
}
