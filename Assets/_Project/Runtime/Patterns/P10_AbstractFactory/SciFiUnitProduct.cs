using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class SciFiUnitProduct : IUnitProduct
    {
        public SciFiUnitProduct(CombatKitRole role)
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
                        return "Marine";

                    case CombatKitRole.Ranged:
                        return "Sniper";

                    case CombatKitRole.Support:
                        return "Medic";

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi unit role.");
                }
            }
        }

        public CombatKitTheme Theme => CombatKitTheme.SciFi;

        public CombatKitRole Role { get; }

        public int MaximumHealth
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 130;

                    case CombatKitRole.Ranged:
                        return 70;

                    case CombatKitRole.Support:
                        return 95;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi unit role.");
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
                        return 1.02f;

                    case CombatKitRole.Ranged:
                        return 0.82f;

                    case CombatKitRole.Support:
                        return 0.9f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi unit role.");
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
                        return UnitVisualStyle.Capsule;

                    case CombatKitRole.Ranged:
                        return UnitVisualStyle.Cube;

                    case CombatKitRole.Support:
                        return UnitVisualStyle.Sphere;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi unit role.");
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
