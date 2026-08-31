using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public sealed class PrototypeCloneLab : MonoBehaviour
    {
        [SerializeField] private DronePrototypeAsset swiftScoutAsset;
        [SerializeField] private DronePrototypeAsset bulwarkGuardianAsset;
        [SerializeField] private Transform cloneOrigin;
        [SerializeField] private Material swiftBodyMaterial;
        [SerializeField] private Material bulwarkBodyMaterial;
        [SerializeField] private Material moduleMaterial;
        [SerializeField, Min(1)] private int maximumActiveClones = 8;

        private readonly List<PrototypeDronePresenter> activeClones =
            new List<PrototypeDronePresenter>();

        private int nextSerial = 1;

        public CombatDronePrototype SwiftScoutPrototype { get; private set; }
        public CombatDronePrototype BulwarkGuardianPrototype { get; private set; }
        public PrototypeDronePresenter LastClone { get; private set; }

        public int ActiveCloneCount
        {
            get
            {
                RemoveDestroyedEntries();
                return activeClones.Count;
            }
        }

        public void Configure(
            DronePrototypeAsset configuredSwiftScoutAsset,
            DronePrototypeAsset configuredBulwarkGuardianAsset,
            Transform configuredCloneOrigin,
            Material configuredSwiftBodyMaterial,
            Material configuredBulwarkBodyMaterial,
            Material configuredModuleMaterial,
            int configuredMaximumActiveClones = 8)
        {
            swiftScoutAsset = configuredSwiftScoutAsset;
            bulwarkGuardianAsset = configuredBulwarkGuardianAsset;
            cloneOrigin = configuredCloneOrigin;
            swiftBodyMaterial = configuredSwiftBodyMaterial;
            bulwarkBodyMaterial = configuredBulwarkBodyMaterial;
            moduleMaterial = configuredModuleMaterial;
            maximumActiveClones = configuredMaximumActiveClones;
        }

        private void Start()
        {
            if (!TryInitialize())
            {
                enabled = false;
            }
        }

        public bool TryClone(PrototypeSource source, out PrototypeDronePresenter presenter)
        {
            if (!Enum.IsDefined(typeof(PrototypeSource), source))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(source), source, "Unsupported prototype source.");
            }

            presenter = null;

            if (!isActiveAndEnabled || SwiftScoutPrototype == null || BulwarkGuardianPrototype == null)
            {
                return false;
            }

            RemoveDestroyedEntries();

            if (activeClones.Count >= maximumActiveClones)
            {
                return false;
            }

            CombatDronePrototype sourcePrototype =
                source == PrototypeSource.SwiftScout
                    ? SwiftScoutPrototype
                    : BulwarkGuardianPrototype;

            CombatDronePrototype clone = sourcePrototype.Clone();
            clone.Rename($"{sourcePrototype.ModelName} Clone {nextSerial:00}");

            var cloneObject = new GameObject(clone.ModelName);
            SceneManager.MoveGameObjectToScene(cloneObject, gameObject.scene);
            cloneObject.transform.position = GetClonePosition(activeClones.Count);

            presenter = cloneObject.AddComponent<PrototypeDronePresenter>();
            presenter.Configure(
                clone,
                source == PrototypeSource.SwiftScout ? swiftBodyMaterial : bulwarkBodyMaterial,
                moduleMaterial);

            activeClones.Add(presenter);
            LastClone = presenter;
            nextSerial++;
            return true;
        }

        public bool TryUpgradeLatestClone(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount), amount, "Upgrade amount must be greater than zero.");
            }

            RemoveDestroyedEntries();

            if (LastClone == null)
            {
                return false;
            }

            LastClone.Prototype.UpgradeModule(0, amount);
            LastClone.RefreshPresentation();
            return true;
        }

        public void ClearClones()
        {
            for (int i = activeClones.Count - 1; i >= 0; i--)
            {
                PrototypeDronePresenter presenter = activeClones[i];
                if (presenter != null)
                {
                    Destroy(presenter.gameObject);
                }
            }

            activeClones.Clear();
            LastClone = null;
            nextSerial = 1;
        }

        private bool TryInitialize()
        {
            if (swiftScoutAsset == null || bulwarkGuardianAsset == null)
            {
                Debug.LogError($"[{nameof(PrototypeCloneLab)}] Both prototype assets are required.", this);
                return false;
            }

            if (cloneOrigin == null)
            {
                Debug.LogError($"[{nameof(PrototypeCloneLab)}] A clone origin is required.", this);
                return false;
            }

            if (maximumActiveClones <= 0)
            {
                Debug.LogError(
                    $"[{nameof(PrototypeCloneLab)}] Maximum active clones must be greater than zero. Received: {maximumActiveClones}.",
                    this);
                return false;
            }

            try
            {
                SwiftScoutPrototype = swiftScoutAsset.CreateRuntimePrototype();
                BulwarkGuardianPrototype = bulwarkGuardianAsset.CreateRuntimePrototype();
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    $"[{nameof(PrototypeCloneLab)}] Prototype asset configuration is invalid: {exception.Message}",
                    this);
                return false;
            }

            return true;
        }

        private Vector3 GetClonePosition(int index)
        {
            if (maximumActiveClones <= 1)
            {
                return cloneOrigin.position + new Vector3(0f, 0f, -3.6f);
            }

            float t = index / (float)(maximumActiveClones - 1);
            float angle = Mathf.Lerp(-68f, 68f, t) * Mathf.Deg2Rad;
            const float radius = 4.65f;

            return cloneOrigin.position + new Vector3(
                Mathf.Sin(angle) * radius,
                0f,
                -Mathf.Cos(angle) * radius);
        }

        private void RemoveDestroyedEntries()
        {
            for (int i = activeClones.Count - 1; i >= 0; i--)
            {
                if (activeClones[i] == null)
                {
                    activeClones.RemoveAt(i);
                }
            }

            if (LastClone == null && activeClones.Count > 0)
            {
                LastClone = activeClones[activeClones.Count - 1];
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (cloneOrigin == null)
            {
                return;
            }

            Gizmos.color = new Color(0.3f, 0.9f, 1f, 0.8f);

            for (int i = 0; i < Mathf.Max(1, maximumActiveClones); i++)
            {
                Gizmos.DrawWireSphere(GetClonePosition(i), 0.78f);
            }
        }
    }
}
