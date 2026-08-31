using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public sealed class FactoryMethodProductPresenter : MonoBehaviour
    {
        private float lifetime;
        private float elapsed;
        private float riseSpeed;
        private float spinSpeed;
        private Action<FactoryMethodProductPresenter> finished;
        private bool configured;

        public IEnemyProduct Product { get; private set; }

        public void Configure(
            IEnemyProduct product,
            float configuredLifetime,
            Action<FactoryMethodProductPresenter> onFinished)
        {
            Product =
                product ??
                throw new ArgumentNullException(nameof(product));

            if (configuredLifetime <= 0f ||
                float.IsNaN(configuredLifetime) ||
                float.IsInfinity(configuredLifetime))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(configuredLifetime),
                    configuredLifetime,
                    "Product lifetime must be finite and greater than zero.");
            }

            lifetime = configuredLifetime;
            riseSpeed = 0.28f + (Product.MoveSpeed * 0.035f);
            spinSpeed = 35f + (Product.MoveSpeed * 12f);
            finished = onFinished;
            transform.localScale = BaseScale(Product);
            configured = true;
        }

        private void Update()
        {
            if (!configured || Product == null)
            {
                return;
            }

            elapsed += Time.deltaTime;

            transform.position +=
                Vector3.up * (riseSpeed * Time.deltaTime);

            transform.Rotate(
                Vector3.up,
                spinSpeed * Time.deltaTime,
                Space.World);

            float pulse =
                1f +
                Mathf.Sin(elapsed * 5f) * 0.045f;

            transform.localScale =
                BaseScale(Product) * pulse;

            if (elapsed < lifetime)
            {
                return;
            }

            Action<FactoryMethodProductPresenter> callback =
                finished;

            finished = null;
            enabled = false;
            callback?.Invoke(this);
        }

        private static Vector3 BaseScale(IEnemyProduct product)
        {
            float scale = product.VisualScale;

            switch (product.VisualStyle)
            {
                case EnemyVisualStyle.Capsule:
                    return new Vector3(
                        scale,
                        scale * 1.15f,
                        scale);

                case EnemyVisualStyle.Cube:
                    return Vector3.one * scale;

                case EnemyVisualStyle.Sphere:
                    return new Vector3(
                        scale,
                        scale * 0.72f,
                        scale);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(product.VisualStyle),
                        product.VisualStyle,
                        "Unsupported visual style.");
            }
        }
    }
}
