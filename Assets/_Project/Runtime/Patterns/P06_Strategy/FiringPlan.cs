using System;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    public sealed class FiringPlan
    {
        private readonly ShotInstruction[] instructions;

        public FiringPlan(params ShotInstruction[] shotInstructions)
        {
            if (shotInstructions == null)
            {
                throw new ArgumentNullException(nameof(shotInstructions));
            }

            if (shotInstructions.Length == 0)
            {
                throw new ArgumentException(
                    "A firing plan requires at least one instruction.",
                    nameof(shotInstructions));
            }

            instructions =
                (ShotInstruction[])shotInstructions.Clone();
        }

        public int Count => instructions.Length;

        public ShotInstruction this[int index] => instructions[index];

        public ShotInstruction[] ToArray()
        {
            return (ShotInstruction[])instructions.Clone();
        }
    }
}
