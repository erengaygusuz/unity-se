using System;

namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    public sealed class IdleState : IEnemyState
    {
        private readonly float idleDuration;
        private float elapsed;

        public IdleState(float idleDuration)
        {
            if (idleDuration < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(idleDuration),
                    idleDuration,
                    "Idle duration cannot be negative.");
            }

            this.idleDuration = idleDuration;
        }

        public EnemyStateId Id => EnemyStateId.Idle;

        public void Enter()
        {
            elapsed = 0f;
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

            elapsed += deltaTime;

            if (input.PatrolAvailable && elapsed >= idleDuration)
            {
                return EnemyStateId.Patrol;
            }

            return Id;
        }

        public void Exit()
        {
        }
    }
}
