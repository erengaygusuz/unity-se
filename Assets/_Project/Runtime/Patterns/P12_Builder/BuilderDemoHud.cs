using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public sealed class BuilderDemoHud : MonoBehaviour
    {
        [SerializeField]
        private RobotAssemblyWorkshop workshop;

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle emphasisStyle;
        private GUIStyle boxStyle;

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
                $"[{nameof(BuilderDemoHud)}] A robot assembly workshop is required.",
                this);

            enabled = false;
        }

        private void OnGUI()
        {
            if (workshop == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(
                new Rect(18f, 18f, 485f, 285f),
                boxStyle);

            GUILayout.Label(
                "12 — Builder",
                titleStyle);

            GUILayout.Space(4f);

            GUILayout.Label(
                "1 Scout   2 Worker   3 Guardian   C Clear",
                bodyStyle);

            GUILayout.Space(6f);

            GUILayout.Label(
                $"Built robots: {workshop.BuiltRobotCount}",
                emphasisStyle);

            if (workshop.LastBuiltRobot != null)
            {
                RobotBlueprint blueprint =
                    workshop.LastBuiltRobot.Blueprint;

                GUILayout.Label(
                    $"Latest: {blueprint.DisplayName}",
                    bodyStyle);

                GUILayout.Label(
                    $"{blueprint.Chassis} chassis • {blueprint.Locomotion}",
                    bodyStyle);

                GUILayout.Label(
                    $"{blueprint.Tool} • {blueprint.Sensor}",
                    bodyStyle);

                GUILayout.Label(
                    $"Battery: {blueprint.BatteryCapacity}",
                    bodyStyle);
            }

            GUILayout.Space(6f);

            GUILayout.Label(
                "Director selects a recipe; Builder performs the construction steps and returns one configured RobotBlueprint.",
                bodyStyle);

            GUILayout.EndArea();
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
                            new Color(0.96f, 0.97f, 1f)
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
                            new Color(0.84f, 0.89f, 0.96f)
                    }
                };

            emphasisStyle =
                new GUIStyle(bodyStyle)
                {
                    fontStyle = FontStyle.Bold,
                    normal =
                    {
                        textColor =
                            new Color(0.42f, 0.9f, 0.72f)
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
