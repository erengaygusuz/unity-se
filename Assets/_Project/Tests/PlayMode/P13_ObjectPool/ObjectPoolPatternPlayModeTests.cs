using System.Collections;
using Fotbiler.UnityDesignPatterns.ObjectPoolPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace Fotbiler.UnityDesignPatterns.Tests.ObjectPoolPattern
{
    public sealed class ObjectPoolPatternPlayModeTests
    {
#if UNITY_EDITOR
        private const string DemoScenePath =
            "Assets/_Project/Demos/Scenes/P13_ObjectPool/ObjectPoolDemo.unity";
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

            ProjectilePoolController2D[] controllers =
                Object.FindObjectsByType<ProjectilePoolController2D>(
                    FindObjectsSortMode.None);

            foreach (ProjectilePoolController2D controller in controllers)
            {
                if (controller != null &&
                    controller.gameObject.name.StartsWith("Object Pool Test"))
                {
                    Object.Destroy(controller.gameObject);
                }
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator Controller_PrewarmCreatesFixedCapacity()
        {
            ProjectilePoolController2D controller =
                CreateController(
                    4,
                    5f,
                    out GameObject root);

            yield return null;

            Assert.That(controller.CreatedObjectCount, Is.EqualTo(4));
            Assert.That(controller.AvailableCount, Is.EqualTo(4));
            Assert.That(controller.ActiveCount, Is.Zero);

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Controller_ReusesProjectileAfterReturn()
        {
            ProjectilePoolController2D controller =
                CreateController(
                    1,
                    5f,
                    out GameObject root);

            yield return null;

            Assert.That(controller.TryFire(), Is.True);
            int firstSlot = controller.LastProjectileSlot;

            controller.ReleaseAll();
            yield return null;

            Assert.That(controller.TryFire(), Is.True);
            int secondSlot = controller.LastProjectileSlot;

            Assert.That(secondSlot, Is.EqualTo(firstSlot));
            Assert.That(controller.CreatedObjectCount, Is.EqualTo(1));
            Assert.That(controller.AcquireCount, Is.EqualTo(2));

            controller.ReleaseAll();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Controller_WhenPoolExhausted_ReturnsFalse()
        {
            ProjectilePoolController2D controller =
                CreateController(
                    1,
                    5f,
                    out GameObject root);

            yield return null;

            Assert.That(controller.TryFire(), Is.True);
            Assert.That(controller.TryFire(), Is.False);
            Assert.That(controller.ActiveCount, Is.EqualTo(1));

            controller.ReleaseAll();
            yield return null;

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Projectile_LifetimeReturnsObjectToPool()
        {
            ProjectilePoolController2D controller =
                CreateController(
                    1,
                    0.05f,
                    out GameObject root);

            yield return null;

            Assert.That(controller.TryFire(), Is.True);
            Assert.That(controller.ActiveCount, Is.EqualTo(1));

            yield return new WaitForSeconds(0.15f);

            Assert.That(controller.ActiveCount, Is.Zero);
            Assert.That(controller.AvailableCount, Is.EqualTo(1));
            Assert.That(controller.ReleaseCount, Is.EqualTo(1));

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Controller_WithoutTemplate_LogsErrorAndDisables()
        {
            var root =
                new GameObject("Object Pool Test Missing Template");

            var spawn =
                new GameObject("Spawn");

            spawn.transform.SetParent(root.transform);

            ProjectilePoolController2D controller =
                root.AddComponent<ProjectilePoolController2D>();

            controller.Configure(
                null,
                spawn.transform,
                2,
                5f,
                1f);

            LogAssert.Expect(
                LogType.Error,
                "[ProjectilePoolController2D] A projectile template is required.");

            yield return null;

            Assert.That(controller.enabled, Is.False);

            Object.Destroy(root);
            yield return null;
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator DemoScene_LoadsAndReusesPrewarmedProjectiles()
        {
            Scene scene =
                EditorSceneManager.LoadSceneInPlayMode(
                    DemoScenePath,
                    new LoadSceneParameters(LoadSceneMode.Additive));

            yield return null;

            ProjectilePoolController2D controller =
                FindComponentInScene<ProjectilePoolController2D>(scene);

            ObjectPoolDemoControls controls =
                FindComponentInScene<ObjectPoolDemoControls>(scene);

            ObjectPoolDemoHud hud =
                FindComponentInScene<ObjectPoolDemoHud>(scene);

            Assert.That(scene.IsValid(), Is.True);
            Assert.That(controller, Is.Not.Null);
            Assert.That(controller.enabled, Is.True);
            Assert.That(controls, Is.Not.Null);
            Assert.That(controls.enabled, Is.True);
            Assert.That(hud, Is.Not.Null);
            Assert.That(hud.enabled, Is.True);

            int created = controller.CreatedObjectCount;

            int fired =
                controller.FireBurst(6);

            Assert.That(fired, Is.EqualTo(6));
            Assert.That(controller.ActiveCount, Is.EqualTo(6));

            controller.ReleaseAll();
            yield return null;

            Assert.That(
                controller.CreatedObjectCount,
                Is.EqualTo(created));

            Assert.That(
                controller.AvailableCount,
                Is.EqualTo(created));

            fired =
                controller.FireBurst(6);

            Assert.That(fired, Is.EqualTo(6));

            Assert.That(
                controller.CreatedObjectCount,
                Is.EqualTo(created));

            Assert.That(
                controller.AcquireCount,
                Is.EqualTo(12));

            controller.ReleaseAll();
            yield return null;
        }

        private static T FindComponentInScene<T>(Scene scene)
            where T : Component
        {
            T[] components =
                Object.FindObjectsByType<T>(
                    FindObjectsSortMode.None);

            foreach (T component in components)
            {
                if (component != null &&
                    component.gameObject.scene == scene)
                {
                    return component;
                }
            }

            return null;
        }
#endif

        private static ProjectilePoolController2D CreateController(
            int capacity,
            float lifetime,
            out GameObject root)
        {
            root =
                new GameObject("Object Pool Test Controller");

            var spawn =
                new GameObject("Spawn Point");

            spawn.transform.SetParent(root.transform);

            var templateObject =
                new GameObject("Projectile Template");

            templateObject.transform.SetParent(root.transform);

            Rigidbody2D body =
                templateObject.AddComponent<Rigidbody2D>();

            body.gravityScale = 0f;
            body.freezeRotation = true;

            BoxCollider2D collider =
                templateObject.AddComponent<BoxCollider2D>();

            collider.isTrigger = true;

            PooledProjectile2D template =
                templateObject.AddComponent<PooledProjectile2D>();

            templateObject.SetActive(false);

            ProjectilePoolController2D controller =
                root.AddComponent<ProjectilePoolController2D>();

            controller.Configure(
                template,
                spawn.transform,
                capacity,
                5f,
                lifetime);

            return controller;
        }
    }
}
