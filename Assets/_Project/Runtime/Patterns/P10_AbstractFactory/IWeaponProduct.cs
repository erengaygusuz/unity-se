namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public interface IWeaponProduct
    {
        string DisplayName { get; }

        CombatKitTheme Theme { get; }

        CombatKitRole Role { get; }

        int Power { get; }

        float Range { get; }

        WeaponVisualStyle VisualStyle { get; }
    }
}
