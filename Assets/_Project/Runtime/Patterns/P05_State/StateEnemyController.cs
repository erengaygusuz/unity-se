using System.Collections.Generic;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class StateEnemyController : MonoBehaviour
    {
        [SerializeField]
        private Transform target;

        [SerializeField]
        private PatrolRoute patrolRoute;

        [SerializeField]
        private StateEnemyVisuals visuals;

        [Header("Ranges")]
        [SerializeField, Min(0.1f)]
        private float detectionRange = 7f;

        [SerializeField, Min(0.1f)]
        private float attackRange = 2.2f;

        [Header("Movement")]
        [SerializeField, Min(0f)]
        private float patrolSpeed = 2f;

        [SerializeField, Min(0f)]
        private float chaseSpeed = 3.8f;

        [SerializeField, Min(0.01f)]
        private float waypointTolerance = 0.25f;

        [Header("State Timing")]
        [SerializeField, Min(0f)]
        private float idleDuration = 1.5f;

        [SerializeField, Min(0.05f)]
        private float attackCooldown = 0.8f;

        private EnemyStateMachine stateMachine;
        private CharacterController characterController;
        private int patrolIndex;
        private float attackTimer;
        private Vector3 initialPosition;
        private Quaternion initialRotation;

        public EnemyStateId CurrentState =>
            stateMachine == null
                ? EnemyStateId.Idle
                : stateMachine.CurrentState;

        public float DistanceToTarget =>
            target == null
                ? float.PositiveInfinity
                : Vector3.Distance(transform.position, target.position);

        public void Configure(
            Transform targetTransform,
            PatrolRoute route,
            StateEnemyVisuals stateVisuals)
        {
            target = targetTransform;
            patrolRoute = route;
            visuals = stateVisuals;
        }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Start()
        {
            initialPosition = transform.position;
            initialRotation = transform.rotation;

            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            InitializeStateMachine();
        }

        private void Update()
        {
            if (stateMachine == null)
            {
                return;
            }

            float distance = DistanceToTarget;

            var input = new EnemyStateInput(
                target != null,
                distance,
                detectionRange,
                attackRange,
                patrolRoute != null && patrolRoute.Count >= 2);

            EnemyStateId before = stateMachine.CurrentState;

            stateMachine.Tick(input, Time.deltaTime);

            if (before != stateMachine.CurrentState)
            {
                visuals.ApplyState(stateMachine.CurrentState);
            }

            TickCurrentBehaviour(Time.deltaTime);
        }

        public void ResetDemo()
        {
            if (stateMachine == null)
            {
                return;
            }

            characterController.enabled = false;
            transform.position = initialPosition;
            transform.rotation = initialRotation;
            characterController.enabled = true;
            patrolIndex = 0;
            attackTimer = 0f;

            stateMachine.ChangeState(EnemyStateId.Idle);
            visuals.ApplyState(EnemyStateId.Idle);
        }

        private void InitializeStateMachine()
        {
            var states = new List<IEnemyState>
            {
                new IdleState(idleDuration),
                new PatrolState(),
                new ChaseState(),
                new AttackState()
            };

            stateMachine =
                new EnemyStateMachine(states, EnemyStateId.Idle);

            visuals.ApplyState(EnemyStateId.Idle);
        }

        private bool ValidateConfiguration()
        {
            if (target == null)
            {
                Debug.LogError(
                    $"[{nameof(StateEnemyController)}] A target Transform is required.",
                    this);
                return false;
            }

            if (patrolRoute == null)
            {
                Debug.LogError(
                    $"[{nameof(StateEnemyController)}] A PatrolRoute is required.",
                    this);
                return false;
            }

            if (visuals == null)
            {
                Debug.LogError(
                    $"[{nameof(StateEnemyController)}] StateEnemyVisuals are required.",
                    this);
                return false;
            }

            if (attackRange <= 0f ||
                detectionRange <= 0f ||
                attackRange >= detectionRange)
            {
                Debug.LogError(
                    $"[{nameof(StateEnemyController)}] Ranges are invalid. " +
                    $"Expected 0 < attackRange < detectionRange, received " +
                    $"{attackRange:0.##} and {detectionRange:0.##}.",
                    this);
                return false;
            }

            return true;
        }

        private void TickCurrentBehaviour(float deltaTime)
        {
            attackTimer -= deltaTime;

            switch (stateMachine.CurrentState)
            {
                case EnemyStateId.Idle:
                    FaceTargetIfDetected();
                    break;

                case EnemyStateId.Patrol:
                    Patrol(deltaTime);
                    break;

                case EnemyStateId.Chase:
                    MoveTowards(target.position, chaseSpeed, deltaTime);
                    break;

                case EnemyStateId.Attack:
                    Face(target.position);

                    if (attackTimer <= 0f)
                    {
                        visuals.TriggerAttack();
                        attackTimer = attackCooldown;
                    }
                    break;
            }
        }

        private void Patrol(float deltaTime)
        {
            if (!patrolRoute.TryGetWaypoint(
                    patrolIndex,
                    out Vector3 waypoint))
            {
                return;
            }

            MoveTowards(waypoint, patrolSpeed, deltaTime);

            if (Vector3.Distance(transform.position, waypoint) <=
                waypointTolerance)
            {
                patrolIndex =
                    (patrolIndex + 1) % patrolRoute.Count;
            }
        }

        private void MoveTowards(
            Vector3 destination,
            float speed,
            float deltaTime)
        {
            Vector3 flatDestination =
                new Vector3(
                    destination.x,
                    transform.position.y,
                    destination.z);

            Vector3 nextPosition =
                Vector3.MoveTowards(
                    transform.position,
                    flatDestination,
                    speed * deltaTime);

            Vector3 displacement =
                nextPosition - transform.position;

            characterController.Move(displacement);

            Face(flatDestination);
        }

        private void FaceTargetIfDetected()
        {
            if (target != null &&
                DistanceToTarget <= detectionRange)
            {
                Face(target.position);
            }
        }

        private void Face(Vector3 worldPosition)
        {
            Vector3 direction =
                worldPosition - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    12f * Time.deltaTime);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            Gizmos.color = new Color(1f, 0.2f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
