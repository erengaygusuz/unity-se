using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.SingletonPattern
{
    [DisallowMultipleComponent]
    public sealed class GameClock : MonoBehaviour
    {
        [SerializeField]
        [Min(0f)]
        private float initialTimeScale = 1f;

        private SimulationClock clock;

        public static GameClock Instance { get; private set; }

        public float ElapsedSeconds => clock?.ElapsedSeconds ?? 0f;

        public float TimeScale => clock?.TimeScale ?? 0f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError(
                    $"[{nameof(GameClock)}] Duplicate singleton detected. Only one {nameof(GameClock)} may exist.",
                    this);

                enabled = false;
                Destroy(gameObject);
                return;
            }

            if (initialTimeScale < 0f)
            {
                Debug.LogError(
                    $"[{nameof(GameClock)}] Initial time scale cannot be negative. Received: {initialTimeScale}.",
                    this);

                enabled = false;
                return;
            }

            Instance = this;
            clock = new SimulationClock(initialTimeScale);

            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            clock?.Tick(Time.deltaTime);
        }

        public void SetTimeScale(float timeScale)
        {
            if (clock == null)
            {
                Debug.LogError(
                    $"[{nameof(GameClock)}] Cannot change time scale before the clock is initialized.",
                    this);

                return;
            }

            clock.SetTimeScale(timeScale);
        }

        public void ResetClock()
        {
            if (clock == null)
            {
                Debug.LogError(
                    $"[{nameof(GameClock)}] Cannot reset before the clock is initialized.",
                    this);

                return;
            }

            clock.Reset();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
