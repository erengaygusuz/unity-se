using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    [DisallowMultipleComponent]
    public sealed class ScoreEventListener : MonoBehaviour
    {
        [SerializeField]
        private EventBusHub hub;

        [SerializeField]
        private Transform scoreMeter;

        private Vector3 initialScale;
        private bool subscribed;
        private bool started;

        public int Score { get; private set; }

        public void Configure(EventBusHub eventBusHub, Transform meter)
        {
            hub = eventBusHub;
            scoreMeter = meter;
        }

        private void Start()
        {
            started = true;

            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            initialScale = scoreMeter.localScale;
            Subscribe();
            ApplyVisual();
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

        private bool ValidateConfiguration()
        {
            if (hub == null)
            {
                Debug.LogError(
                    $"[{nameof(ScoreEventListener)}] An {nameof(EventBusHub)} is required.",
                    this);
                return false;
            }

            if (scoreMeter == null)
            {
                Debug.LogError(
                    $"[{nameof(ScoreEventListener)}] A score meter Transform is required.",
                    this);
                return false;
            }

            return true;
        }

        private void Subscribe()
        {
            if (subscribed || hub == null || hub.Bus == null)
            {
                return;
            }

            hub.Bus.Subscribe<EnemyDefeatedEvent>(OnEnemyDefeated);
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
            hub.Bus.Unsubscribe<DemoResetEvent>(OnReset);
            subscribed = false;
        }

        private void OnEnemyDefeated(EnemyDefeatedEvent eventData)
        {
            Score += eventData.Points;
            ApplyVisual();
        }

        private void OnReset(DemoResetEvent eventData)
        {
            Score = 0;
            ApplyVisual();
        }

        private void ApplyVisual()
        {
            if (scoreMeter == null)
            {
                return;
            }

            float widthMultiplier = 1f + (Score * 0.02f);
            scoreMeter.localScale = new Vector3(
                initialScale.x * widthMultiplier,
                initialScale.y,
                initialScale.z);
        }
    }
}
