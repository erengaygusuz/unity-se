using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class AbstractFactoryKitPresenter : MonoBehaviour
    {
        private float lifetime;
        private float elapsed;
        private Action<AbstractFactoryKitPresenter> finished;
        private bool configured;

        public CombatKitReceipt Receipt { get; private set; }

        public void Configure(
            CombatKitReceipt receipt,
            float configuredLifetime,
            Action<AbstractFactoryKitPresenter> onFinished)
        {
            Receipt =
                receipt ??
                throw new ArgumentNullException(nameof(receipt));

            if (configuredLifetime <= 0f ||
                float.IsNaN(configuredLifetime) ||
                float.IsInfinity(configuredLifetime))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(configuredLifetime),
                    configuredLifetime,
                    "Kit lifetime must be finite and greater than zero.");
            }

            lifetime = configuredLifetime;
            finished = onFinished;
            configured = true;
        }

        private void Update()
        {
            if (!configured)
            {
                return;
            }

            elapsed += Time.deltaTime;

            float bob =
                Mathf.Sin(elapsed * 4.5f) * 0.06f;

            transform.position +=
                Vector3.up * (bob * Time.deltaTime);

            transform.Rotate(
                Vector3.up,
                30f * Time.deltaTime,
                Space.World);

            if (elapsed < lifetime)
            {
                return;
            }

            Action<AbstractFactoryKitPresenter> callback =
                finished;

            finished = null;
            enabled = false;
            callback?.Invoke(this);
        }
    }
}
