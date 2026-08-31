using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.EventBusPattern
{
    [DisallowMultipleComponent]
    public sealed class DamageEventListener : MonoBehaviour
    {
        [SerializeField]
        private EventBusHub hub;

        [SerializeField]
        private Renderer targetRenderer;

        private readonly Color damagedColor = new Color(0.90f, 0.20f, 0.15f);
        private Color initialColor;
        private Vector3 initialScale;
        private bool subscribed;
        private bool started;

        public int TotalDamage { get; private set; }

        public void Configure(EventBusHub eventBusHub, Renderer renderer)
        {
            hub = eventBusHub;
            targetRenderer = renderer;
        }

        private void Start()
        {
            started = true;

            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            initialColor = targetRenderer.material.color;
            initialScale = transform.localScale;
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
                    $"[{nameof(DamageEventListener)}] An {nameof(EventBusHub)} is required.",
                    this);
                return false;
            }

            if (targetRenderer == null)
            {
                Debug.LogError(
                    $"[{nameof(DamageEventListener)}] A target Renderer is required.",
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

            hub.Bus.Unsubscribe<PlayerDamagedEvent>(OnPlayerDamaged);
            hub.Bus.Unsubscribe<DemoResetEvent>(OnReset);
            subscribed = false;
        }

        private void OnPlayerDamaged(PlayerDamagedEvent eventData)
        {
            TotalDamage += eventData.Amount;
            ApplyVisual();
        }

        private void OnReset(DemoResetEvent eventData)
        {
            TotalDamage = 0;
            ApplyVisual();
        }

        private void ApplyVisual()
        {
            if (targetRenderer == null)
            {
                return;
            }

            float intensity = Mathf.Clamp01(TotalDamage / 100f);
            targetRenderer.material.color = Color.Lerp(
                initialColor,
                damagedColor,
                intensity);

            float scaleMultiplier = 1f + (intensity * 0.5f);
            transform.localScale = initialScale * scaleMultiplier;
        }
    }
}
