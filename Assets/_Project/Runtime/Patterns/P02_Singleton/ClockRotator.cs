using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.SingletonPattern
{
    [DisallowMultipleComponent]
    public sealed class ClockRotator : MonoBehaviour
    {
        [SerializeField]
        private float degreesPerSecond = 90f;

        private Quaternion initialRotation;

        private void Awake()
        {
            initialRotation = transform.rotation;
        }

        private void Start()
        {
            if (GameClock.Instance == null)
            {
                Debug.LogError(
                    $"[{nameof(ClockRotator)}] {nameof(GameClock)}.Instance is required.",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            transform.rotation =
                initialRotation *
                Quaternion.Euler(
                    0f,
                    GameClock.Instance.ElapsedSeconds * degreesPerSecond,
                    0f);
        }
    }
}
