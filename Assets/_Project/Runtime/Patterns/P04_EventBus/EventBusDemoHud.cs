using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    [DisallowMultipleComponent]
    public sealed class EventBusDemoHud : MonoBehaviour
    {
        [SerializeField]
        private EventBusHub hub;

        private bool subscribed;
        private bool started;
        private int enemyEvents;
        private int damageEvents;
        private string lastEvent = "None";

        public void Configure(EventBusHub eventBusHub)
        {
            hub = eventBusHub;
        }

        private void Start()
        {
            started = true;

            if (hub == null)
            {
                Debug.LogError(
                    $"[{nameof(EventBusDemoHud)}] An {nameof(EventBusHub)} is required.",
                    this);
                enabled = false;
                return;
            }

            Subscribe();
        }

        private void OnEnable()
        {
            if (started)
            {
                Subscribe();
            }
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (subscribed || hub == null || hub.Bus == null)
            {
                return;
            }

            hub.Bus.Subscribe<EnemyDefeatedEvent>(OnEnemyDefeated);
            hub.Bus.Subscribe<PlayerDamagedEvent>(OnPlayerDamaged);
            hub.Bus.Subscribe<DemoResetEvent>(OnReset);
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed || hub == null || hub.Bus == null)
            {
                return;
            }

            hub.Bus.Unsubscribe<EnemyDefeatedEvent>(OnEnemyDefeated);
            hub.Bus.Unsubscribe<PlayerDamagedEvent>(OnPlayerDamaged);
            hub.Bus.Unsubscribe<DemoResetEvent>(OnReset);
            subscribed = false;
        }

        private void OnEnemyDefeated(EnemyDefeatedEvent eventData)
        {
            enemyEvents++;
            lastEvent = $"EnemyDefeatedEvent (+{eventData.Points} points)";
        }

        private void OnPlayerDamaged(PlayerDamagedEvent eventData)
        {
            damageEvents++;
            lastEvent = $"PlayerDamagedEvent ({eventData.Amount} damage)";
        }

        private void OnReset(DemoResetEvent eventData)
        {
            enemyEvents = 0;
            damageEvents = 0;
            lastEvent = "DemoResetEvent";
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(16f, 16f, 460f, 178f), "04 — Event Bus Pattern");
            GUI.Label(new Rect(32f, 48f, 420f, 24f), "Space — Publish EnemyDefeatedEvent (+10 points)");
            GUI.Label(new Rect(32f, 72f, 420f, 24f), "D — Publish PlayerDamagedEvent (25 damage)");
            GUI.Label(new Rect(32f, 96f, 420f, 24f), "R — Publish DemoResetEvent");
            GUI.Label(new Rect(32f, 126f, 420f, 24f), $"Enemy events received: {enemyEvents}");
            GUI.Label(new Rect(32f, 148f, 420f, 24f), $"Damage events received: {damageEvents}");
            GUI.Label(new Rect(32f, 170f, 420f, 24f), $"Last event: {lastEvent}");
        }
    }
}
