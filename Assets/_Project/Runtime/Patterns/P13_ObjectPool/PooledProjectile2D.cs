using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObjectPoolPattern
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class PooledProjectile2D : MonoBehaviour
    {
        private Rigidbody2D body;
        private Action<PooledProjectile2D> returnToPool;
        private float remainingLifetime;
        private bool inUse;

        public int PoolSlot { get; private set; }

        public bool IsInUse => inUse;

        public void Configure(
            int configuredPoolSlot,
            Action<PooledProjectile2D> configuredReturnToPool)
        {
            if (configuredPoolSlot < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(configuredPoolSlot),
                    configuredPoolSlot,
                    "Pool slot must be zero or greater.");
            }

            returnToPool =
                configuredReturnToPool ??
                throw new ArgumentNullException(
                    nameof(configuredReturnToPool));

            PoolSlot = configuredPoolSlot;
            body = GetComponent<Rigidbody2D>();
        }

        public void Launch(
            Vector2 position,
            Vector2 velocity,
            float lifetime)
        {
            if (returnToPool == null)
            {
                throw new InvalidOperationException(
                    "Projectile must be configured before launch.");
            }

            if (lifetime <= 0f ||
                float.IsNaN(lifetime) ||
                float.IsInfinity(lifetime))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(lifetime),
                    lifetime,
                    "Projectile lifetime must be finite and greater than zero.");
            }

            if (!float.IsFinite(velocity.x) ||
                !float.IsFinite(velocity.y))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(velocity),
                    velocity,
                    "Projectile velocity must be finite.");
            }

            transform.position =
                new Vector3(position.x, position.y, 0f);

            remainingLifetime = lifetime;
            inUse = true;
            body.linearVelocity = velocity;
        }

        public void ReturnNow()
        {
            if (!inUse)
            {
                return;
            }

            inUse = false;
            body.linearVelocity = Vector2.zero;
            returnToPool(this);
        }

        private void FixedUpdate()
        {
            if (!inUse)
            {
                return;
            }

            remainingLifetime -= Time.fixedDeltaTime;

            if (remainingLifetime <= 0f)
            {
                ReturnNow();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!inUse)
            {
                return;
            }

            ProjectileRecycleZone2D recycleZone =
                other.GetComponent<ProjectileRecycleZone2D>();

            if (recycleZone != null)
            {
                ReturnNow();
            }
        }
    }
}
