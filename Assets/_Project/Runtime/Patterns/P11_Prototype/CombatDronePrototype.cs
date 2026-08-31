using System;
using System.Collections.Generic;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    public sealed class CombatDronePrototype :
        IPrototype<CombatDronePrototype>
    {
        private readonly List<PrototypeModule> modules;

        public CombatDronePrototype(
            string modelName,
            PrototypeFrameStyle frameStyle,
            float visualScale,
            int maximumIntegrity,
            IEnumerable<PrototypeModule> configuredModules)
        {
            ValidateModelName(modelName);

            if (!Enum.IsDefined(typeof(PrototypeFrameStyle), frameStyle))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(frameStyle),
                    frameStyle,
                    "Unsupported prototype frame style.");
            }

            if (visualScale <= 0f ||
                float.IsNaN(visualScale) ||
                float.IsInfinity(visualScale))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(visualScale),
                    visualScale,
                    "Visual scale must be finite and greater than zero.");
            }

            if (maximumIntegrity <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximumIntegrity),
                    maximumIntegrity,
                    "Maximum integrity must be greater than zero.");
            }

            if (configuredModules == null)
            {
                throw new ArgumentNullException(nameof(configuredModules));
            }

            modules = new List<PrototypeModule>();

            foreach (PrototypeModule module in configuredModules)
            {
                if (module == null)
                {
                    throw new ArgumentException(
                        "Prototype modules cannot contain null entries.",
                        nameof(configuredModules));
                }

                modules.Add(module.Clone());
            }

            if (modules.Count == 0)
            {
                throw new ArgumentException(
                    "At least one prototype module is required.",
                    nameof(configuredModules));
            }

            ModelName = modelName;
            FrameStyle = frameStyle;
            VisualScale = visualScale;
            MaximumIntegrity = maximumIntegrity;
        }

        public string ModelName { get; private set; }

        public PrototypeFrameStyle FrameStyle { get; }

        public float VisualScale { get; }

        public int MaximumIntegrity { get; }

        public IReadOnlyList<PrototypeModule> Modules => modules;

        public CombatDronePrototype Clone()
        {
            return new CombatDronePrototype(
                ModelName,
                FrameStyle,
                VisualScale,
                MaximumIntegrity,
                modules);
        }

        public void Rename(string modelName)
        {
            ValidateModelName(modelName);
            ModelName = modelName;
        }

        public void UpgradeModule(
            int moduleIndex,
            int amount)
        {
            if (moduleIndex < 0 || moduleIndex >= modules.Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(moduleIndex),
                    moduleIndex,
                    "Module index is outside the prototype module collection.");
            }

            modules[moduleIndex].Upgrade(amount);
        }

        private static void ValidateModelName(string modelName)
        {
            if (string.IsNullOrWhiteSpace(modelName))
            {
                throw new ArgumentException(
                    "Prototype model name is required.",
                    nameof(modelName));
            }
        }
    }
}
