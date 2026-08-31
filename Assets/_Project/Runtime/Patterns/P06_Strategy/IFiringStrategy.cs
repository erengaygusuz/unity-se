namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    public interface IFiringStrategy
    {
        FiringStrategyId Id { get; }

        FiringPlan CreatePlan();
    }
}
