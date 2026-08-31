using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public sealed class RobotAssemblyPresenter : MonoBehaviour
    {
        private readonly List<Renderer> stagedRenderers =
            new List<Renderer>();

        private Coroutine revealRoutine;

        public RobotBlueprint Blueprint { get; private set; }

        public void Configure(
            RobotBlueprint blueprint,
            Material chassisMaterial,
            Material locomotionMaterial,
            Material toolMaterial,
            Material sensorMaterial)
        {
            Blueprint =
                blueprint ??
                throw new ArgumentNullException(nameof(blueprint));

            BuildVisual(
                chassisMaterial,
                locomotionMaterial,
                toolMaterial,
                sensorMaterial);

            revealRoutine =
                StartCoroutine(RevealParts());
        }

        private void OnDestroy()
        {
            if (revealRoutine != null)
            {
                StopCoroutine(revealRoutine);
                revealRoutine = null;
            }
        }

        private void BuildVisual(
            Material chassisMaterial,
            Material locomotionMaterial,
            Material toolMaterial,
            Material sensorMaterial)
        {
            CreateChassis(chassisMaterial);
            CreateLocomotion(locomotionMaterial);
            CreateTool(toolMaterial);

            if (Blueprint.Sensor != RobotSensor.None)
            {
                CreateSensor(sensorMaterial);
            }
        }

        private void CreateChassis(Material material)
        {
            PrimitiveType primitive =
                Blueprint.Chassis == RobotChassis.Utility
                    ? PrimitiveType.Cylinder
                    : PrimitiveType.Cube;

            GameObject chassis =
                GameObject.CreatePrimitive(primitive);

            chassis.name =
                $"Chassis - {Blueprint.Chassis}";

            chassis.transform.SetParent(transform);
            chassis.transform.localPosition =
                new Vector3(0f, 1.3f, 0f);

            switch (Blueprint.Chassis)
            {
                case RobotChassis.Light:
                    chassis.transform.localScale =
                        new Vector3(1.15f, 0.8f, 0.85f);
                    break;

                case RobotChassis.Utility:
                    chassis.transform.localScale =
                        new Vector3(0.95f, 0.65f, 0.95f);
                    break;

                case RobotChassis.Heavy:
                    chassis.transform.localScale =
                        new Vector3(1.65f, 1.1f, 1.15f);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(Blueprint.Chassis),
                        Blueprint.Chassis,
                        "Unsupported chassis.");
            }

            RegisterRenderer(chassis, material);
        }

        private void CreateLocomotion(Material material)
        {
            switch (Blueprint.Locomotion)
            {
                case RobotLocomotion.Legs:
                    CreatePart(
                        "Left Leg",
                        PrimitiveType.Capsule,
                        new Vector3(-0.42f, 0.35f, 0f),
                        new Vector3(0.32f, 0.65f, 0.32f),
                        material);

                    CreatePart(
                        "Right Leg",
                        PrimitiveType.Capsule,
                        new Vector3(0.42f, 0.35f, 0f),
                        new Vector3(0.32f, 0.65f, 0.32f),
                        material);
                    break;

                case RobotLocomotion.Wheels:
                    CreateWheel(
                        "Left Wheel",
                        new Vector3(-0.72f, 0.38f, 0f),
                        material);

                    CreateWheel(
                        "Right Wheel",
                        new Vector3(0.72f, 0.38f, 0f),
                        material);
                    break;

                case RobotLocomotion.Tracks:
                    CreatePart(
                        "Left Track",
                        PrimitiveType.Cube,
                        new Vector3(-0.75f, 0.28f, 0f),
                        new Vector3(0.48f, 0.38f, 1.35f),
                        material);

                    CreatePart(
                        "Right Track",
                        PrimitiveType.Cube,
                        new Vector3(0.75f, 0.28f, 0f),
                        new Vector3(0.48f, 0.38f, 1.35f),
                        material);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(Blueprint.Locomotion),
                        Blueprint.Locomotion,
                        "Unsupported locomotion.");
            }
        }

        private void CreateTool(Material material)
        {
            switch (Blueprint.Tool)
            {
                case RobotTool.PulseBlaster:
                    CreatePart(
                        "Pulse Blaster",
                        PrimitiveType.Cylinder,
                        new Vector3(0.92f, 1.35f, 0f),
                        new Vector3(0.18f, 0.65f, 0.18f),
                        material,
                        Quaternion.Euler(0f, 0f, 90f));
                    break;

                case RobotTool.RepairArm:
                    CreatePart(
                        "Repair Arm",
                        PrimitiveType.Cube,
                        new Vector3(0.95f, 1.25f, 0f),
                        new Vector3(0.8f, 0.2f, 0.2f),
                        material,
                        Quaternion.Euler(0f, 0f, -18f));
                    break;

                case RobotTool.ShieldEmitter:
                    CreatePart(
                        "Shield Emitter",
                        PrimitiveType.Sphere,
                        new Vector3(0f, 1.45f, -0.78f),
                        new Vector3(0.52f, 0.16f, 0.52f),
                        material);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(Blueprint.Tool),
                        Blueprint.Tool,
                        "Unsupported tool.");
            }
        }

        private void CreateSensor(Material material)
        {
            Vector3 scale =
                Blueprint.Sensor == RobotSensor.LongRange
                    ? new Vector3(0.32f, 0.32f, 0.62f)
                    : new Vector3(0.42f, 0.24f, 0.42f);

            CreatePart(
                $"Sensor - {Blueprint.Sensor}",
                PrimitiveType.Sphere,
                new Vector3(0f, 2.15f, 0f),
                scale,
                material);
        }

        private void CreateWheel(
            string name,
            Vector3 localPosition,
            Material material)
        {
            CreatePart(
                name,
                PrimitiveType.Cylinder,
                localPosition,
                new Vector3(0.48f, 0.18f, 0.48f),
                material,
                Quaternion.Euler(90f, 0f, 0f));
        }

        private void CreatePart(
            string name,
            PrimitiveType primitive,
            Vector3 localPosition,
            Vector3 localScale,
            Material material,
            Quaternion? localRotation = null)
        {
            GameObject part =
                GameObject.CreatePrimitive(primitive);

            part.name = name;
            part.transform.SetParent(transform);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.transform.localRotation =
                localRotation ?? Quaternion.identity;

            RegisterRenderer(part, material);
        }

        private void RegisterRenderer(
            GameObject target,
            Material material)
        {
            Renderer renderer =
                target.GetComponent<Renderer>();

            if (renderer == null)
            {
                return;
            }

            if (material != null)
            {
                renderer.sharedMaterial = material;
            }

            stagedRenderers.Add(renderer);
            renderer.enabled = false;
        }

        private IEnumerator RevealParts()
        {
            for (int i = 0; i < stagedRenderers.Count; i++)
            {
                Renderer renderer = stagedRenderers[i];

                if (renderer != null)
                {
                    renderer.enabled = true;
                }

                yield return new WaitForSeconds(0.12f);
            }

            revealRoutine = null;
        }
    }
}
