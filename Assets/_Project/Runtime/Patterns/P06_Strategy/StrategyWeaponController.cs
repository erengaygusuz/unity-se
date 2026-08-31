using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    [DisallowMultipleComponent]
    public sealed class StrategyWeaponController : MonoBehaviour
    {
        [SerializeField]
        private Transform muzzle;

        [SerializeField]
        private StrategyProjectile projectileTemplate;

        [SerializeField]
        private StrategyWeaponVisuals visuals;

        [SerializeField]
        private StrategyTargetResetter targetResetter;

        [Header("Projectile")]
        [SerializeField, Min(0.1f)]
        private float projectileSpeed = 12f;

        [SerializeField, Min(0.1f)]
        private float projectileLifetime = 3f;

        [Header("Spread")]
        [SerializeField, Min(3)]
        private int spreadProjectileCount = 5;

        [SerializeField, Range(1f, 180f)]
        private float spreadTotalAngle = 36f;

        [Header("Burst")]
        [SerializeField, Min(2)]
        private int burstShotCount = 3;

        [SerializeField, Min(0.01f)]
        private float burstInterval = 0.12f;

        private Dictionary<FiringStrategyId, IFiringStrategy> strategies;
        private FiringStrategyContext context;
        private Coroutine firingRoutine;

        public FiringStrategyId CurrentStrategy =>
            context == null
                ? FiringStrategyId.Precision
                : context.CurrentStrategyId;

        public int SpawnedProjectileCount { get; private set; }

        public bool IsFiring => firingRoutine != null;

        public void Configure(
            Transform weaponMuzzle,
            StrategyProjectile template,
            StrategyWeaponVisuals weaponVisuals,
            StrategyTargetResetter resetter)
        {
            muzzle = weaponMuzzle;
            projectileTemplate = template;
            visuals = weaponVisuals;
            targetResetter = resetter;
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            try
            {
                InitializeStrategies();
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    $"[{nameof(StrategyWeaponController)}] Strategy configuration is invalid: {exception.Message}",
                    this);

                enabled = false;
            }
        }

        public bool SelectStrategy(FiringStrategyId strategyId)
        {
            if (context == null ||
                strategies == null ||
                !strategies.TryGetValue(strategyId, out IFiringStrategy strategy))
            {
                return false;
            }

            return context.SetStrategy(strategy);
        }

        public bool Fire()
        {
            if (context == null ||
                muzzle == null ||
                projectileTemplate == null ||
                firingRoutine != null)
            {
                return false;
            }

            FiringPlan plan = context.CreatePlan();
            firingRoutine = StartCoroutine(ExecutePlan(plan));
            return true;
        }

        public void ResetTargets()
        {
            targetResetter?.ResetTargets();
        }

        private void InitializeStrategies()
        {
            strategies = new Dictionary<FiringStrategyId, IFiringStrategy>
            {
                {
                    FiringStrategyId.Precision,
                    new PrecisionFiringStrategy()
                },
                {
                    FiringStrategyId.Spread,
                    new SpreadFiringStrategy(
                        spreadProjectileCount,
                        spreadTotalAngle)
                },
                {
                    FiringStrategyId.Burst,
                    new BurstFiringStrategy(
                        burstShotCount,
                        burstInterval)
                }
            };

            context =
                new FiringStrategyContext(
                    strategies[FiringStrategyId.Precision]);
        }

        private IEnumerator ExecutePlan(FiringPlan plan)
        {
            float previousDelay = 0f;

            for (int i = 0; i < plan.Count; i++)
            {
                ShotInstruction instruction = plan[i];
                float wait = instruction.Delay - previousDelay;

                if (wait > 0f)
                {
                    yield return new WaitForSeconds(wait);
                }

                SpawnProjectile(instruction.AngleOffset);
                previousDelay = instruction.Delay;
            }

            firingRoutine = null;
        }

        private void SpawnProjectile(float angleOffset)
        {
            Quaternion rotation =
                Quaternion.AngleAxis(angleOffset, Vector3.up) *
                muzzle.rotation;

            StrategyProjectile projectile =
                Instantiate(
                    projectileTemplate,
                    muzzle.position,
                    rotation);

            projectile.gameObject.SetActive(true);

            projectile.Initialize(
                rotation * Vector3.forward,
                projectileSpeed,
                projectileLifetime);

            SpawnedProjectileCount++;
            visuals.TriggerRecoil();
        }

        private bool ValidateConfiguration()
        {
            if (muzzle == null)
            {
                Debug.LogError(
                    $"[{nameof(StrategyWeaponController)}] A muzzle Transform is required.",
                    this);
                return false;
            }

            if (projectileTemplate == null)
            {
                Debug.LogError(
                    $"[{nameof(StrategyWeaponController)}] A projectile template is required.",
                    this);
                return false;
            }

            if (visuals == null)
            {
                Debug.LogError(
                    $"[{nameof(StrategyWeaponController)}] StrategyWeaponVisuals are required.",
                    this);
                return false;
            }

            if (projectileSpeed <= 0f || projectileLifetime <= 0f)
            {
                Debug.LogError(
                    $"[{nameof(StrategyWeaponController)}] Projectile speed and lifetime must be greater than zero.",
                    this);
                return false;
            }

            return true;
        }
    }
}
