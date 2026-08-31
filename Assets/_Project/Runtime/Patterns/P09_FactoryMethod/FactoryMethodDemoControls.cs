using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public sealed class FactoryMethodDemoControls : MonoBehaviour
    {
        [SerializeField]
        private FactoryMethodCreatorStation scoutStation;

        [SerializeField]
        private FactoryMethodCreatorStation bruteStation;

        [SerializeField]
        private FactoryMethodCreatorStation droneStation;

        public void Configure(
            FactoryMethodCreatorStation configuredScoutStation,
            FactoryMethodCreatorStation configuredBruteStation,
            FactoryMethodCreatorStation configuredDroneStation)
        {
            scoutStation = configuredScoutStation;
            bruteStation = configuredBruteStation;
            droneStation = configuredDroneStation;
        }

        private void Start()
        {
            if (scoutStation != null &&
                bruteStation != null &&
                droneStation != null)
            {
                return;
            }

            Debug.LogError(
                $"[{nameof(FactoryMethodDemoControls)}] Scout, Brute and Drone creator stations are required.",
                this);

            enabled = false;
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                scoutStation.TryDeploy(out _);
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                bruteStation.TryDeploy(out _);
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                droneStation.TryDeploy(out _);
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                scoutStation.ClearActiveProduct();
                bruteStation.ClearActiveProduct();
                droneStation.ClearActiveProduct();
            }
        }
    }
}
