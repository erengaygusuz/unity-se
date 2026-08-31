using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class SciFiWeaponProduct : IWeaponProduct
    {
        public SciFiWeaponProduct(CombatKitRole role)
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
                        return "Pulse Blade";

                    case CombatKitRole.Ranged:
                        return "Rail Rifle";

                    case CombatKitRole.Support:
                        return "Repair Tool";

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi weapon role.");
                }
            }
        }

        public CombatKitTheme Theme => CombatKitTheme.SciFi;

        public CombatKitRole Role { get; }

        public int Power
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 34;

                    case CombatKitRole.Ranged:
                        return 42;

                    case CombatKitRole.Support:
                        return 12;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi weapon role.");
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
                        return 2.4f;

                    case CombatKitRole.Ranged:
                        return 12f;

                    case CombatKitRole.Support:
                        return 5.5f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi weapon role.");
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
                        return WeaponVisualStyle.Rifle;

                    case CombatKitRole.Support:
                        return WeaponVisualStyle.Tool;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi weapon role.");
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
