using System;

namespace Fotbiler.UnityDesignPatterns.SingletonPattern
{
    public sealed class SimulationClock
    {
        public float ElapsedSeconds { get; private set; }

        public float TimeScale { get; private set; }

        public SimulationClock(float timeScale = 1f)
        {
            SetTimeScale(timeScale);
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deltaTime),
                    deltaTime,
                    "Delta time cannot be negative.");
            }

            ElapsedSeconds += deltaTime * TimeScale;
        }

        public void SetTimeScale(float timeScale)
        {
            if (timeScale < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(timeScale),
                    timeScale,
                    "Time scale cannot be negative.");
            }

            TimeScale = timeScale;
        }

        public void Reset()
        {
            ElapsedSeconds = 0f;
        }
    }
}
