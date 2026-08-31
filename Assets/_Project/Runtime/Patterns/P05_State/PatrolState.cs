namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    public sealed class PatrolState : IEnemyState
    {
        public EnemyStateId Id => EnemyStateId.Patrol;

        public void Enter()
        {
        }

        public EnemyStateId Tick(
            EnemyStateInput input,
            float deltaTime)
        {
            if (input.IsTargetInAttackRange)
            {
                return EnemyStateId.Attack;
            }

            if (input.IsTargetDetected)
            {
                return EnemyStateId.Chase;
            }

            return Id;
        }

        public void Exit()
        {
        }
    }
}
