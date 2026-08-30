using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ComponentPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ActorHealth))]
    [RequireComponent(typeof(Renderer))]
    public sealed class ActorDamageVisual : MonoBehaviour
    {
        private static readonly int ColorProperty = Shader.PropertyToID("_Color");
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");

        [SerializeField]
        private Color healthyColor = Color.green;

        [SerializeField]
        private Color depletedColor = Color.red;

        private ActorHealth actorHealth;
        private Renderer targetRenderer;
        private MaterialPropertyBlock propertyBlock;
        private int lastHealth = -1;

        private void Awake()
        {
            if (!TryGetComponent(out actorHealth))
            {
                Debug.LogError(
                    $"[{nameof(ActorDamageVisual)}] An {nameof(ActorHealth)} component is required.",
                    this);

                enabled = false;
                return;
            }

            if (!TryGetComponent(out targetRenderer))
            {
                Debug.LogError(
                    $"[{nameof(ActorDamageVisual)}] A {nameof(Renderer)} component is required.",
                    this);

                enabled = false;
                return;
            }

            propertyBlock = new MaterialPropertyBlock();
        }

        private void Start()
        {
            RefreshVisual();
        }

        private void Update()
        {
            if (actorHealth == null || targetRenderer == null)
            {
                return;
            }

            if (actorHealth.Current != lastHealth)
            {
                RefreshVisual();
            }
        }

        private void RefreshVisual()
        {
            lastHealth = actorHealth.Current;

            Color color = Color.Lerp(
                depletedColor,
                healthyColor,
                actorHealth.Normalized);

            targetRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(ColorProperty, color);
            propertyBlock.SetColor(BaseColorProperty, color);
            targetRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
