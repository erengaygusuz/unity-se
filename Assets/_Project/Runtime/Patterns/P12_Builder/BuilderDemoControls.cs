using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public sealed class BuilderDemoControls : MonoBehaviour
    {
        [SerializeField]
        private RobotAssemblyWorkshop workshop;

        public void Configure(
            RobotAssemblyWorkshop configuredWorkshop)
        {
            workshop = configuredWorkshop;
        }

        private void Start()
        {
            if (workshop != null)
            {
                return;
            }

            Debug.LogError(
                $"[{nameof(BuilderDemoControls)}] A robot assembly workshop is required.",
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
                workshop.TryBuild(
                    RobotRecipe.Scout,
                    out _);
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                workshop.TryBuild(
                    RobotRecipe.Worker,
                    out _);
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                workshop.TryBuild(
                    RobotRecipe.Guardian,
                    out _);
            }

            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                workshop.ClearBuiltRobots();
            }
        }
    }
}
