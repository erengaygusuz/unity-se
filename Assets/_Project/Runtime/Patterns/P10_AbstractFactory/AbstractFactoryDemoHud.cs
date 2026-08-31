using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.AbstractFactoryPattern
{
    public sealed class AbstractFactoryDemoHud : MonoBehaviour
    {
        [SerializeField]
        private AbstractFactoryFamilyStation fantasyStation;

        [SerializeField]
        private AbstractFactoryFamilyStation sciFiStation;

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle boxStyle;

        public void Configure(
            AbstractFactoryFamilyStation configuredFantasyStation,
            AbstractFactoryFamilyStation configuredSciFiStation)
        {
            fantasyStation = configuredFantasyStation;
            sciFiStation = configuredSciFiStation;
        }

        private void Start()
        {
            if (fantasyStation != null &&
                sciFiStation != null)
            {
                return;
            }

            Debug.LogError(
                $"[{nameof(AbstractFactoryDemoHud)}] Fantasy and Sci-Fi family stations are required.",
                this);

            enabled = false;
        }

        private void OnGUI()
        {
            if (fantasyStation == null ||
                sciFiStation == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(
                new Rect(18f, 18f, 470f, 260f),
                boxStyle);

            GUILayout.Label(
                "10 — Abstract Factory",
                titleStyle);

            GUILayout.Space(6f);

            GUILayout.Label(
                "1 — Frontline kit  |  2 — Ranged kit  |  3 — Support kit",
                bodyStyle);

            GUILayout.Label(
                "C — clear active kits",
                bodyStyle);

            GUILayout.Space(8f);

            DrawStation(fantasyStation);
            DrawStation(sciFiStation);

            GUILayout.Space(8f);

            GUILayout.Label(
                "Each factory creates a compatible family: Unit + Weapon + Ability.",
                bodyStyle);

            GUILayout.Label(
                "Fantasy and Sci-Fi factories create the same product categories, but never mix their themes.",
                bodyStyle);

            GUILayout.EndArea();
        }

        private void DrawStation(
            AbstractFactoryFamilyStation station)
        {
            string state =
                station.IsBusy
                    ? "busy"
                    : "ready";

            string family =
                station.Factory != null
                    ? station.Factory.FamilyName
                    : "Missing Factory";

            GUILayout.Label(
                $"{family}: {state}, kits {station.SuccessfulAssemblyCount}",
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
