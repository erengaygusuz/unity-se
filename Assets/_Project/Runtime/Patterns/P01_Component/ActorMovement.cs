using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.ComponentPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ActorMovement : MonoBehaviour
    {
        [SerializeField]
        [Min(0f)]
        private float moveSpeed = 5f;

        private Rigidbody body;

        private void Awake()
        {
            if (!TryGetComponent(out body))
            {
                Debug.LogError(
                    $"[{nameof(ActorMovement)}] A {nameof(Rigidbody)} component is required.",
                    this);

                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            if (body == null || Keyboard.current == null)
            {
                return;
            }

            Vector2 input = ReadMovementInput();
            Vector3 desiredVelocity = new Vector3(input.x, 0f, input.y) * moveSpeed;
            Vector3 currentVelocity = body.linearVelocity;

            body.linearVelocity = new Vector3(
                desiredVelocity.x,
                currentVelocity.y,
                desiredVelocity.z);
        }

        private static Vector2 ReadMovementInput()
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Keyboard.current.aKey.isPressed)
            {
                horizontal -= 1f;
            }

            if (Keyboard.current.dKey.isPressed)
            {
                horizontal += 1f;
            }

            if (Keyboard.current.sKey.isPressed)
            {
                vertical -= 1f;
            }

            if (Keyboard.current.wKey.isPressed)
            {
                vertical += 1f;
            }

            return Vector2.ClampMagnitude(
                new Vector2(horizontal, vertical),
                1f);
        }
    }
}
