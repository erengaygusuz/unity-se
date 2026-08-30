using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.SingletonPattern
{
    [DisallowMultipleComponent]
    public sealed class SingletonDemoControls : MonoBehaviour
    {
        private bool paused;

        private void Start()
        {
            if (GameClock.Instance == null)
            {
                Debug.LogError(
                    $"[{nameof(SingletonDemoControls)}] {nameof(GameClock)}.Instance is required.",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                GameClock.Instance.ResetClock();
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                paused = !paused;
                GameClock.Instance.SetTimeScale(paused ? 0f : 1f);
            }
        }
    }
}
