using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    [DisallowMultipleComponent]
    public sealed class HealthBarObserver : HealthObserverBehaviour
    {
        private Vector3 fullScale;

        private void Awake()
        {
            fullScale = transform.localScale;
        }

        public override void OnHealthChanged(HealthSnapshot snapshot)
        {
            Vector3 scale = fullScale;
            scale.x = fullScale.x * snapshot.Normalized;
            transform.localScale = scale;
        }
    }
}
