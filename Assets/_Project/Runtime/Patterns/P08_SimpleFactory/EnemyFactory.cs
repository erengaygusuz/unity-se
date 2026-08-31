using System;

namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    /// <summary>
    /// A Simple Factory: callers ask for a product by type while the
    /// centralized factory owns the concrete-construction decision.
    /// </summary>
    public sealed class EnemyFactory
    {
        public IEnemyProduct Create(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Scout:
                    return new ScoutEnemy();

                case EnemyType.Brute:
                    return new BruteEnemy();

                case EnemyType.Drone:
                    return new DroneEnemy();

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(type),
                        type,
                        "Unsupported enemy type.");
            }
        }
    }
}
