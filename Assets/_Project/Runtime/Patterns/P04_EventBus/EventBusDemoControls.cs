using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    [DisallowMultipleComponent]
    public sealed class EventBusDemoControls : MonoBehaviour
    {
        [SerializeField]
        private EventBusHub hub;

        public void Configure(EventBusHub eventBusHub)
        {
            hub = eventBusHub;
        }

        private void Start()
        {
            if (hub == null)
            {
                Debug.LogError(
                    $"[{nameof(EventBusDemoControls)}] An {nameof(EventBusHub)} is required.",
                    this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (hub == null || hub.Bus == null || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                hub.Bus.Publish(new EnemyDefeatedEvent(10));
            }

            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                hub.Bus.Publish(new PlayerDamagedEvent(25));
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                hub.Bus.Publish(new DemoResetEvent());
            }
        }
    }
}
