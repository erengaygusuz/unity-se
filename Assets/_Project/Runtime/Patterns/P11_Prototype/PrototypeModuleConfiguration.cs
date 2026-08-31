using System;

namespace Fotbiler.UnityDesignPatterns.PrototypePattern
{
    [Serializable]
    public sealed class PrototypeModuleConfiguration
    {
        public PrototypeModuleConfiguration(
            string displayName,
            int power)
        {
            this.displayName = displayName;
            this.power = power;
        }

        public string displayName;

        public int power = 1;

        public PrototypeModule CreateRuntimeModule()
        {
            return new PrototypeModule(
                displayName,
                power);
        }
    }
}
