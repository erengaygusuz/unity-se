namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    public readonly struct EnemyStateInput
    {
        public EnemyStateInput(
            bool hasTarget,
            float distanceToTarget,
            float detectionRange,
            float attackRange,
            bool patrolAvailable)
        {
            HasTarget = hasTarget;
            DistanceToTarget = distanceToTarget;
            DetectionRange = detectionRange;
            AttackRange = attackRange;
            PatrolAvailable = patrolAvailable;
        }

        public bool HasTarget { get; }

        public float DistanceToTarget { get; }

        public float DetectionRange { get; }

        public float AttackRange { get; }

        public bool PatrolAvailable { get; }

        public bool IsTargetDetected =>
            HasTarget && DistanceToTarget <= DetectionRange;

        public bool IsTargetInAttackRange =>
            HasTarget && DistanceToTarget <= AttackRange;
    }
}
