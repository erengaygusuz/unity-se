using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class FantasyWeaponProduct : IWeaponProduct
    {
        public FantasyWeaponProduct(CombatKitRole role)
        {
            Role = ValidateRole(role);
        }

        public string DisplayName
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return "Sword";

                    case CombatKitRole.Ranged:
                        return "Longbow";

                    case CombatKitRole.Support:
                        return "Blessed Staff";

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy weapon role.");
                }
            }
        }

        public CombatKitTheme Theme => CombatKitTheme.Fantasy;

        public CombatKitRole Role { get; }

        public int Power
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 36;

                    case CombatKitRole.Ranged:
                        return 28;

                    case CombatKitRole.Support:
                        return 14;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy weapon role.");
                }
            }
        }

        public float Range
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 2f;

                    case CombatKitRole.Ranged:
                        return 9f;

                    case CombatKitRole.Support:
                        return 6f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy weapon role.");
                }
            }
        }

        public WeaponVisualStyle VisualStyle
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return WeaponVisualStyle.Blade;

                    case CombatKitRole.Ranged:
                        return WeaponVisualStyle.Bow;

                    case CombatKitRole.Support:
                        return WeaponVisualStyle.Staff;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy weapon role.");
                }
            }
        }

        private static CombatKitRole ValidateRole(CombatKitRole role)
        {
            if (!Enum.IsDefined(typeof(CombatKitRole), role))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(role),
                    role,
                    "Unsupported combat kit role.");
            }

            return role;
        }
    }
}
