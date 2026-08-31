using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    [CreateAssetMenu(
        fileName = "DronePrototype",
        menuName = "Unity Design Patterns/Prototype/Drone Prototype")]
    public sealed class DronePrototypeAsset : ScriptableObject
    {
        [SerializeField]
        private string modelName = "Configured Drone";

        [SerializeField]
        private PrototypeFrameStyle frameStyle;

        [SerializeField]
        [Min(0.1f)]
        private float visualScale = 1f;

        [SerializeField]
        [Min(1)]
        private int maximumIntegrity = 100;

        [SerializeField]
        private PrototypeModuleConfiguration[] modules =
            Array.Empty<PrototypeModuleConfiguration>();

        public string ModelName => modelName;

        public void Configure(
            string configuredModelName,
            PrototypeFrameStyle configuredFrameStyle,
            float configuredVisualScale,
            int configuredMaximumIntegrity,
            PrototypeModuleConfiguration[] configuredModules)
        {
            modelName = configuredModelName;
            frameStyle = configuredFrameStyle;
            visualScale = configuredVisualScale;
            maximumIntegrity = configuredMaximumIntegrity;
            modules = configuredModules;
        }

        public CombatDronePrototype CreateRuntimePrototype()
        {
            if (modules == null)
            {
                throw new InvalidOperationException(
                    "Prototype module configuration is required.");
            }

            var runtimeModules =
                new PrototypeModule[modules.Length];

            for (int i = 0; i < modules.Length; i++)
            {
                PrototypeModuleConfiguration configuration = modules[i];

                if (configuration == null)
                {
                    throw new InvalidOperationException(
                        $"Prototype module configuration at index {i} is missing.");
                }

                runtimeModules[i] =
                    configuration.CreateRuntimeModule();
            }

            return new CombatDronePrototype(
                modelName,
                frameStyle,
                visualScale,
                maximumIntegrity,
                runtimeModules);
        }
    }
}
