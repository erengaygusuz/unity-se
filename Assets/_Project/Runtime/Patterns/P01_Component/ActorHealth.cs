using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ComponentPattern
{
    [DisallowMultipleComponent]
    public sealed class ActorHealth : MonoBehaviour
    {
        [SerializeField]
        [Min(1)]
        private int maximumHealth = 100;

        private Health health;

        public int Current => GetHealth().Current;

        public int Maximum => GetHealth().Maximum;

        public bool IsDepleted => GetHealth().IsDepleted;

        public float Normalized => GetHealth().Normalized;

        private void Awake()
        {
            if (maximumHealth <= 0)
            {
                Debug.LogError(
                    $"[{nameof(ActorHealth)}] Maximum health must be greater than zero. Received: {maximumHealth}.",
                    this);

                enabled = false;
                return;
            }

            health = new Health(maximumHealth);
        }

        public void TakeDamage(int amount)
        {
            GetHealth().TakeDamage(amount);
        }

        public void RestoreToMaximum()
        {
            GetHealth().RestoreToMaximum();
        }

        private Health GetHealth()
        {
            if (health == null)
            {
                throw new InvalidOperationException(
                    $"{nameof(ActorHealth)} has not been initialized.");
            }

            return health;
        }
    }
}
