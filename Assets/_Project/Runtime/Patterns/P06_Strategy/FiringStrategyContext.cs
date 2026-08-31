using System;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    public sealed class FiringStrategyContext
    {
        private IFiringStrategy strategy;

        public FiringStrategyContext(IFiringStrategy initialStrategy)
        {
            strategy =
                initialStrategy ??
                throw new ArgumentNullException(nameof(initialStrategy));
        }

        public FiringStrategyId CurrentStrategyId => strategy.Id;

        public bool SetStrategy(IFiringStrategy nextStrategy)
        {
            if (nextStrategy == null)
            {
                throw new ArgumentNullException(nameof(nextStrategy));
            }

            if (ReferenceEquals(strategy, nextStrategy))
            {
                return false;
            }

            strategy = nextStrategy;
            return true;
        }

        public FiringPlan CreatePlan()
        {
            return strategy.CreatePlan();
        }
    }
}
