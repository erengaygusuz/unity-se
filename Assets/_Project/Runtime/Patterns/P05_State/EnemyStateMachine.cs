using System;
using System.Collections.Generic;

namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    public sealed class EnemyStateMachine
    {
        private readonly Dictionary<EnemyStateId, IEnemyState> states;

        public EnemyStateMachine(
            IEnumerable<IEnemyState> availableStates,
            EnemyStateId initialState)
        {
            if (availableStates == null)
            {
                throw new ArgumentNullException(nameof(availableStates));
            }

            states = new Dictionary<EnemyStateId, IEnemyState>();

            foreach (IEnemyState state in availableStates)
            {
                if (state == null)
                {
                    throw new ArgumentException(
                        "State collection cannot contain null values.",
                        nameof(availableStates));
                }

                if (states.ContainsKey(state.Id))
                {
                    throw new ArgumentException(
                        $"Duplicate state id '{state.Id}'.",
                        nameof(availableStates));
                }

                states.Add(state.Id, state);
            }

            if (!states.TryGetValue(initialState, out IEnemyState initial))
            {
                throw new ArgumentException(
                    $"Initial state '{initialState}' is not registered.",
                    nameof(initialState));
            }

            CurrentState = initialState;
            initial.Enter();
        }

        public EnemyStateId CurrentState { get; private set; }

        public bool Tick(EnemyStateInput input, float deltaTime)
        {
            if (deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deltaTime),
                    deltaTime,
                    "Delta time cannot be negative.");
            }

            IEnemyState current = states[CurrentState];
            EnemyStateId requested = current.Tick(input, deltaTime);

            return requested != CurrentState &&
                   ChangeState(requested);
        }

        public bool ChangeState(EnemyStateId nextState)
        {
            if (nextState == CurrentState)
            {
                return false;
            }

            if (!states.TryGetValue(nextState, out IEnemyState next))
            {
                throw new InvalidOperationException(
                    $"State '{nextState}' is not registered.");
            }

            IEnemyState previous = states[CurrentState];
            previous.Exit();

            CurrentState = nextState;
            next.Enter();

            return true;
        }
    }
}
