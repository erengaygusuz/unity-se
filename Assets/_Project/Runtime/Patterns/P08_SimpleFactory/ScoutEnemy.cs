namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public sealed class ScoutEnemy : IEnemyProduct
    {
        public EnemyType Type => EnemyType.Scout;

        public string DisplayName => "Scout";

        public int MaximumHealth => 40;

        public float MoveSpeed => 5.5f;

        public float VisualScale => 0.72f;

        public EnemyVisualStyle VisualStyle => EnemyVisualStyle.Capsule;
    }
}
