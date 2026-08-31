namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    public sealed class AttackState : IEnemyState
    {
        public EnemyStateId Id => EnemyStateId.Attack;

        public void Enter()
        {
        }

        public EnemyStateId Tick(
            EnemyStateInput input,
            float deltaTime)
        {
            if (!input.HasTarget)
            {
                return input.PatrolAvailable
                    ? EnemyStateId.Patrol
                    : EnemyStateId.Idle;
            }

            if (input.DistanceToTarget > input.AttackRange)
            {
                if (input.DistanceToTarget <= input.DetectionRange)
                {
                    return EnemyStateId.Chase;
                }

                return input.PatrolAvailable
                    ? EnemyStateId.Patrol
                    : EnemyStateId.Idle;
            }

            return Id;
        }

        public void Exit()
        {
        }
    }
}
