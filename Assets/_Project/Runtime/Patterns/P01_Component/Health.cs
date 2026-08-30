using System;

namespace Fotbiler.UnityDesignPatterns.ComponentPattern
{
    public sealed class Health
    {
        public int Current { get; private set; }

        public int Maximum { get; }

        public bool IsDepleted => Current == 0;

        public float Normalized => (float)Current / Maximum;

        public Health(int maximum)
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

        public void TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    amount,
                    "Damage cannot be negative.");
            }

            Current = Math.Max(0, Current - amount);
        }

        public void RestoreToMaximum()
        {
            Current = Maximum;
        }
    }
}
