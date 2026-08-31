using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class AbstractFactoryDemoControls : MonoBehaviour
    {
        [SerializeField]
        private AbstractFactoryFamilyStation fantasyStation;

        [SerializeField]
        private AbstractFactoryFamilyStation sciFiStation;

        public void Configure(
            AbstractFactoryFamilyStation configuredFantasyStation,
            AbstractFactoryFamilyStation configuredSciFiStation)
        {
            fantasyStation = configuredFantasyStation;
            sciFiStation = configuredSciFiStation;
        }

        private void Start()
        {
            if (fantasyStation != null &&
                sciFiStation != null)
            {
                return;
            }

            Debug.LogError(
                $"[{nameof(AbstractFactoryDemoControls)}] Fantasy and Sci-Fi family stations are required.",
                this);

            enabled = false;
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                AssembleBoth(CombatKitRole.Frontline);
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                AssembleBoth(CombatKitRole.Ranged);
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                AssembleBoth(CombatKitRole.Support);
            }

            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                fantasyStation.ClearActiveKit();
                sciFiStation.ClearActiveKit();
            }
        }

        private void AssembleBoth(CombatKitRole role)
        {
            fantasyStation.TryAssemble(role, out _);
            sciFiStation.TryAssemble(role, out _);
        }
    }
}
