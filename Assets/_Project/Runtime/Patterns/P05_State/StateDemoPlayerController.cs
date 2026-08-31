using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class StateDemoPlayerController : MonoBehaviour
    {
        [SerializeField, Min(0f)]
        private float moveSpeed = 5f;

        [SerializeField]
        private StateEnemyController enemy;

        private CharacterController characterController;
        private Vector3 initialPosition;

        public void Configure(StateEnemyController stateEnemy)
        {
            enemy = stateEnemy;
        }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Start()
        {
            initialPosition = transform.position;
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            Vector2 input = Vector2.zero;

            if (Keyboard.current.wKey.isPressed)
            {
                input.y += 1f;
            }

            if (Keyboard.current.sKey.isPressed)
            {
                input.y -= 1f;
            }

            if (Keyboard.current.dKey.isPressed)
            {
                input.x += 1f;
            }

            if (Keyboard.current.aKey.isPressed)
            {
                input.x -= 1f;
            }

            Move(input, Time.deltaTime);

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                ResetPlayer();

                if (enemy != null)
                {
                    enemy.ResetDemo();
                }
            }
        }

        public void Move(Vector2 input, float deltaTime)
        {
            if (deltaTime < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(deltaTime),
                    deltaTime,
                    "Delta time cannot be negative.");
            }

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            Vector3 movement =
                new Vector3(input.x, 0f, input.y);

            characterController.Move(
                movement * (moveSpeed * deltaTime));
        }

        private void ResetPlayer()
        {
            characterController.enabled = false;
            transform.position = initialPosition;
            characterController.enabled = true;
        }
    }
}
