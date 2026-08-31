using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public sealed class SimpleFactoryEnemyPresenter : MonoBehaviour
    {
        private IEnemyProduct product;
        private float destinationZ;
        private float holdDuration;
        private float holdElapsed;
        private Action<SimpleFactoryEnemyPresenter> finished;
        private bool configured;
        private bool reachedDestination;

        public IEnemyProduct Product => product;

        public bool ReachedDestination => reachedDestination;

        public void Configure(
            IEnemyProduct enemyProduct,
            float targetZ,
            float arrivalHoldDuration,
            Action<SimpleFactoryEnemyPresenter> onFinished)
        {
            if (enemyProduct == null)
            {
                throw new ArgumentNullException(nameof(enemyProduct));
            }

            if (float.IsNaN(targetZ) || float.IsInfinity(targetZ))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(targetZ),
                    targetZ,
                    "Destination Z must be finite.");
            }

            if (targetZ <= transform.position.z)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(targetZ),
                    targetZ,
                    "Destination Z must be greater than the starting Z position.");
            }

            if (arrivalHoldDuration < 0f ||
                float.IsNaN(arrivalHoldDuration) ||
                float.IsInfinity(arrivalHoldDuration))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(arrivalHoldDuration),
                    arrivalHoldDuration,
                    "Arrival hold duration must be finite and non-negative.");
            }

            product = enemyProduct;
            destinationZ = targetZ;
            holdDuration = arrivalHoldDuration;
            finished = onFinished;
            configured = true;
        }

        private void Update()
        {
            if (!configured || product == null)
            {
                return;
            }

            if (!reachedDestination)
            {
                MoveTowardsDestination();
                return;
            }

            holdElapsed += Time.deltaTime;

            if (holdElapsed >= holdDuration)
            {
                Action<SimpleFactoryEnemyPresenter> callback = finished;
                finished = null;
                enabled = false;
                callback?.Invoke(this);
            }
        }

        private void MoveTowardsDestination()
        {
            Vector3 position = transform.position;
            float nextZ = Mathf.MoveTowards(
                position.z,
                destinationZ,
                product.MoveSpeed * Time.deltaTime);

            position.z = nextZ;
            transform.position = position;

            if (product.VisualStyle == EnemyVisualStyle.Sphere)
            {
                transform.Rotate(
                    Vector3.up,
                    100f * Time.deltaTime,
                    Space.World);
            }

            if (Mathf.Approximately(nextZ, destinationZ))
            {
                reachedDestination = true;
            }
        }
    }
}
