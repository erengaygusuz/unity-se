namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    public sealed class ChaseState : IEnemyState
    {
        public EnemyStateId Id => EnemyStateId.Chase;

        public void Enter()
        {
        }

        public EnemyStateId Tick(
            EnemyStateInput input,
            float deltaTime)
        {
            if (!input.HasTarget ||
                input.DistanceToTarget > input.DetectionRange)
            {
                return input.PatrolAvailable
                    ? EnemyStateId.Patrol
                    : EnemyStateId.Idle;
            }

            if (input.IsTargetInAttackRange)
            {
                return EnemyStateId.Attack;
            }

            return Id;
        }

        public void Exit()
        {
        }
    }
}
