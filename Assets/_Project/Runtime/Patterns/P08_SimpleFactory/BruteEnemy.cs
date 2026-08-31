namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public sealed class BruteEnemy : IEnemyProduct
    {
        public EnemyType Type => EnemyType.Brute;

        public string DisplayName => "Brute";

        public int MaximumHealth => 140;

        public float MoveSpeed => 2.2f;

        public float VisualScale => 1.15f;

        public EnemyVisualStyle VisualStyle => EnemyVisualStyle.Cube;
    }
}
