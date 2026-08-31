using System;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    public sealed class BurstFiringStrategy : IFiringStrategy
    {
        private readonly int shotCount;
        private readonly float interval;

        public BurstFiringStrategy(
            int shotCount,
            float interval)
        {
            if (shotCount < 2)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(shotCount),
                    shotCount,
                    "Burst shot count must be at least two.");
            }

            if (float.IsNaN(interval) ||
                float.IsInfinity(interval) ||
                interval <= 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(interval),
                    interval,
                    "Burst interval must be finite and greater than zero.");
            }

            this.shotCount = shotCount;
            this.interval = interval;
        }

        public FiringStrategyId Id => FiringStrategyId.Burst;

        public FiringPlan CreatePlan()
        {
            var instructions =
                new ShotInstruction[shotCount];

            for (int i = 0; i < shotCount; i++)
            {
                instructions[i] =
                    new ShotInstruction(
                        0f,
                        interval * i);
            }

            return new FiringPlan(instructions);
        }
    }
}
