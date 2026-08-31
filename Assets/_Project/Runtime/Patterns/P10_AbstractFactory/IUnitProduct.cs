namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public interface IUnitProduct
    {
        string DisplayName { get; }

        CombatKitTheme Theme { get; }

        CombatKitRole Role { get; }

        int MaximumHealth { get; }

        float VisualScale { get; }

        UnitVisualStyle VisualStyle { get; }
    }
}
