using System;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    public readonly struct EnemyDefeatedEvent
    {
        public EnemyDefeatedEvent(int points)
        {
            if (points <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(points),
                    points,
                    "Points must be greater than zero.");
            }

            Points = points;
        }

        public int Points { get; }
    }
}
