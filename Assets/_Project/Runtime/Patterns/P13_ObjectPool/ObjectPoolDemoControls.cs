using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.ObjectPoolPattern
{
    public sealed class ObjectPoolDemoControls : MonoBehaviour
    {
        [SerializeField]
        private ProjectilePoolController2D controller;

        public void Configure(
            ProjectilePoolController2D configuredController)
        {
            controller = configuredController;
        }

        private void Start()
        {
            if (controller != null)
            {
                return;
            }

            Debug.LogError(
                $"[{nameof(ObjectPoolDemoControls)}] A projectile pool controller is required.",
                this);

            enabled = false;
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                controller.TryFire();
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                controller.FireBurst(6);
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                controller.ReleaseAll();
            }
        }
    }
}
