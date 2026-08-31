using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class AbstractFactoryFamilyStation : MonoBehaviour
    {
        [SerializeReference]
        private ICombatKitFactory factory;

        [SerializeField]
        private Transform assemblyPoint;

        [SerializeField]
        private Material unitMaterial;

        [SerializeField]
        private Material weaponMaterial;

        [SerializeField]
        private Material abilityMaterial;

        [SerializeField]
        private Light stationLight;

        [SerializeField]
        [Min(0.1f)]
        private float kitLifetime = 3f;

        private AbstractFactoryKitPresenter activePresenter;
        private CombatKitAssembler assembler;
        private int nextSequence = 1;
        private float baseLightIntensity;

        public ICombatKitFactory Factory => factory;

        public bool IsBusy => activePresenter != null;

        public int SuccessfulAssemblyCount { get; private set; }

        public CombatKitReceipt LastReceipt { get; private set; }

        public void Configure(
            ICombatKitFactory configuredFactory,
            Transform configuredAssemblyPoint,
            Material configuredUnitMaterial,
            Material configuredWeaponMaterial,
            Material configuredAbilityMaterial,
            Light configuredStationLight,
            float configuredKitLifetime = 3f)
        {
            factory = configuredFactory;
            assemblyPoint = configuredAssemblyPoint;
            unitMaterial = configuredUnitMaterial;
            weaponMaterial = configuredWeaponMaterial;
            abilityMaterial = configuredAbilityMaterial;
            stationLight = configuredStationLight;
            kitLifetime = configuredKitLifetime;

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

            assembler =
                new CombatKitAssembler(factory);

            RefreshLight(false);
        }

        public bool TryAssemble(
            CombatKitRole role,
            out CombatKitReceipt receipt)
        {
            receipt = null;

            if (!isActiveAndEnabled || IsBusy)
            {
                return false;
            }

            CombatKitAssembler activeAssembler =
                assembler ?? new CombatKitAssembler(factory);

            receipt =
                activeAssembler.Assemble(
                    role,
                    nextSequence);

            nextSequence++;

            GameObject root =
                new GameObject(
                    $"{receipt.FactoryName} Kit - {receipt.Role}");

            SceneManager.MoveGameObjectToScene(
                root,
                gameObject.scene);

            root.transform.position =
                assemblyPoint.position;

            CreateUnitVisual(
                root.transform,
                receipt.Unit);

            CreateWeaponVisual(
                root.transform,
                receipt.Weapon);

            CreateAbilityVisual(
                root.transform,
                receipt.Ability);

            activePresenter =
                root.AddComponent<AbstractFactoryKitPresenter>();

            activePresenter.Configure(
                receipt,
                kitLifetime,
                HandleKitFinished);

            LastReceipt = receipt;
            SuccessfulAssemblyCount++;
            RefreshLight(true);

            return true;
        }

        public void ClearActiveKit()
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
            if (factory == null)
            {
                Debug.LogError(
                    $"[{nameof(AbstractFactoryFamilyStation)}] A concrete {nameof(ICombatKitFactory)} is required.",
                    this);

                return false;
            }

            if (assemblyPoint == null)
            {
                Debug.LogError(
                    $"[{nameof(AbstractFactoryFamilyStation)}] An assembly point is required.",
                    this);

                return false;
            }

            if (kitLifetime <= 0f ||
                float.IsNaN(kitLifetime) ||
                float.IsInfinity(kitLifetime))
            {
                Debug.LogError(
                    $"[{nameof(AbstractFactoryFamilyStation)}] Kit lifetime must be finite and greater than zero. Received: {kitLifetime}.",
                    this);

                return false;
            }

            return true;
        }

        private void HandleKitFinished(
            AbstractFactoryKitPresenter presenter)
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
                    ? baseLightIntensity * 2.4f
                    : baseLightIntensity;
        }

        private void CreateUnitVisual(
            Transform parent,
            IUnitProduct unit)
        {
            GameObject visual =
                GameObject.CreatePrimitive(
                    ToPrimitiveType(unit.VisualStyle));

            visual.name =
                $"Unit - {unit.DisplayName}";

            visual.transform.SetParent(parent);
            visual.transform.localPosition =
                new Vector3(-0.9f, 0f, 0f);

            visual.transform.localScale =
                UnitScale(unit);

            ApplyMaterial(
                visual,
                unitMaterial);
        }

        private void CreateWeaponVisual(
            Transform parent,
            IWeaponProduct weapon)
        {
            PrimitiveType primitive =
                weapon.VisualStyle == WeaponVisualStyle.Staff ||
                weapon.VisualStyle == WeaponVisualStyle.Blade
                    ? PrimitiveType.Cylinder
                    : PrimitiveType.Cube;

            GameObject visual =
                GameObject.CreatePrimitive(primitive);

            visual.name =
                $"Weapon - {weapon.DisplayName}";

            visual.transform.SetParent(parent);
            visual.transform.localPosition =
                new Vector3(0f, 0.08f, 0f);

            visual.transform.localScale =
                WeaponScale(weapon.VisualStyle);

            visual.transform.rotation =
                Quaternion.Euler(0f, 0f, -28f);

            ApplyMaterial(
                visual,
                weaponMaterial);
        }

        private void CreateAbilityVisual(
            Transform parent,
            IAbilityProduct ability)
        {
            PrimitiveType primitive =
                ability.VisualStyle == AbilityVisualStyle.Heal ||
                ability.VisualStyle == AbilityVisualStyle.Stim
                    ? PrimitiveType.Sphere
                    : PrimitiveType.Cylinder;

            GameObject visual =
                GameObject.CreatePrimitive(primitive);

            visual.name =
                $"Ability - {ability.DisplayName}";

            visual.transform.SetParent(parent);
            visual.transform.localPosition =
                new Vector3(0.9f, 0f, 0f);

            visual.transform.localScale =
                AbilityScale(ability.VisualStyle);

            ApplyMaterial(
                visual,
                abilityMaterial);
        }

        private static PrimitiveType ToPrimitiveType(
            UnitVisualStyle style)
        {
            switch (style)
            {
                case UnitVisualStyle.Capsule:
                    return PrimitiveType.Capsule;

                case UnitVisualStyle.Cube:
                    return PrimitiveType.Cube;

                case UnitVisualStyle.Sphere:
                    return PrimitiveType.Sphere;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(style),
                        style,
                        "Unsupported unit visual style.");
            }
        }

        private static Vector3 UnitScale(
            IUnitProduct unit)
        {
            float scale = unit.VisualScale;

            switch (unit.VisualStyle)
            {
                case UnitVisualStyle.Capsule:
                    return new Vector3(scale, scale * 1.2f, scale);

                case UnitVisualStyle.Cube:
                    return Vector3.one * scale;

                case UnitVisualStyle.Sphere:
                    return new Vector3(scale, scale * 0.75f, scale);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(unit.VisualStyle),
                        unit.VisualStyle,
                        "Unsupported unit visual style.");
            }
        }

        private static Vector3 WeaponScale(
            WeaponVisualStyle style)
        {
            switch (style)
            {
                case WeaponVisualStyle.Blade:
                    return new Vector3(0.16f, 0.8f, 0.16f);

                case WeaponVisualStyle.Bow:
                    return new Vector3(0.12f, 0.95f, 0.18f);

                case WeaponVisualStyle.Rifle:
                    return new Vector3(0.9f, 0.16f, 0.16f);

                case WeaponVisualStyle.Staff:
                    return new Vector3(0.14f, 0.95f, 0.14f);

                case WeaponVisualStyle.Tool:
                    return new Vector3(0.65f, 0.22f, 0.18f);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(style),
                        style,
                        "Unsupported weapon visual style.");
            }
        }

        private static Vector3 AbilityScale(
            AbilityVisualStyle style)
        {
            switch (style)
            {
                case AbilityVisualStyle.Shield:
                    return new Vector3(0.9f, 0.1f, 0.9f);

                case AbilityVisualStyle.Volley:
                    return new Vector3(0.72f, 0.12f, 0.72f);

                case AbilityVisualStyle.Heal:
                    return new Vector3(0.62f, 0.62f, 0.62f);

                case AbilityVisualStyle.Scan:
                    return new Vector3(0.78f, 0.08f, 0.78f);

                case AbilityVisualStyle.Repair:
                    return new Vector3(0.52f, 0.52f, 0.52f);

                case AbilityVisualStyle.Stim:
                    return new Vector3(0.58f, 0.58f, 0.58f);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(style),
                        style,
                        "Unsupported ability visual style.");
            }
        }

        private static void ApplyMaterial(
            GameObject target,
            Material material)
        {
            if (material == null)
            {
                return;
            }

            Renderer renderer =
                target.GetComponent<Renderer>();

            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }
    }
}
