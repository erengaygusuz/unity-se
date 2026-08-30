using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Renderer))]
    public sealed class HealthColorObserver : HealthObserverBehaviour
    {
        private static readonly int ColorProperty = Shader.PropertyToID("_Color");
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Color healthyColor = Color.green;
        [SerializeField] private Color depletedColor = Color.red;

        private Renderer targetRenderer;
        private MaterialPropertyBlock propertyBlock;

        private void Awake()
        {
            targetRenderer = GetComponent<Renderer>();
            propertyBlock = new MaterialPropertyBlock();
        }

        public override void OnHealthChanged(HealthSnapshot snapshot)
        {
            Color color = Color.Lerp(
                depletedColor,
                healthyColor,
                snapshot.Normalized);

            targetRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(ColorProperty, color);
            propertyBlock.SetColor(BaseColorProperty, color);
            targetRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
