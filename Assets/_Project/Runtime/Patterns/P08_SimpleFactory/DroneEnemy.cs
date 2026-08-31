namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public sealed class DroneEnemy : IEnemyProduct
    {
        public EnemyType Type => EnemyType.Drone;

        public string DisplayName => "Drone";

        public int MaximumHealth => 70;

        public float MoveSpeed => 3.8f;

        public float VisualScale => 0.86f;

        public EnemyVisualStyle VisualStyle => EnemyVisualStyle.Sphere;
    }
}
