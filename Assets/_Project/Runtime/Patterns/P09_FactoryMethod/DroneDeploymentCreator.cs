using System;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    [Serializable]
    public sealed class DroneDeploymentCreator : EnemyDeploymentCreator
    {
        public override string CreatorName => "Drone Creator";

        protected override IEnemyProduct CreateEnemy()
        {
            return new DroneEnemy();
        }
    }
}
