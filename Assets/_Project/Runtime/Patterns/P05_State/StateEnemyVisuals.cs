using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    [DisallowMultipleComponent]
    public sealed class StateEnemyVisuals : MonoBehaviour
    {
        [SerializeField]
        private Transform visualRoot;

        [SerializeField]
        private Renderer bodyRenderer;

        [SerializeField]
        private Light stateLight;

        [SerializeField]
        private TrailRenderer chaseTrail;

        [SerializeField]
        private ParticleSystem attackParticles;

        [SerializeField]
        private AnimationCurve hoverCurve =
            AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [SerializeField, Min(0f)]
        private float hoverAmplitude = 0.18f;

        [SerializeField, Min(0.01f)]
        private float hoverPeriod = 1.6f;

        private Vector3 baseLocalPosition;
        private EnemyStateId currentState;

        public bool IsChaseTrailActive =>
            chaseTrail != null && chaseTrail.emitting;

        public EnemyStateId CurrentState => currentState;

        public void Configure(
            Transform root,
            Renderer renderer,
            Light light,
            TrailRenderer trail,
            ParticleSystem particles)
        {
            visualRoot = root;
            bodyRenderer = renderer;
            stateLight = light;
            chaseTrail = trail;
            attackParticles = particles;

            if (visualRoot != null)
            {
                baseLocalPosition = visualRoot.localPosition;
            }
        }

        private void Awake()
        {
            if (visualRoot != null)
            {
                baseLocalPosition = visualRoot.localPosition;
            }
        }

        private void Update()
        {
            if (visualRoot == null || hoverPeriod <= 0f)
            {
                return;
            }

            float normalized =
                Mathf.Repeat(Time.time / hoverPeriod, 1f);

            float curveValue = hoverCurve.Evaluate(normalized);
            float centered = (curveValue - 0.5f) * 2f;

            visualRoot.localPosition =
                baseLocalPosition +
                Vector3.up * (centered * hoverAmplitude);

            if (stateLight != null)
            {
                float stateBoost =
                    currentState == EnemyStateId.Attack ? 1.5f : 1f;

                stateLight.intensity =
                    stateBoost * Mathf.Lerp(1.2f, 2.4f, curveValue);
            }
        }

        public void ApplyState(EnemyStateId state)
        {
            currentState = state;

            if (chaseTrail != null)
            {
                chaseTrail.emitting =
                    state == EnemyStateId.Chase;
            }

            Color color = GetStateColor(state);

            if (bodyRenderer != null &&
                bodyRenderer.material != null)
            {
                bodyRenderer.material.color = color;
            }

            if (stateLight != null)
            {
                stateLight.color = color;
            }
        }

        public void TriggerAttack()
        {
            if (attackParticles == null)
            {
                return;
            }

            attackParticles.Emit(18);
        }

        private static Color GetStateColor(EnemyStateId state)
        {
            switch (state)
            {
                case EnemyStateId.Idle:
                    return new Color(0.35f, 0.65f, 1f);

                case EnemyStateId.Patrol:
                    return new Color(0.25f, 0.9f, 0.45f);

                case EnemyStateId.Chase:
                    return new Color(1f, 0.75f, 0.2f);

                case EnemyStateId.Attack:
                    return new Color(1f, 0.2f, 0.15f);

                default:
                    return Color.white;
            }
        }
    }
}
