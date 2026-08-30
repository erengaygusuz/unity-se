using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.SingletonPattern
{
    [DisallowMultipleComponent]
    public sealed class ClockPulse : MonoBehaviour
    {
        [SerializeField]
        [Min(0f)]
        private float amplitude = 0.35f;

        [SerializeField]
        [Min(0f)]
        private float frequency = 2f;

        private Vector3 initialScale;

        private void Awake()
        {
            initialScale = transform.localScale;
        }

        private void Start()
        {
            if (GameClock.Instance == null)
            {
                Debug.LogError(
                    $"[{nameof(ClockPulse)}] {nameof(GameClock)}.Instance is required.",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            float pulse =
                1f +
                Mathf.Sin(GameClock.Instance.ElapsedSeconds * frequency) *
                amplitude;

            transform.localScale = initialScale * pulse;
        }
    }
}
