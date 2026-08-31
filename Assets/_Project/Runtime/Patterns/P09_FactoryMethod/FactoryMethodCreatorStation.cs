using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public sealed class FactoryMethodCreatorStation : MonoBehaviour
    {
        [SerializeReference]
        private EnemyDeploymentCreator creator;

        [SerializeField]
        private Transform launchPoint;

        [SerializeField]
        private Material productMaterial;

        [SerializeField]
        private Light stationLight;

        [SerializeField]
        [Min(0.1f)]
        private float productLifetime = 2.5f;

        private FactoryMethodProductPresenter activePresenter;
        private int nextSequence = 1;
        private float baseLightIntensity;

        public EnemyDeploymentCreator Creator => creator;

        public bool IsBusy => activePresenter != null;

        public int SuccessfulDeploymentCount { get; private set; }

        public DeploymentReceipt LastReceipt { get; private set; }

        public void Configure(
            EnemyDeploymentCreator configuredCreator,
            Transform configuredLaunchPoint,
            Material configuredProductMaterial,
            Light configuredStationLight,
            float configuredProductLifetime = 2.5f)
        {
            creator = configuredCreator;
            launchPoint = configuredLaunchPoint;
            productMaterial = configuredProductMaterial;
            stationLight = configuredStationLight;
            productLifetime = configuredProductLifetime;

            if (stationLight != null)
            {
                baseLightIntensity = stationLight.intensity;
            }
        }

        private void Awake()
        {
            if (stationLight != null)
            {
                baseLightIntensity = stationLight.intensity;
            }
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            RefreshLight(false);
        }

        public bool TryDeploy(
            out DeploymentReceipt receipt)
        {
            receipt = null;

            if (!isActiveAndEnabled || IsBusy)
            {
                return false;
            }

            receipt =
                creator.Deploy(nextSequence);

            nextSequence++;

            GameObject productObject =
                GameObject.CreatePrimitive(
                    ToPrimitiveType(
                        receipt.Product.VisualStyle));

            productObject.name =
                $"Factory Method Product - {receipt.Product.DisplayName}";

            productObject.transform.position =
                launchPoint.position;

            Renderer renderer =
                productObject.GetComponent<Renderer>();

            if (renderer != null &&
                productMaterial != null)
            {
                renderer.sharedMaterial =
                    productMaterial;
            }

            activePresenter =
                productObject.AddComponent<FactoryMethodProductPresenter>();

            activePresenter.Configure(
                receipt.Product,
                productLifetime,
                HandleProductFinished);

            LastReceipt = receipt;
            SuccessfulDeploymentCount++;
            RefreshLight(true);

            return true;
        }

        public void ClearActiveProduct()
        {
            if (activePresenter != null)
            {
                Destroy(activePresenter.gameObject);
                activePresenter = null;
            }

            RefreshLight(false);
        }

        private bool ValidateConfiguration()
        {
            if (creator == null)
            {
                Debug.LogError(
                    $"[{nameof(FactoryMethodCreatorStation)}] A concrete {nameof(EnemyDeploymentCreator)} is required.",
                    this);

                return false;
            }

            if (launchPoint == null)
            {
                Debug.LogError(
                    $"[{nameof(FactoryMethodCreatorStation)}] A launch point is required.",
                    this);

                return false;
            }

            if (productLifetime <= 0f ||
                float.IsNaN(productLifetime) ||
                float.IsInfinity(productLifetime))
            {
                Debug.LogError(
                    $"[{nameof(FactoryMethodCreatorStation)}] Product lifetime must be finite and greater than zero. Received: {productLifetime}.",
                    this);

                return false;
            }

            return true;
        }

        private void HandleProductFinished(
            FactoryMethodProductPresenter presenter)
        {
            if (presenter == null ||
                presenter != activePresenter)
            {
                return;
            }

            Destroy(presenter.gameObject);
            activePresenter = null;
            RefreshLight(false);
        }

        private void RefreshLight(bool active)
        {
            if (stationLight == null)
            {
                return;
            }

            stationLight.intensity =
                active
                    ? baseLightIntensity * 2.2f
                    : baseLightIntensity;
        }

        private static PrimitiveType ToPrimitiveType(
            EnemyVisualStyle style)
        {
            switch (style)
            {
                case EnemyVisualStyle.Capsule:
                    return PrimitiveType.Capsule;

                case EnemyVisualStyle.Cube:
                    return PrimitiveType.Cube;

                case EnemyVisualStyle.Sphere:
                    return PrimitiveType.Sphere;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(style),
                        style,
                        "Unsupported visual style.");
            }
        }
    }
}
