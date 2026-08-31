using System;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    [Serializable]
    public abstract class EnemyDeploymentCreator
    {
        public abstract string CreatorName { get; }

        public DeploymentReceipt Deploy(int sequence)
        {
            if (sequence <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(sequence),
                    sequence,
                    "Deployment sequence must be greater than zero.");
            }

            IEnemyProduct product =
                CreateEnemy();

            if (product == null)
            {
                throw new InvalidOperationException(
                    $"[{GetType().Name}] Factory method returned null.");
            }

            return new DeploymentReceipt(
                sequence,
                CreatorName,
                product);
        }

        protected abstract IEnemyProduct CreateEnemy();
    }
}
