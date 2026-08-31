using System;
using System.Collections.Generic;
using Fotbiler.UnityDesignPatterns.StatePattern;
using NUnit.Framework;

namespace Fotbiler.UnityDesignPatterns.Tests.StatePattern
{
    public sealed class EnemyStateMachineTests
    {
        private sealed class TrackingState : IEnemyState
        {
            private readonly Func<EnemyStateInput, float, EnemyStateId> tick;

            public TrackingState(
                EnemyStateId id,
                Func<EnemyStateInput, float, EnemyStateId> tick = null)
            {
                Id = id;
                this.tick = tick;
            }

            public EnemyStateId Id { get; }

            public int EnterCount { get; private set; }

            public int ExitCount { get; private set; }

            public void Enter()
            {
                EnterCount++;
            }

            public EnemyStateId Tick(
                EnemyStateInput input,
                float deltaTime)
            {
                return tick == null
                    ? Id
                    : tick(input, deltaTime);
            }

            public void Exit()
            {
                ExitCount++;
            }
        }

        [Test]
        public void Constructor_WithInitialState_EntersItOnce()
        {
            var idle = new TrackingState(EnemyStateId.Idle);

            var machine = new EnemyStateMachine(
                new[] { idle },
                EnemyStateId.Idle);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Idle));
            Assert.That(idle.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void Constructor_WithNullStates_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => new EnemyStateMachine(
                    null,
                    EnemyStateId.Idle));
        }

        [Test]
        public void Constructor_WithNullStateEntry_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new EnemyStateMachine(
                    new IEnemyState[] { null },
                    EnemyStateId.Idle));
        }

        [Test]
        public void Constructor_WithDuplicateStateIds_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new EnemyStateMachine(
                    new IEnemyState[]
                    {
                        new TrackingState(EnemyStateId.Idle),
                        new TrackingState(EnemyStateId.Idle)
                    },
                    EnemyStateId.Idle));
        }

        [Test]
        public void Constructor_WithMissingInitialState_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => new EnemyStateMachine(
                    new IEnemyState[]
                    {
                        new TrackingState(EnemyStateId.Patrol)
                    },
                    EnemyStateId.Idle));
        }

        [Test]
        public void ChangeState_ExitsPreviousAndEntersNext()
        {
            var idle = new TrackingState(EnemyStateId.Idle);
            var patrol = new TrackingState(EnemyStateId.Patrol);

            var machine = new EnemyStateMachine(
                new IEnemyState[] { idle, patrol },
                EnemyStateId.Idle);

            bool changed = machine.ChangeState(EnemyStateId.Patrol);

            Assert.That(changed, Is.True);
            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Patrol));
            Assert.That(idle.ExitCount, Is.EqualTo(1));
            Assert.That(patrol.EnterCount, Is.EqualTo(1));
        }

        [Test]
        public void ChangeState_ToSameState_DoesNothing()
        {
            var idle = new TrackingState(EnemyStateId.Idle);

            var machine = new EnemyStateMachine(
                new[] { idle },
                EnemyStateId.Idle);

            bool changed = machine.ChangeState(EnemyStateId.Idle);

            Assert.That(changed, Is.False);
            Assert.That(idle.EnterCount, Is.EqualTo(1));
            Assert.That(idle.ExitCount, Is.Zero);
        }

        [Test]
        public void ChangeState_ToUnknownState_Throws()
        {
            var machine = new EnemyStateMachine(
                new IEnemyState[]
                {
                    new TrackingState(EnemyStateId.Idle)
                },
                EnemyStateId.Idle);

            Assert.Throws<InvalidOperationException>(
                () => machine.ChangeState(EnemyStateId.Attack));
        }

        [Test]
        public void Tick_WithNegativeDelta_Throws()
        {
            var machine = new EnemyStateMachine(
                new IEnemyState[]
                {
                    new TrackingState(EnemyStateId.Idle)
                },
                EnemyStateId.Idle);

            Assert.Throws<ArgumentOutOfRangeException>(
                () => machine.Tick(default, -0.01f));
        }

        [Test]
        public void Idle_WhenTargetDetected_TransitionsToChase()
        {
            EnemyStateMachine machine = CreateRealMachine();

            machine.Tick(
                new EnemyStateInput(
                    true,
                    5f,
                    7f,
                    2f,
                    true),
                0.1f);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Chase));
        }

        [Test]
        public void Idle_WhenTargetInAttackRange_TransitionsToAttack()
        {
            EnemyStateMachine machine = CreateRealMachine();

            machine.Tick(
                new EnemyStateInput(
                    true,
                    1.5f,
                    7f,
                    2f,
                    true),
                0.1f);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Attack));
        }

        [Test]
        public void Idle_AfterDuration_TransitionsToPatrol()
        {
            EnemyStateMachine machine = CreateRealMachine(idleDuration: 1f);

            machine.Tick(
                new EnemyStateInput(
                    true,
                    20f,
                    7f,
                    2f,
                    true),
                1f);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Patrol));
        }

        [Test]
        public void Patrol_WhenTargetDetected_TransitionsToChase()
        {
            EnemyStateMachine machine = CreateRealMachine();
            machine.ChangeState(EnemyStateId.Patrol);

            machine.Tick(
                new EnemyStateInput(
                    true,
                    5f,
                    7f,
                    2f,
                    true),
                0.1f);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Chase));
        }

        [Test]
        public void Chase_WhenTargetEntersAttackRange_TransitionsToAttack()
        {
            EnemyStateMachine machine = CreateRealMachine();
            machine.ChangeState(EnemyStateId.Chase);

            machine.Tick(
                new EnemyStateInput(
                    true,
                    1.5f,
                    7f,
                    2f,
                    true),
                0.1f);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Attack));
        }

        [Test]
        public void Chase_WhenTargetLeavesDetection_TransitionsToPatrol()
        {
            EnemyStateMachine machine = CreateRealMachine();
            machine.ChangeState(EnemyStateId.Chase);

            machine.Tick(
                new EnemyStateInput(
                    true,
                    9f,
                    7f,
                    2f,
                    true),
                0.1f);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Patrol));
        }

        [Test]
        public void Attack_WhenTargetLeavesAttackRange_TransitionsToChase()
        {
            EnemyStateMachine machine = CreateRealMachine();
            machine.ChangeState(EnemyStateId.Attack);

            machine.Tick(
                new EnemyStateInput(
                    true,
                    4f,
                    7f,
                    2f,
                    true),
                0.1f);

            Assert.That(machine.CurrentState, Is.EqualTo(EnemyStateId.Chase));
        }

        [Test]
        public void IdleState_WithNegativeDuration_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new IdleState(-1f));
        }

        private static EnemyStateMachine CreateRealMachine(
            float idleDuration = 1.5f)
        {
            return new EnemyStateMachine(
                new IEnemyState[]
                {
                    new IdleState(idleDuration),
                    new PatrolState(),
                    new ChaseState(),
                    new AttackState()
                },
                EnemyStateId.Idle);
        }
    }
}
