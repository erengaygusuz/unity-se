using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public sealed class PrototypeDemoControls : MonoBehaviour
    {
        [SerializeField]
        private PrototypeCloneLab cloneLab;

        public void Configure(PrototypeCloneLab configuredCloneLab)
        {
            cloneLab = configuredCloneLab;
        }

        private void Start()
        {
            if (cloneLab != null)
            {
                return;
            }

            Debug.LogError(
                $"[{nameof(PrototypeDemoControls)}] A clone lab is required.",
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
                cloneLab.TryClone(
                    PrototypeSource.SwiftScout,
                    out _);
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                cloneLab.TryClone(
                    PrototypeSource.BulwarkGuardian,
                    out _);
            }

            if (Keyboard.current.uKey.wasPressedThisFrame)
            {
                cloneLab.TryUpgradeLatestClone(5);
            }

            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                cloneLab.ClearClones();
            }
        }
    }
}
