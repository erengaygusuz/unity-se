using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    [Serializable]
    public sealed class SciFiCombatKitFactory : ICombatKitFactory
    {
        public string FamilyName => "Sci-Fi Lab";

        public CombatKitTheme Theme => CombatKitTheme.SciFi;

        public IUnitProduct CreateUnit(CombatKitRole role)
        {
            return new SciFiUnitProduct(role);
        }

        public IWeaponProduct CreateWeapon(CombatKitRole role)
        {
            return new SciFiWeaponProduct(role);
        }

        public IAbilityProduct CreateAbility(CombatKitRole role)
        {
            return new SciFiAbilityProduct(role);
        }
    }
}
