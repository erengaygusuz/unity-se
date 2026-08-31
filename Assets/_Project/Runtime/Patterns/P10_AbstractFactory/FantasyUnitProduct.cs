using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class FantasyUnitProduct : IUnitProduct
    {
        public FantasyUnitProduct(CombatKitRole role)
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
                        return "Knight";

                    case CombatKitRole.Ranged:
                        return "Archer";

                    case CombatKitRole.Support:
                        return "Cleric";

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy unit role.");
                }
            }
        }

        public CombatKitTheme Theme => CombatKitTheme.Fantasy;

        public CombatKitRole Role { get; }

        public int MaximumHealth
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 150;

                    case CombatKitRole.Ranged:
                        return 75;

                    case CombatKitRole.Support:
                        return 90;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy unit role.");
                }
            }
        }

        public float VisualScale
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 1.12f;

                    case CombatKitRole.Ranged:
                        return 0.86f;

                    case CombatKitRole.Support:
                        return 0.94f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy unit role.");
                }
            }
        }

        public UnitVisualStyle VisualStyle
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return UnitVisualStyle.Cube;

                    case CombatKitRole.Ranged:
                        return UnitVisualStyle.Capsule;

                    case CombatKitRole.Support:
                        return UnitVisualStyle.Sphere;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy unit role.");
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
