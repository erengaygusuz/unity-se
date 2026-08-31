using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    public sealed class CommandToolPresenter : MonoBehaviour
    {
        [SerializeField]
        private Light beaconLight;

        [SerializeField]
        private ParticleSystem particles;

        public bool IsVisuallyActive =>
            beaconLight != null && beaconLight.enabled;

        public void Configure(
            Light light,
            ParticleSystem effect)
        {
            beaconLight = light;
            particles = effect;
        }

        public void Apply(bool active, bool playEffect)
        {
            if (beaconLight != null)
            {
                beaconLight.enabled = active;
            }

            if (particles == null)
            {
                return;
            }

            if (active && playEffect)
            {
                particles.Emit(24);
            }

            if (!active)
            {
                particles.Clear();
            }
        }
    }
}
