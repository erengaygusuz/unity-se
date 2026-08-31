using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public sealed class StrategyProjectile : MonoBehaviour
    {
        private Rigidbody body;
        private float remainingLifetime;
        private bool initialized;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Initialize(
            Vector3 direction,
            float speed,
            float lifetime)
        {
            if (direction.sqrMagnitude <= 0.0001f)
            {
                throw new ArgumentException(
                    "Projectile direction cannot be zero.",
                    nameof(direction));
            }

            if (speed <= 0f ||
                float.IsNaN(speed) ||
                float.IsInfinity(speed))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(speed),
                    speed,
                    "Projectile speed must be finite and greater than zero.");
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

            if (body == null)
            {
                body = GetComponent<Rigidbody>();
            }

            remainingLifetime = lifetime;
            initialized = true;

            body.linearVelocity =
                direction.normalized * speed;
        }

        private void Update()
        {
            if (!initialized)
            {
                return;
            }

            remainingLifetime -= Time.deltaTime;

            if (remainingLifetime <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}
