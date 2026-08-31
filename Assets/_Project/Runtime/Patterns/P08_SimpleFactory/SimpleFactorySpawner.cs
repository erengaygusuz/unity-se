using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public sealed class SimpleFactorySpawner : MonoBehaviour
    {
        [SerializeField]
        private Transform spawnPoint;

        [SerializeField]
        private float destinationZ = 5f;

        [SerializeField]
        [Min(1)]
        private int maximumActiveProducts = 12;

        [SerializeField]
        private Material scoutMaterial;

        [SerializeField]
        private Material bruteMaterial;

        [SerializeField]
        private Material droneMaterial;

        private readonly List<SimpleFactoryEnemyPresenter> activePresenters =
            new List<SimpleFactoryEnemyPresenter>();

        private EnemyFactory factory;
        private int spawnSerial;

        public int ActiveCount
        {
            get
            {
                RemoveDestroyedEntries();
                return activePresenters.Count;
            }
        }

        public int MaximumActiveProducts => maximumActiveProducts;

        public bool HasLastSpawnedType { get; private set; }

        public EnemyType LastSpawnedType { get; private set; }

        public void Configure(
            Transform configuredSpawnPoint,
            float configuredDestinationZ,
            Material configuredScoutMaterial,
            Material configuredBruteMaterial,
            Material configuredDroneMaterial,
            int configuredMaximumActiveProducts = 12)
        {
            spawnPoint = configuredSpawnPoint;
            destinationZ = configuredDestinationZ;
            scoutMaterial = configuredScoutMaterial;
            bruteMaterial = configuredBruteMaterial;
            droneMaterial = configuredDroneMaterial;
            maximumActiveProducts = configuredMaximumActiveProducts;
        }

        private void Awake()
        {
            factory = new EnemyFactory();
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
            }
        }

        public bool TrySpawn(
            EnemyType type,
            out SimpleFactoryEnemyPresenter presenter)
        {
            presenter = null;

            if (!isActiveAndEnabled)
            {
                return false;
            }

            RemoveDestroyedEntries();

            if (activePresenters.Count >= maximumActiveProducts)
            {
                return false;
            }

            IEnemyProduct product = factory.Create(type);

            GameObject productObject =
                GameObject.CreatePrimitive(ToPrimitiveType(product.VisualStyle));

            productObject.name =
                $"Simple Factory Product - {product.DisplayName}";

            productObject.transform.position =
                GetSpawnPosition(product.Type);

            ApplyProductScale(
                productObject.transform,
                product);

            Renderer renderer =
                productObject.GetComponent<Renderer>();

            Material productMaterial =
                GetMaterial(product.Type);

            if (renderer != null && productMaterial != null)
            {
                renderer.sharedMaterial = productMaterial;
            }

            presenter =
                productObject.AddComponent<SimpleFactoryEnemyPresenter>();

            presenter.Configure(
                product,
                destinationZ,
                1.25f,
                HandlePresenterFinished);

            activePresenters.Add(presenter);

            LastSpawnedType = type;
            HasLastSpawnedType = true;
            spawnSerial++;

            return true;
        }

        public void ClearSpawned()
        {
            for (int i = activePresenters.Count - 1; i >= 0; i--)
            {
                SimpleFactoryEnemyPresenter presenter =
                    activePresenters[i];

                if (presenter != null)
                {
                    Destroy(presenter.gameObject);
                }
            }

            activePresenters.Clear();
            HasLastSpawnedType = false;
            spawnSerial = 0;
        }

        private bool ValidateConfiguration()
        {
            if (spawnPoint == null)
            {
                Debug.LogError(
                    $"[{nameof(SimpleFactorySpawner)}] A spawn point is required.",
                    this);

                return false;
            }

            if (maximumActiveProducts <= 0)
            {
                Debug.LogError(
                    $"[{nameof(SimpleFactorySpawner)}] Maximum active products must be greater than zero. Received: {maximumActiveProducts}.",
                    this);

                return false;
            }

            if (float.IsNaN(destinationZ) ||
                float.IsInfinity(destinationZ) ||
                destinationZ <= spawnPoint.position.z)
            {
                Debug.LogError(
                    $"[{nameof(SimpleFactorySpawner)}] Destination Z must be finite and greater than the spawn point Z. Spawn Z: {spawnPoint.position.z}, destination Z: {destinationZ}.",
                    this);

                return false;
            }

            return true;
        }

        private Vector3 GetSpawnPosition(EnemyType type)
        {
            float laneX;

            switch (type)
            {
                case EnemyType.Scout:
                    laneX = -3f;
                    break;

                case EnemyType.Brute:
                    laneX = 0f;
                    break;

                case EnemyType.Drone:
                    laneX = 3f;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(type),
                        type,
                        "Unsupported enemy type.");
            }

            float offset =
                ((spawnSerial % 3) - 1) * 0.28f;

            return new Vector3(
                laneX + offset,
                spawnPoint.position.y,
                spawnPoint.position.z);
        }

        private Material GetMaterial(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Scout:
                    return scoutMaterial;

                case EnemyType.Brute:
                    return bruteMaterial;

                case EnemyType.Drone:
                    return droneMaterial;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(type),
                        type,
                        "Unsupported enemy type.");
            }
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

        private static void ApplyProductScale(
            Transform target,
            IEnemyProduct product)
        {
            float scale = product.VisualScale;

            switch (product.VisualStyle)
            {
                case EnemyVisualStyle.Capsule:
                    target.localScale =
                        new Vector3(
                            scale,
                            scale * 1.15f,
                            scale);
                    break;

                case EnemyVisualStyle.Cube:
                    target.localScale =
                        Vector3.one * scale;
                    break;

                case EnemyVisualStyle.Sphere:
                    target.localScale =
                        new Vector3(
                            scale,
                            scale * 0.72f,
                            scale);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(product.VisualStyle),
                        product.VisualStyle,
                        "Unsupported visual style.");
            }
        }

        private void HandlePresenterFinished(
            SimpleFactoryEnemyPresenter presenter)
        {
            if (presenter == null)
            {
                return;
            }

            activePresenters.Remove(presenter);
            Destroy(presenter.gameObject);
        }

        private void RemoveDestroyedEntries()
        {
            activePresenters.RemoveAll(
                presenter => presenter == null);
        }
    }
}
