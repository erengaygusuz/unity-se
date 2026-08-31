using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    [DisallowMultipleComponent]
    public sealed class StrategyWeaponVisuals : MonoBehaviour
    {
        [SerializeField]
        private Animator animator;

        [SerializeField]
        private string recoilTrigger = "Fire";

        public int RecoilTriggerCount { get; private set; }

        public void Configure(Animator recoilAnimator)
        {
            animator = recoilAnimator;
        }

        public void TriggerRecoil()
        {
            RecoilTriggerCount++;

            if (animator == null ||
                animator.runtimeAnimatorController == null ||
                !animator.isActiveAndEnabled)
            {
                return;
            }

            animator.SetTrigger(recoilTrigger);
        }
    }
}
