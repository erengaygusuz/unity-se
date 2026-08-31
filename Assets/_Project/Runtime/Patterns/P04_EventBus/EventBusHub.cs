using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    [DisallowMultipleComponent]
    public sealed class EventBusHub : MonoBehaviour
    {
        public GameEventBus Bus { get; private set; }

        private void Awake()
        {
            Bus = new GameEventBus();
        }

        private void OnDestroy()
        {
            if (Bus != null)
            {
                Bus.Clear();
            }
        }
    }
}
