using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    public abstract class HealthObserverBehaviour : MonoBehaviour, IHealthObserver
    {
        [SerializeField]
        private ObservableHealthComponent subject;

        private bool subscribed;

        protected ObservableHealthComponent Subject => subject;

        public void Configure(ObservableHealthComponent healthSubject)
        {
            subject = healthSubject;
        }

        protected virtual void Start()
        {
            if (subject == null)
            {
                Debug.LogError(
                    $"[{GetType().Name}] An {nameof(ObservableHealthComponent)} subject is required.",
                    this);

                enabled = false;
                return;
            }

            subscribed = subject.Subscribe(this);
        }

        protected virtual void OnDisable()
        {
            if (!subscribed || subject == null)
            {
                return;
            }

            subject.Unsubscribe(this);
            subscribed = false;
        }

        public abstract void OnHealthChanged(HealthSnapshot snapshot);
    }
}
