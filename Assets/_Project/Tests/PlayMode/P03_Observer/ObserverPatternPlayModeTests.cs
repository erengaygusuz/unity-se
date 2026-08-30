using System.Collections;
using System.Reflection;
using Fotbiler.UnityDesignPatterns.ObserverPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.ObserverPattern
{
    public sealed class ObserverPatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator HealthColorObserver_AfterDamage_ChangesColor()
        {
            GameObject subjectObject =
                GameObject.CreatePrimitive(PrimitiveType.Capsule);

            var subject =
                subjectObject.AddComponent<ObservableHealthComponent>();

            var observer =
                subjectObject.AddComponent<HealthColorObserver>();

            observer.Configure(subject);

            Renderer renderer = subjectObject.GetComponent<Renderer>();
            var propertyBlock = new MaterialPropertyBlock();

            yield return null;

            renderer.GetPropertyBlock(propertyBlock);
            Color before = propertyBlock.GetColor("_Color");

            subject.TakeDamage(50);
            yield return null;

            renderer.GetPropertyBlock(propertyBlock);
            Color after = propertyBlock.GetColor("_Color");

            Assert.That(after, Is.Not.EqualTo(before));

            Object.Destroy(subjectObject);
        }

        [UnityTest]
        public IEnumerator HealthBarObserver_AfterDamage_ChangesScale()
        {
            var subjectObject = new GameObject("Subject");
            var subject =
                subjectObject.AddComponent<ObservableHealthComponent>();

            var barObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barObject.transform.localScale = new Vector3(4f, 0.25f, 0.25f);

            var observer =
                barObject.AddComponent<HealthBarObserver>();

            observer.Configure(subject);

            yield return null;

            Vector3 before = barObject.transform.localScale;

            subject.TakeDamage(50);
            yield return null;

            Vector3 after = barObject.transform.localScale;

            Assert.That(after.x, Is.LessThan(before.x));

            Object.Destroy(subjectObject);
            Object.Destroy(barObject);
        }

        [UnityTest]
        public IEnumerator HealthObserver_WhenDisabled_UnsubscribesFromSubject()
        {
            var subjectObject = new GameObject("Subject");
            var subject =
                subjectObject.AddComponent<ObservableHealthComponent>();

            var observerObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var observer =
                observerObject.AddComponent<HealthBarObserver>();

            observer.Configure(subject);

            yield return null;

            Assert.That(subject.ObserverCount, Is.EqualTo(1));

            observer.enabled = false;
            yield return null;

            Assert.That(subject.ObserverCount, Is.Zero);

            Object.Destroy(subjectObject);
            Object.Destroy(observerObject);
        }

        [UnityTest]
        public IEnumerator HealthObserver_WithoutSubject_LogsErrorAndDisablesItself()
        {
            GameObject observerObject =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            LogAssert.Expect(
                LogType.Error,
                "[HealthBarObserver] An ObservableHealthComponent subject is required.");

            var observer =
                observerObject.AddComponent<HealthBarObserver>();

            yield return null;

            Assert.That(observer.enabled, Is.False);

            Object.Destroy(observerObject);
        }

        [UnityTest]
        public IEnumerator ObservableHealthComponent_WithInvalidMaximum_LogsErrorAndDisablesItself()
        {
            var subjectObject = new GameObject("InvalidSubject");
            subjectObject.SetActive(false);

            var subject =
                subjectObject.AddComponent<ObservableHealthComponent>();

            FieldInfo field =
                typeof(ObservableHealthComponent).GetField(
                    "maximumHealth",
                    BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.That(field, Is.Not.Null);
            field.SetValue(subject, 0);

            LogAssert.Expect(
                LogType.Error,
                "[ObservableHealthComponent] Maximum health must be greater than zero. Received: 0.");

            subjectObject.SetActive(true);
            yield return null;

            Assert.That(subject.enabled, Is.False);

            Object.Destroy(subjectObject);
        }

        [UnityTest]
        public IEnumerator MultipleObservers_SubscribeToSameSubject()
        {
            GameObject subjectObject =
                GameObject.CreatePrimitive(PrimitiveType.Capsule);

            var subject =
                subjectObject.AddComponent<ObservableHealthComponent>();

            var colorObserver =
                subjectObject.AddComponent<HealthColorObserver>();

            colorObserver.Configure(subject);

            var barObject =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            var barObserver =
                barObject.AddComponent<HealthBarObserver>();

            barObserver.Configure(subject);

            yield return null;

            Assert.That(subject.ObserverCount, Is.EqualTo(2));

            Object.Destroy(subjectObject);
            Object.Destroy(barObject);
        }
    }
}
