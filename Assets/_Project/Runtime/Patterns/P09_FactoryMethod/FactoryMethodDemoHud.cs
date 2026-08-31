using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.FactoryMethodPattern
{
    public sealed class FactoryMethodDemoHud : MonoBehaviour
    {
        [SerializeField]
        private FactoryMethodCreatorStation scoutStation;

        [SerializeField]
        private FactoryMethodCreatorStation bruteStation;

        [SerializeField]
        private FactoryMethodCreatorStation droneStation;

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle boxStyle;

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
                $"[{nameof(FactoryMethodDemoHud)}] Scout, Brute and Drone creator stations are required.",
                this);

            enabled = false;
        }

        private void OnGUI()
        {
            if (scoutStation == null ||
                bruteStation == null ||
                droneStation == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(
                new Rect(18f, 18f, 430f, 250f),
                boxStyle);

            GUILayout.Label(
                "09 — Factory Method",
                titleStyle);

            GUILayout.Space(6f);

            GUILayout.Label(
                "1 — Scout Creator  |  2 — Brute Creator  |  3 — Drone Creator",
                bodyStyle);

            GUILayout.Label(
                "R — clear active products",
                bodyStyle);

            GUILayout.Space(8f);

            DrawStation("Scout Creator", scoutStation);
            DrawStation("Brute Creator", bruteStation);
            DrawStation("Drone Creator", droneStation);

            GUILayout.Space(8f);

            GUILayout.Label(
                "Each creator subclass overrides CreateEnemy(). The shared Deploy() workflow does not switch on an enemy type.",
                bodyStyle);

            GUILayout.EndArea();
        }

        private void DrawStation(
            string label,
            FactoryMethodCreatorStation station)
        {
            string state =
                station.IsBusy
                    ? "busy"
                    : "ready";

            GUILayout.Label(
                $"{label}: {state}, deployments {station.SuccessfulDeploymentCount}",
                bodyStyle);
        }

        private void EnsureStyles()
        {
            if (titleStyle != null)
            {
                return;
            }

            titleStyle =
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 21,
                    fontStyle = FontStyle.Bold,
                    normal =
                    {
                        textColor =
                            new Color(0.95f, 0.96f, 1f)
                    }
                };

            bodyStyle =
                new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true,
                    normal =
                    {
                        textColor =
                            new Color(0.86f, 0.88f, 0.92f)
                    }
                };

            boxStyle =
                new GUIStyle(GUI.skin.box)
                {
                    padding =
                        new RectOffset(14, 14, 12, 12)
                };
        }
    }
}
