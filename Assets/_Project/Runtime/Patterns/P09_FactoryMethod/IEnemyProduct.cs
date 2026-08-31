namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public interface IEnemyProduct
    {
        string DisplayName { get; }

        int MaximumHealth { get; }

        float MoveSpeed { get; }

        float VisualScale { get; }

        EnemyVisualStyle VisualStyle { get; }
    }
}
