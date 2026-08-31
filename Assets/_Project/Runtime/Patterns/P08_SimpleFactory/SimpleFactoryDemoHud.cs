using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public sealed class SimpleFactoryDemoHud : MonoBehaviour
    {
        [SerializeField]
        private SimpleFactorySpawner spawner;

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle boxStyle;

        public void Configure(SimpleFactorySpawner configuredSpawner)
        {
            spawner = configuredSpawner;
        }

        private void Start()
        {
            if (spawner == null)
            {
                Debug.LogError(
                    $"[{nameof(SimpleFactoryDemoHud)}] A {nameof(SimpleFactorySpawner)} reference is required.",
                    this);

                enabled = false;
            }
        }

        private void OnGUI()
        {
            if (spawner == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(
                new Rect(18f, 18f, 410f, 270f),
                boxStyle);

            GUILayout.Label(
                "08 — Simple Factory",
                titleStyle);

            GUILayout.Space(6f);

            GUILayout.Label(
                "1  Scout   — fast capsule",
                bodyStyle);

            GUILayout.Label(
                "2  Brute   — tough cube",
                bodyStyle);

            GUILayout.Label(
                "3  Drone   — balanced sphere",
                bodyStyle);

            GUILayout.Label(
                "Space      — random product",
                bodyStyle);

            GUILayout.Label(
                "C          — clear active products",
                bodyStyle);

            GUILayout.Space(8f);

            GUILayout.Label(
                $"Active products: {spawner.ActiveCount}/{spawner.MaximumActiveProducts}",
                bodyStyle);

            string last =
                spawner.HasLastSpawnedType
                    ? spawner.LastSpawnedType.ToString()
                    : "None";

            GUILayout.Label(
                $"Last factory request: {last}",
                bodyStyle);

            GUILayout.Space(8f);

            GUILayout.Label(
                "One EnemyFactory decides which concrete product is created. The caller asks only for an EnemyType.",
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
