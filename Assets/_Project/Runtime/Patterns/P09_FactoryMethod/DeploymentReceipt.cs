using System;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public sealed class DeploymentReceipt
    {
        public DeploymentReceipt(
            int sequence,
            string creatorName,
            IEnemyProduct product)
        {
            if (sequence <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(sequence),
                    sequence,
                    "Deployment sequence must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(creatorName))
            {
                throw new ArgumentException(
                    "Creator name is required.",
                    nameof(creatorName));
            }

            Product =
                product ??
                throw new ArgumentNullException(nameof(product));

            Sequence = sequence;
            CreatorName = creatorName;
        }

        public int Sequence { get; }

        public string CreatorName { get; }

        public IEnemyProduct Product { get; }
    }
}
