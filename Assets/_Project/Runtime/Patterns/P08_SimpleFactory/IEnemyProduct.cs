namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public interface IEnemyProduct
    {
        EnemyType Type { get; }

        string DisplayName { get; }

        int MaximumHealth { get; }

        float MoveSpeed { get; }

        float VisualScale { get; }

        EnemyVisualStyle VisualStyle { get; }
    }
}
