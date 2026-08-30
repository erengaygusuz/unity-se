using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    [DisallowMultipleComponent]
    public sealed class ObserverDemoControls : MonoBehaviour
    {
        [SerializeField]
        private ObservableHealthComponent subject;

        public void Configure(ObservableHealthComponent healthSubject)
        {
            subject = healthSubject;
        }

        private void Start()
        {
            if (subject == null)
            {
                Debug.LogError(
                    $"[{nameof(ObserverDemoControls)}] An {nameof(ObservableHealthComponent)} subject is required.",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            if (subject == null || Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                subject.TakeDamage(20);
            }

            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                subject.Heal(10);
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                subject.ResetToMaximum();
            }
        }
    }
}
