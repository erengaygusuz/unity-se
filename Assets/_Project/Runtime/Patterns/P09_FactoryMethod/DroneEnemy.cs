namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public sealed class DroneEnemy : IEnemyProduct
    {
        public string DisplayName => "Drone";

        public int MaximumHealth => 70;

        public float MoveSpeed => 3.8f;

        public float VisualScale => 0.86f;

        public EnemyVisualStyle VisualStyle => EnemyVisualStyle.Sphere;
    }
}
