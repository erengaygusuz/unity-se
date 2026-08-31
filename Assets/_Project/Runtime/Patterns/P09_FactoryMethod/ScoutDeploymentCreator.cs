using System;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    [Serializable]
    public sealed class ScoutDeploymentCreator : EnemyDeploymentCreator
    {
        public override string CreatorName => "Scout Creator";

        protected override IEnemyProduct CreateEnemy()
        {
            return new ScoutEnemy();
        }
    }
}
