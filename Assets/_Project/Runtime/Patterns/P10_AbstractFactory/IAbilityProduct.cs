namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public interface IAbilityProduct
    {
        string DisplayName { get; }

        CombatKitTheme Theme { get; }

        CombatKitRole Role { get; }

        float CooldownSeconds { get; }

        float Radius { get; }

        AbilityVisualStyle VisualStyle { get; }
    }
}
