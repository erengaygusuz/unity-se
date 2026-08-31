using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObjectPoolPattern
{
    public sealed class ProjectilePoolController2D : MonoBehaviour
    {
        [SerializeField]
        private PooledProjectile2D projectileTemplate;

        [SerializeField]
        private Transform spawnPoint;

        [SerializeField]
        [Min(1)]
        private int poolCapacity = 18;

        [SerializeField]
        [Min(0.1f)]
        private float projectileSpeed = 9f;

        [SerializeField]
        [Min(0.1f)]
        private float projectileLifetime = 3f;

        private readonly List<PooledProjectile2D> activeProjectiles =
            new List<PooledProjectile2D>();

        private FixedObjectPool<PooledProjectile2D> pool;
        private int nextSlot;

        public int Capacity => poolCapacity;

        public int CreatedObjectCount =>
            pool == null ? 0 : pool.Capacity;

        public int ActiveCount =>
            pool == null ? 0 : pool.ActiveCount;

        public int AvailableCount =>
            pool == null ? 0 : pool.AvailableCount;

        public int AcquireCount =>
            pool == null ? 0 : pool.AcquireCount;

        public int ReleaseCount =>
            pool == null ? 0 : pool.ReleaseCount;

        public int PeakActiveCount =>
            pool == null ? 0 : pool.PeakActiveCount;

        public int LastProjectileSlot { get; private set; } = -1;

        public void Configure(
            PooledProjectile2D configuredProjectileTemplate,
            Transform configuredSpawnPoint,
            int configuredPoolCapacity,
            float configuredProjectileSpeed,
            float configuredProjectileLifetime)
        {
            projectileTemplate = configuredProjectileTemplate;
            spawnPoint = configuredSpawnPoint;
            poolCapacity = configuredPoolCapacity;
            projectileSpeed = configuredProjectileSpeed;
            projectileLifetime = configuredProjectileLifetime;
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            projectileTemplate.gameObject.SetActive(false);
            nextSlot = 0;

            pool =
                new FixedObjectPool<PooledProjectile2D>(
                    poolCapacity,
                    CreateProjectile);
        }

        public bool TryFire(
            float verticalOffset = 0f,
            float verticalVelocity = 0f)
        {
            if (!isActiveAndEnabled || pool == null)
            {
                return false;
            }

            if (!float.IsFinite(verticalOffset) ||
                !float.IsFinite(verticalVelocity))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(verticalOffset),
                    "Projectile launch offsets must be finite.");
            }

            if (!pool.TryAcquire(
                    out PooledProjectile2D projectile))
            {
                return false;
            }

            activeProjectiles.Add(projectile);

            projectile.gameObject.SetActive(true);

            projectile.Launch(
                (Vector2)spawnPoint.position +
                    Vector2.up * verticalOffset,
                new Vector2(
                    projectileSpeed,
                    verticalVelocity),
                projectileLifetime);

            LastProjectileSlot =
                projectile.PoolSlot;

            return true;
        }

        public int FireBurst(int count)
        {
            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    count,
                    "Burst count must be greater than zero.");
            }

            int fired = 0;

            for (int i = 0; i < count; i++)
            {
                float centered =
                    i - (count - 1) * 0.5f;

                if (!TryFire(
                        centered * 0.34f,
                        centered * 0.32f))
                {
                    break;
                }

                fired++;
            }

            return fired;
        }

        public void ReleaseAll()
        {
            for (int i = activeProjectiles.Count - 1; i >= 0; i--)
            {
                PooledProjectile2D projectile =
                    activeProjectiles[i];

                if (projectile != null &&
                    projectile.IsInUse)
                {
                    projectile.ReturnNow();
                }
            }

            RemoveInactiveEntries();
        }

        private PooledProjectile2D CreateProjectile()
        {
            PooledProjectile2D projectile =
                Instantiate(
                    projectileTemplate,
                    transform);

            projectile.name =
                $"Pooled Projectile {nextSlot:00}";

            projectile.Configure(
                nextSlot,
                ReleaseProjectile);

            nextSlot++;
            projectile.gameObject.SetActive(false);

            return projectile;
        }

        private void ReleaseProjectile(
            PooledProjectile2D projectile)
        {
            if (projectile == null)
            {
                return;
            }

            projectile.gameObject.SetActive(false);
            activeProjectiles.Remove(projectile);
            pool.Release(projectile);
        }

        private bool ValidateConfiguration()
        {
            if (projectileTemplate == null)
            {
                Debug.LogError(
                    $"[{nameof(ProjectilePoolController2D)}] A projectile template is required.",
                    this);

                return false;
            }

            if (spawnPoint == null)
            {
                Debug.LogError(
                    $"[{nameof(ProjectilePoolController2D)}] A spawn point is required.",
                    this);

                return false;
            }

            if (poolCapacity <= 0)
            {
                Debug.LogError(
                    $"[{nameof(ProjectilePoolController2D)}] Pool capacity must be greater than zero. Received: {poolCapacity}.",
                    this);

                return false;
            }

            if (projectileSpeed <= 0f ||
                !float.IsFinite(projectileSpeed))
            {
                Debug.LogError(
                    $"[{nameof(ProjectilePoolController2D)}] Projectile speed must be finite and greater than zero. Received: {projectileSpeed}.",
                    this);

                return false;
            }

            if (projectileLifetime <= 0f ||
                !float.IsFinite(projectileLifetime))
            {
                Debug.LogError(
                    $"[{nameof(ProjectilePoolController2D)}] Projectile lifetime must be finite and greater than zero. Received: {projectileLifetime}.",
                    this);

                return false;
            }

            return true;
        }

        private void RemoveInactiveEntries()
        {
            for (int i = activeProjectiles.Count - 1; i >= 0; i--)
            {
                if (activeProjectiles[i] == null ||
                    !activeProjectiles[i].IsInUse)
                {
                    activeProjectiles.RemoveAt(i);
                }
            }
        }
    }
}
