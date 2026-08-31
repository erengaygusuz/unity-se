using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    public sealed class CommandDemoHud : MonoBehaviour
    {
        [SerializeField]
        private CommandDemoController controller;

        public void Configure(CommandDemoController demoController)
        {
            controller = demoController;
        }

        private void OnGUI()
        {
            if (controller == null)
            {
                return;
            }

            GUI.Box(
                new Rect(16f, 16f, 420f, 256f),
                "07 — Command Pattern");

            GUI.Label(
                new Rect(32f, 48f, 380f, 24f),
                $"Robot: {controller.CurrentPose}");

            GUI.Label(
                new Rect(32f, 72f, 380f, 24f),
                $"History: {controller.HistoryCount}   Redo: {controller.RedoCount}");

            GUI.Label(
                new Rect(32f, 96f, 380f, 24f),
                $"Last Command: {controller.LastCommandName}");

            GUI.Label(
                new Rect(32f, 120f, 380f, 24f),
                $"Tool: {(controller.IsToolActive ? "ACTIVE" : "inactive")}");

            GUI.Label(
                new Rect(32f, 146f, 380f, 24f),
                "W/S — Move   A/D — Turn   F — Activate beacon");

            GUI.Label(
                new Rect(32f, 170f, 380f, 24f),
                "Z — Undo   Y — Redo   P — Replay");

            GUI.Label(
                new Rect(32f, 194f, 380f, 24f),
                "C — Clear history   R — Reset   Esc — Cancel replay");

            string status =
                controller.IsReplaying
                    ? $"REPLAYING ({controller.ReplayCompletedCommandCount}/{controller.HistoryCount})"
                    : "READY";

            GUI.Label(
                new Rect(32f, 222f, 380f, 24f),
                $"Status: {status}");

            GUI.Label(
                new Rect(32f, 246f, 380f, 24f),
                "Beacon cell: (3, 5)");
        }
    }
}
