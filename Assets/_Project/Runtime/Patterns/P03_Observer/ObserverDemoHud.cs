using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ObserverPattern
{
    [DisallowMultipleComponent]
    public sealed class ObserverDemoHud : HealthObserverBehaviour
    {
        private HealthSnapshot lastSnapshot;
        private bool hasSnapshot;

        public override void OnHealthChanged(HealthSnapshot snapshot)
        {
            lastSnapshot = snapshot;
            hasSnapshot = true;
        }

        private void OnGUI()
        {
            if (!hasSnapshot)
            {
                return;
            }

            GUILayout.BeginArea(
                new Rect(20f, 20f, 470f, 225f),
                GUI.skin.box);

            GUILayout.Label("03 — Observer Pattern");
            GUILayout.Space(6f);
            GUILayout.Label(
                $"Health: {lastSnapshot.Current} / {lastSnapshot.Maximum}");
            GUILayout.Label(
                $"Registered observers: {Subject.ObserverCount}");
            GUILayout.Space(6f);
            GUILayout.Label("Space — Take 20 damage");
            GUILayout.Label("H — Heal 10");
            GUILayout.Label("R — Reset health");
            GUILayout.Space(6f);
            GUILayout.Label(
                "Color, health bar and HUD update through notifications.");

            GUILayout.EndArea();
        }
    }
}
