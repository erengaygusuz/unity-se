using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    [Serializable]
    public sealed class FantasyCombatKitFactory : ICombatKitFactory
    {
        public string FamilyName => "Fantasy Workshop";

        public CombatKitTheme Theme => CombatKitTheme.Fantasy;

        public IUnitProduct CreateUnit(CombatKitRole role)
        {
            return new FantasyUnitProduct(role);
        }

        public IWeaponProduct CreateWeapon(CombatKitRole role)
        {
            return new FantasyWeaponProduct(role);
        }

        public IAbilityProduct CreateAbility(CombatKitRole role)
        {
            return new FantasyAbilityProduct(role);
        }
    }
}
