using System;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    [Serializable]
    public sealed class BruteDeploymentCreator : EnemyDeploymentCreator
    {
        public override string CreatorName => "Brute Creator";

        protected override IEnemyProduct CreateEnemy()
        {
            return new BruteEnemy();
        }
    }
}
