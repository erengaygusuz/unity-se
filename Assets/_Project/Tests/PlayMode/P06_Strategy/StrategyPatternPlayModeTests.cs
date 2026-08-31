using System.Collections;
using Fotbiler.UnityDesignPatterns.StrategyPattern;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnityDesignPatterns.Tests.StrategyPattern
{
    public sealed class StrategyPatternPlayModeTests
    {
        [UnityTest]
        public IEnumerator PrecisionFire_CreatesOneProjectile()
        {
            WeaponFixture fixture = CreateWeaponFixture();

            yield return null;

            bool fired = fixture.Weapon.Fire();

            Assert.That(fired, Is.True);
            Assert.That(fixture.Weapon.SpawnedProjectileCount, Is.EqualTo(1));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator SpreadFire_CreatesFiveProjectilesImmediately()
        {
            WeaponFixture fixture = CreateWeaponFixture();

            yield return null;

            fixture.Weapon.SelectStrategy(FiringStrategyId.Spread);
            fixture.Weapon.Fire();

            Assert.That(fixture.Weapon.SpawnedProjectileCount, Is.EqualTo(5));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator BurstFire_CreatesProjectilesAcrossTime()
        {
            WeaponFixture fixture = CreateWeaponFixture();

            yield return null;

            fixture.Weapon.SelectStrategy(FiringStrategyId.Burst);
            fixture.Weapon.Fire();

            Assert.That(fixture.Weapon.SpawnedProjectileCount, Is.EqualTo(1));
            Assert.That(fixture.Weapon.IsFiring, Is.True);

            yield return new WaitForSeconds(0.14f);

            Assert.That(
                fixture.Weapon.SpawnedProjectileCount,
                Is.GreaterThanOrEqualTo(2));

            yield return new WaitForSeconds(0.15f);

            Assert.That(fixture.Weapon.SpawnedProjectileCount, Is.EqualTo(3));
            Assert.That(fixture.Weapon.IsFiring, Is.False);

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator StrategyCanSwitchAtRuntime()
        {
            WeaponFixture fixture = CreateWeaponFixture();

            yield return null;

            bool changed =
                fixture.Weapon.SelectStrategy(FiringStrategyId.Spread);

            Assert.That(changed, Is.True);
            Assert.That(
                fixture.Weapon.CurrentStrategy,
                Is.EqualTo(FiringStrategyId.Spread));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator Fire_TriggersAnimatorRecoilPresentation()
        {
            WeaponFixture fixture = CreateWeaponFixture();

            yield return null;

            fixture.Weapon.Fire();

            Assert.That(
                fixture.Visuals.RecoilTriggerCount,
                Is.EqualTo(1));

            Object.Destroy(fixture.Root);
        }

        [UnityTest]
        public IEnumerator Projectile_UsesRigidbodyVelocity()
        {
            var root = new GameObject("Projectile Velocity Test");

            StrategyProjectile projectile =
                CreateProjectileTemplate(root.transform, true);

            projectile.Initialize(
                Vector3.forward,
                10f,
                2f);

            Rigidbody body =
                projectile.GetComponent<Rigidbody>();

            Assert.That(
                body.linearVelocity.z,
                Is.EqualTo(10f).Within(0.01f));

            Object.Destroy(root);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ProjectileCollision_MovesDynamicTarget()
        {
            var root = new GameObject("Projectile Collision Test");

            GameObject target =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            target.transform.SetParent(root.transform);
            target.transform.position =
                new Vector3(0f, 0f, 2f);

            Rigidbody targetBody =
                target.AddComponent<Rigidbody>();

            targetBody.useGravity = false;

            StrategyProjectile projectile =
                CreateProjectileTemplate(root.transform, true);

            projectile.transform.position = Vector3.zero;
            projectile.Initialize(
                Vector3.forward,
                12f,
                2f);

            for (int i = 0; i < 30; i++)
            {
                yield return new WaitForFixedUpdate();
            }

            Assert.That(
                target.transform.position.z,
                Is.GreaterThan(2f));

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator ProjectileLifetime_DestroysProjectile()
        {
            var root = new GameObject("Projectile Lifetime Test");

            StrategyProjectile projectile =
                CreateProjectileTemplate(root.transform, true);

            projectile.Initialize(
                Vector3.forward,
                1f,
                0.05f);

            yield return new WaitForSeconds(0.1f);

            Assert.That(projectile == null, Is.True);

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator WeaponWithoutMuzzle_LogsErrorAndDisablesItself()
        {
            var root = new GameObject("Invalid Weapon Test");

            StrategyProjectile template =
                CreateProjectileTemplate(root.transform, false);

            StrategyWeaponVisuals visuals =
                CreateVisuals(root.transform);

            var weapon =
                root.AddComponent<StrategyWeaponController>();

            weapon.Configure(
                null,
                template,
                visuals,
                null);

            LogAssert.Expect(
                LogType.Error,
                "[StrategyWeaponController] A muzzle Transform is required.");

            yield return null;

            Assert.That(weapon.enabled, Is.False);

            Object.Destroy(root);
        }

        [UnityTest]
        public IEnumerator DemoControlsWithoutWeapon_LogsErrorAndDisables()
        {
            var root = new GameObject("Invalid Strategy Controls Test");
            var controls = root.AddComponent<StrategyDemoControls>();

            LogAssert.Expect(
                LogType.Error,
                "[StrategyDemoControls] A StrategyWeaponController is required.");

            yield return null;

            Assert.That(controls.enabled, Is.False);

            Object.Destroy(root);
        }

        private static WeaponFixture CreateWeaponFixture()
        {
            var root = new GameObject("Strategy Weapon Fixture");

            var muzzleObject = new GameObject("Muzzle");
            muzzleObject.transform.SetParent(root.transform);
            muzzleObject.transform.localPosition = Vector3.zero;
            muzzleObject.transform.localRotation = Quaternion.identity;

            StrategyProjectile template =
                CreateProjectileTemplate(root.transform, false);

            StrategyWeaponVisuals visuals =
                CreateVisuals(root.transform);

            var weapon =
                root.AddComponent<StrategyWeaponController>();

            weapon.Configure(
                muzzleObject.transform,
                template,
                visuals,
                null);

            return new WeaponFixture(
                root,
                weapon,
                visuals);
        }

        private static StrategyWeaponVisuals CreateVisuals(
            Transform parent)
        {
            var visualObject =
                new GameObject("Weapon Visuals");

            visualObject.transform.SetParent(parent);

            Animator animator =
                visualObject.AddComponent<Animator>();

            var visuals =
                visualObject.AddComponent<StrategyWeaponVisuals>();

            visuals.Configure(animator);

            return visuals;
        }

        private static StrategyProjectile CreateProjectileTemplate(
            Transform parent,
            bool active)
        {
            GameObject projectileObject =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            projectileObject.name = "Projectile";
            projectileObject.transform.SetParent(parent);
            projectileObject.transform.localScale =
                Vector3.one * 0.2f;

            Rigidbody body =
                projectileObject.AddComponent<Rigidbody>();

            body.useGravity = false;
            body.collisionDetectionMode =
                CollisionDetectionMode.ContinuousDynamic;

            StrategyProjectile projectile =
                projectileObject.AddComponent<StrategyProjectile>();

            projectileObject.SetActive(active);

            return projectile;
        }

        private readonly struct WeaponFixture
        {
            public WeaponFixture(
                GameObject root,
                StrategyWeaponController weapon,
                StrategyWeaponVisuals visuals)
            {
                Root = root;
                Weapon = weapon;
                Visuals = visuals;
            }

            public GameObject Root { get; }

            public StrategyWeaponController Weapon { get; }

            public StrategyWeaponVisuals Visuals { get; }
        }
    }
}
