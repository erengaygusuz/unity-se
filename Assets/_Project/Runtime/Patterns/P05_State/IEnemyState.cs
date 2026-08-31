namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    public interface IEnemyState
    {
        EnemyStateId Id { get; }

        void Enter();

        EnemyStateId Tick(EnemyStateInput input, float deltaTime);

        void Exit();
    }
}
