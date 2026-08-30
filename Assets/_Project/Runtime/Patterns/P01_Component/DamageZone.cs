using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ComponentPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class DamageZone : MonoBehaviour
    {
        [SerializeField]
        [Min(0)]
        private int damagePerEntry = 25;

        private Collider triggerCollider;

        private void Awake()
        {
            if (!TryGetComponent(out triggerCollider))
            {
                Debug.LogError(
                    $"[{nameof(DamageZone)}] A {nameof(Collider)} component is required.",
                    this);

                enabled = false;
                return;
            }

            if (!triggerCollider.isTrigger)
            {
                Debug.LogError(
                    $"[{nameof(DamageZone)}] The attached collider must be configured as a trigger.",
                    this);

                enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!enabled)
            {
                return;
            }

            if (other.TryGetComponent(out ActorHealth actorHealth))
            {
                actorHealth.TakeDamage(damagePerEntry);
            }
        }
    }
}
