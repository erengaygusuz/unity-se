using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    [DisallowMultipleComponent]
    public sealed class ObservableHealthComponent : MonoBehaviour
    {
        [SerializeField]
        [Min(1)]
        private int maximumHealth = 100;

        private ObservableHealth health;

        public int Current => GetHealth().Current;
        public int Maximum => GetHealth().Maximum;
        public int ObserverCount => GetHealth().ObserverCount;
        public HealthSnapshot Snapshot => GetHealth().CreateSnapshot();

        private void Awake()
        {
            if (maximumHealth <= 0)
            {
                Debug.LogError(
                    $"[{nameof(ObservableHealthComponent)}] Maximum health must be greater than zero. Received: {maximumHealth}.",
                    this);

                enabled = false;
                return;
            }

            health = new ObservableHealth(maximumHealth);
        }

        public bool Subscribe(IHealthObserver observer)
        {
            bool added = GetHealth().Subscribe(observer);

            if (added)
            {
                observer.OnHealthChanged(GetHealth().CreateSnapshot());
            }

            return added;
        }

        public bool Unsubscribe(IHealthObserver observer)
        {
            return GetHealth().Unsubscribe(observer);
        }

        public void TakeDamage(int amount)
        {
            GetHealth().TakeDamage(amount);
        }

        public void Heal(int amount)
        {
            GetHealth().Heal(amount);
        }

        public void ResetToMaximum()
        {
            GetHealth().ResetToMaximum();
        }

        private ObservableHealth GetHealth()
        {
            if (health == null)
            {
                throw new InvalidOperationException(
                    $"{nameof(ObservableHealthComponent)} has not been initialized.");
            }

            return health;
        }
    }
}
