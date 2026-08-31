using System;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    public readonly struct ShotInstruction
    {
        public ShotInstruction(float angleOffset, float delay)
        {
            if (float.IsNaN(angleOffset) || float.IsInfinity(angleOffset))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(angleOffset),
                    angleOffset,
                    "Angle offset must be finite.");
            }

            if (float.IsNaN(delay) ||
                float.IsInfinity(delay) ||
                delay < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(delay),
                    delay,
                    "Delay must be finite and non-negative.");
            }

            AngleOffset = angleOffset;
            Delay = delay;
        }

        public float AngleOffset { get; }

        public float Delay { get; }
    }
}
