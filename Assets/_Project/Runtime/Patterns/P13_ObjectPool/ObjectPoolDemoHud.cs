using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObjectPoolPattern
{
    public sealed class ObjectPoolDemoHud : MonoBehaviour
    {
        [SerializeField]
        private ProjectilePoolController2D controller;

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle emphasisStyle;
        private GUIStyle boxStyle;

        public void Configure(
            ProjectilePoolController2D configuredController)
        {
            controller = configuredController;
        }

        private void Start()
        {
            if (controller != null)
            {
                return;
            }

            Debug.LogError(
                $"[{nameof(ObjectPoolDemoHud)}] A projectile pool controller is required.",
                this);

            enabled = false;
        }

        private void OnGUI()
        {
            if (controller == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(
                new Rect(18f, 18f, 460f, 285f),
                boxStyle);

            GUILayout.Label(
                "13 — Object Pool",
                titleStyle);

            GUILayout.Space(4f);

            GUILayout.Label(
                "F Fire   Space Burst x6   R Return All",
                bodyStyle);

            GUILayout.Space(6f);

            GUILayout.Label(
                $"Created once: {controller.CreatedObjectCount}",
                emphasisStyle);

            GUILayout.Label(
                $"Active: {controller.ActiveCount}   Available: {controller.AvailableCount}",
                bodyStyle);

            GUILayout.Label(
                $"Acquisitions: {controller.AcquireCount}",
                bodyStyle);

            GUILayout.Label(
                $"Returns: {controller.ReleaseCount}",
                bodyStyle);

            GUILayout.Label(
                $"Peak active: {controller.PeakActiveCount}",
                bodyStyle);

            GUILayout.Label(
                $"Last pool slot: {controller.LastProjectileSlot}",
                bodyStyle);

            GUILayout.Space(6f);

            GUILayout.Label(
                "Fire repeated bursts after recycling. Created-object count stays fixed while acquisitions keep increasing.",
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
                            new Color(0.96f, 0.98f, 1f)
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
                            new Color(0.84f, 0.9f, 0.96f)
                    }
                };

            emphasisStyle =
                new GUIStyle(bodyStyle)
                {
                    fontStyle = FontStyle.Bold,
                    normal =
                    {
                        textColor =
                            new Color(0.44f, 0.96f, 0.68f)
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
