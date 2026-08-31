using System;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class FantasyAbilityProduct : IAbilityProduct
    {
        public FantasyAbilityProduct(CombatKitRole role)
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
                        return "Guard Aura";

                    case CombatKitRole.Ranged:
                        return "Arrow Volley";

                    case CombatKitRole.Support:
                        return "Healing Circle";

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy ability role.");
                }
            }
        }

        public CombatKitTheme Theme => CombatKitTheme.Fantasy;

        public CombatKitRole Role { get; }

        public float CooldownSeconds
        {
            get
            {
                switch (Role)
                {
                    case CombatKitRole.Frontline:
                        return 8f;

                    case CombatKitRole.Ranged:
                        return 6f;

                    case CombatKitRole.Support:
                        return 10f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy ability role.");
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
                        return 3.5f;

                    case CombatKitRole.Ranged:
                        return 4.5f;

                    case CombatKitRole.Support:
                        return 5f;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy ability role.");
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
                        return AbilityVisualStyle.Volley;

                    case CombatKitRole.Support:
                        return AbilityVisualStyle.Heal;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(Role),
                            Role,
                            "Unsupported fantasy ability role.");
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
