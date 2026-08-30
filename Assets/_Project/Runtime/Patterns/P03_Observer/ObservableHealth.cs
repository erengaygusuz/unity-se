using System;
using System.Collections.Generic;

namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    public sealed class ObservableHealth
    {
        private readonly List<IHealthObserver> observers = new();

        public int Current { get; private set; }
        public int Maximum { get; }
        public int ObserverCount => observers.Count;

        public ObservableHealth(int maximum)
        {
            if (maximum <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximum),
                    maximum,
                    "Maximum health must be greater than zero.");
            }

            Maximum = maximum;
            Current = maximum;
        }

        public bool Subscribe(IHealthObserver observer)
        {
            if (observer == null)
            {
                throw new ArgumentNullException(nameof(observer));
            }

            if (observers.Contains(observer))
            {
                return false;
            }

            observers.Add(observer);
            return true;
        }

        public bool Unsubscribe(IHealthObserver observer)
        {
            if (observer == null)
            {
                throw new ArgumentNullException(nameof(observer));
            }

            return observers.Remove(observer);
        }

        public void TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    amount,
                    "Damage cannot be negative.");
            }

            if (amount == 0 || Current == 0)
            {
                return;
            }

            int next = Math.Max(0, Current - amount);

            if (next == Current)
            {
                return;
            }

            Current = next;
            NotifyObservers();
        }

        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    amount,
                    "Heal amount cannot be negative.");
            }

            if (amount == 0 || Current == Maximum)
            {
                return;
            }

            int next = Math.Min(Maximum, Current + amount);

            if (next == Current)
            {
                return;
            }

            Current = next;
            NotifyObservers();
        }

        public void ResetToMaximum()
        {
            if (Current == Maximum)
            {
                return;
            }

            Current = Maximum;
            NotifyObservers();
        }

        public HealthSnapshot CreateSnapshot()
        {
            return new HealthSnapshot(Current, Maximum);
        }

        private void NotifyObservers()
        {
            HealthSnapshot snapshot = CreateSnapshot();

            for (int i = 0; i < observers.Count; i++)
            {
                observers[i].OnHealthChanged(snapshot);
            }
        }
    }
}
