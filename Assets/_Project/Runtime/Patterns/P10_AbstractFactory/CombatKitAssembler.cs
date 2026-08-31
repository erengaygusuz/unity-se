using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class CombatKitAssembler
    {
        private readonly ICombatKitFactory factory;

        public CombatKitAssembler(ICombatKitFactory factory)
        {
            this.factory =
                factory ??
                throw new ArgumentNullException(nameof(factory));
        }

        public CombatKitReceipt Assemble(
            CombatKitRole role,
            int sequence)
        {
            if (!Enum.IsDefined(typeof(CombatKitRole), role))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(role),
                    role,
                    "Unsupported combat kit role.");
            }

            if (sequence <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(sequence),
                    sequence,
                    "Combat kit sequence must be greater than zero.");
            }

            IUnitProduct unit =
                factory.CreateUnit(role);

            IWeaponProduct weapon =
                factory.CreateWeapon(role);

            IAbilityProduct ability =
                factory.CreateAbility(role);

            var receipt = new CombatKitReceipt(
                sequence,
                factory.FamilyName,
                unit,
                weapon,
                ability);

            if (receipt.Theme != factory.Theme)
            {
                throw new InvalidOperationException(
                    "Abstract factory products do not match the factory's declared theme.");
            }

            return receipt;
        }
    }
}
