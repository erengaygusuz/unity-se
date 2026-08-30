using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.ComponentPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ActorHealth))]
    public sealed class ActorHealthResetInput : MonoBehaviour
    {
        private ActorHealth actorHealth;

        private void Awake()
        {
            if (!TryGetComponent(out actorHealth))
            {
                Debug.LogError(
                    $"[{nameof(ActorHealthResetInput)}] An {nameof(ActorHealth)} component is required.",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            if (actorHealth == null || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                actorHealth.RestoreToMaximum();
            }
        }
    }
}
