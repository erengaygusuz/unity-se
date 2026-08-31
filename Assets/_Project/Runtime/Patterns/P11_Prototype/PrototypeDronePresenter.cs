using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public sealed class PrototypeDronePresenter : MonoBehaviour
    {
        private readonly List<Transform> moduleVisuals =
            new List<Transform>();

        private TextMesh label;

        public CombatDronePrototype Prototype { get; private set; }

        public void Configure(
            CombatDronePrototype prototype,
            Material bodyMaterial,
            Material moduleMaterial)
        {
            Prototype =
                prototype ??
                throw new ArgumentNullException(nameof(prototype));

            CreateBody(bodyMaterial);
            CreateModules(moduleMaterial);
            CreateLabel();
            RefreshPresentation();
        }

        public void RefreshPresentation()
        {
            if (Prototype == null)
            {
                throw new InvalidOperationException(
                    "Presenter must be configured before it can refresh.");
            }

            for (int i = 0; i < moduleVisuals.Count; i++)
            {
                int power = Prototype.Modules[i].Power;
                float scale =
                    Mathf.Clamp(
                        0.22f + (power * 0.012f),
                        0.28f,
                        0.72f);

                moduleVisuals[i].localScale =
                    Vector3.one * scale;
            }

            if (label != null)
            {
                label.text =
                    $"{Prototype.ModelName}\n" +
                    $"{Prototype.Modules[0].DisplayName}: {Prototype.Modules[0].Power}";
            }
        }

        private void Update()
        {
            transform.Rotate(
                Vector3.up,
                18f * Time.deltaTime,
                Space.World);
        }

        private void CreateBody(Material material)
        {
            GameObject body =
                GameObject.CreatePrimitive(
                    ToPrimitiveType(Prototype.FrameStyle));

            body.name = "Prototype Body";
            body.transform.SetParent(transform, false);
            body.transform.localScale =
                Vector3.one * Prototype.VisualScale;

            ApplyMaterial(body, material);
        }

        private void CreateModules(Material material)
        {
            for (int i = 0; i < Prototype.Modules.Count; i++)
            {
                GameObject module =
                    GameObject.CreatePrimitive(
                        i % 2 == 0
                            ? PrimitiveType.Sphere
                            : PrimitiveType.Cube);

                module.name =
                    $"Module - {Prototype.Modules[i].DisplayName}";

                module.transform.SetParent(transform, false);
                module.transform.localPosition =
                    new Vector3(
                        i % 2 == 0 ? -0.95f : 0.95f,
                        0.15f + (i * 0.18f),
                        0f);

                ApplyMaterial(module, material);
                moduleVisuals.Add(module.transform);
            }
        }

        private void CreateLabel()
        {
            var labelObject =
                new GameObject("Clone Label");

            labelObject.transform.SetParent(transform, false);
            labelObject.transform.localPosition =
                new Vector3(0f, 1.55f, 0f);

            label = labelObject.AddComponent<TextMesh>();
            label.anchor = TextAnchor.LowerCenter;
            label.alignment = TextAlignment.Center;
            label.characterSize = 0.12f;
            label.fontSize = 36;
            label.color = new Color(0.92f, 0.95f, 1f);
        }

        private static PrimitiveType ToPrimitiveType(
            PrototypeFrameStyle frameStyle)
        {
            switch (frameStyle)
            {
                case PrototypeFrameStyle.Capsule:
                    return PrimitiveType.Capsule;

                case PrototypeFrameStyle.Cube:
                    return PrimitiveType.Cube;

                case PrototypeFrameStyle.Sphere:
                    return PrimitiveType.Sphere;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(frameStyle),
                        frameStyle,
                        "Unsupported prototype frame style.");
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

            Renderer renderer = target.GetComponent<Renderer>();

            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }
    }
}
