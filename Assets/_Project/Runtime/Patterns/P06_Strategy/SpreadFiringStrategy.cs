using System;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    public sealed class SpreadFiringStrategy : IFiringStrategy
    {
        private readonly int projectileCount;
        private readonly float totalAngle;

        public SpreadFiringStrategy(
            int projectileCount,
            float totalAngle)
        {
            if (projectileCount < 3 || projectileCount % 2 == 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(projectileCount),
                    projectileCount,
                    "Spread projectile count must be an odd number of at least three.");
            }

            if (float.IsNaN(totalAngle) ||
                float.IsInfinity(totalAngle) ||
                totalAngle <= 0f ||
                totalAngle > 180f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(totalAngle),
                    totalAngle,
                    "Total spread angle must be greater than zero and at most 180 degrees.");
            }

            this.projectileCount = projectileCount;
            this.totalAngle = totalAngle;
        }

        public FiringStrategyId Id => FiringStrategyId.Spread;

        public FiringPlan CreatePlan()
        {
            var instructions =
                new ShotInstruction[projectileCount];

            float step =
                totalAngle / (projectileCount - 1);

            float start = -totalAngle * 0.5f;

            for (int i = 0; i < projectileCount; i++)
            {
                instructions[i] =
                    new ShotInstruction(
                        start + step * i,
                        0f);
            }

            return new FiringPlan(instructions);
        }
    }
}
