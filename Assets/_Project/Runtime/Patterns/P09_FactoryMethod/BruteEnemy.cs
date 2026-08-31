namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public sealed class BruteEnemy : IEnemyProduct
    {
        public string DisplayName => "Brute";

        public int MaximumHealth => 140;

        public float MoveSpeed => 2.2f;

        public float VisualScale => 1.15f;

        public EnemyVisualStyle VisualStyle => EnemyVisualStyle.Cube;
    }
}
