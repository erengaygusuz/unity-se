using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.SingletonPattern
{
    [DisallowMultipleComponent]
    public sealed class SingletonDemoHud : MonoBehaviour
    {
        private void Start()
        {
            if (GameClock.Instance == null)
            {
                Debug.LogError(
                    $"[{nameof(SingletonDemoHud)}] {nameof(GameClock)}.Instance is required.",
                    this);

                enabled = false;
            }
        }

        private void OnGUI()
        {
            if (GameClock.Instance == null)
            {
                return;
            }

            GUILayout.BeginArea(
                new Rect(20f, 20f, 430f, 210f),
                GUI.skin.box);

            GUILayout.Label("02 — Singleton Pattern");
            GUILayout.Space(6f);
            GUILayout.Label(
                $"Global clock instance ID: {GameClock.Instance.GetInstanceID()}");
            GUILayout.Label(
                $"Elapsed: {GameClock.Instance.ElapsedSeconds:F2} seconds");
            GUILayout.Label(
                $"Time scale: {GameClock.Instance.TimeScale:F1}");
            GUILayout.Space(6f);
            GUILayout.Label("R — Reset the global clock");
            GUILayout.Label("Space — Pause / Resume");
            GUILayout.Space(6f);
            GUILayout.Label(
                "The Cube and Sphere both read the same GameClock.Instance.");

            GUILayout.EndArea();
        }
    }
}
