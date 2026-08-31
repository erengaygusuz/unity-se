namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    public sealed class PrecisionFiringStrategy : IFiringStrategy
    {
        public FiringStrategyId Id => FiringStrategyId.Precision;

        public FiringPlan CreatePlan()
        {
            return new FiringPlan(
                new ShotInstruction(0f, 0f));
        }
    }
}
