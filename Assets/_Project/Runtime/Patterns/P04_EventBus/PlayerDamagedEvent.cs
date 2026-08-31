using System;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    public readonly struct PlayerDamagedEvent
    {
        public PlayerDamagedEvent(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    amount,
                    "Damage amount must be greater than zero.");
            }

            Amount = amount;
        }

        public int Amount { get; }
    }
}
