using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    [DisallowMultipleComponent]
    public sealed class StrategyDemoControls : MonoBehaviour
    {
        [SerializeField]
        private StrategyWeaponController weapon;

        public void Configure(StrategyWeaponController strategyWeapon)
        {
            weapon = strategyWeapon;
        }

        private void Start()
        {
            if (weapon == null)
            {
                Debug.LogError(
                    $"[{nameof(StrategyDemoControls)}] A StrategyWeaponController is required.",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            if (weapon == null || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                weapon.SelectStrategy(FiringStrategyId.Precision);
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                weapon.SelectStrategy(FiringStrategyId.Spread);
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                weapon.SelectStrategy(FiringStrategyId.Burst);
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                weapon.Fire();
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                weapon.ResetTargets();
            }
        }
    }
}
