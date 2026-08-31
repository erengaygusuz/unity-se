using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class SciFiAbilityProduct : IAbilityProduct
    {
        public SciFiAbilityProduct(CombatKitRole role)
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
                        return "Barrier Field";

                    case CombatKitRole.Ranged:
                        return "Target Scan";

                    case CombatKitRole.Support:
                        return "Stim Field";

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi ability role.");
                }
            }
        }

        public CombatKitTheme Theme => CombatKitTheme.SciFi;

        public CombatKitRole Role { get; }

        public float CooldownSeconds
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 7f;

                    case CombatKitRole.Ranged:
                        return 5f;

                    case CombatKitRole.Support:
                        return 9f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi ability role.");
                }
            }
        }

        public float Radius
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 3.8f;

                    case CombatKitRole.Ranged:
                        return 6f;

                    case CombatKitRole.Support:
                        return 4.6f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi ability role.");
                }
            }
        }

        public AbilityVisualStyle VisualStyle
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return AbilityVisualStyle.Shield;

                    case CombatKitRole.Ranged:
                        return AbilityVisualStyle.Scan;

                    case CombatKitRole.Support:
                        return AbilityVisualStyle.Stim;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported sci-fi ability role.");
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
