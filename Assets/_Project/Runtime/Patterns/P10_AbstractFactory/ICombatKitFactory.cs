namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public interface ICombatKitFactory
    {
        string FamilyName { get; }

        CombatKitTheme Theme { get; }

        IUnitProduct CreateUnit(CombatKitRole role);

        IWeaponProduct CreateWeapon(CombatKitRole role);

        IAbilityProduct CreateAbility(CombatKitRole role);
    }
}
