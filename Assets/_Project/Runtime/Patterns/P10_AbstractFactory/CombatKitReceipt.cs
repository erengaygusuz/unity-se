using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class CombatKitReceipt
    {
        public CombatKitReceipt(
            int sequence,
            string factoryName,
            IUnitProduct unit,
            IWeaponProduct weapon,
            IAbilityProduct ability)
        {
            if (sequence <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(sequence),
                    sequence,
                    "Combat kit sequence must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(factoryName))
            {
                throw new ArgumentException(
                    "Factory name is required.",
                    nameof(factoryName));
            }

            Unit =
                unit ??
                throw new ArgumentNullException(nameof(unit));

            Weapon =
                weapon ??
                throw new ArgumentNullException(nameof(weapon));

            Ability =
                ability ??
                throw new ArgumentNullException(nameof(ability));

            EnsureCompatibleFamily(Unit, Weapon, Ability);

            Sequence = sequence;
            FactoryName = factoryName;
            Theme = Unit.Theme;
            Role = Unit.Role;
        }

        public int Sequence { get; }

        public string FactoryName { get; }

        public CombatKitTheme Theme { get; }

        public CombatKitRole Role { get; }

        public IUnitProduct Unit { get; }

        public IWeaponProduct Weapon { get; }

        public IAbilityProduct Ability { get; }

        private static void EnsureCompatibleFamily(
            IUnitProduct unit,
            IWeaponProduct weapon,
            IAbilityProduct ability)
        {
            if (weapon.Theme != unit.Theme ||
                ability.Theme != unit.Theme)
            {
                throw new InvalidOperationException(
                    "Abstract factory created an incompatible kit theme.");
            }

            if (weapon.Role != unit.Role ||
                ability.Role != unit.Role)
            {
                throw new InvalidOperationException(
                    "Abstract factory created an incompatible kit role.");
            }
        }
    }
}
