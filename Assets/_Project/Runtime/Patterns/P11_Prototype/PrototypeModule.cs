using System;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public sealed class PrototypeModule : IPrototype<PrototypeModule>
    {
        public PrototypeModule(
            string displayName,
            int power)
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                throw new ArgumentException(
                    "Module display name is required.",
                    nameof(displayName));
            }

            if (power <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(power),
                    power,
                    "Module power must be greater than zero.");
            }

            DisplayName = displayName;
            Power = power;
        }

        public string DisplayName { get; }

        public int Power { get; private set; }

        public PrototypeModule Clone()
        {
            return new PrototypeModule(
                DisplayName,
                Power);
        }

        public void Upgrade(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    amount,
                    "Upgrade amount must be greater than zero.");
            }

            Power = checked(Power + amount);
        }
    }
}
