using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.ComponentPattern
{
    [DisallowMultipleComponent]
    public sealed class ComponentDemoHud : MonoBehaviour
    {
        [SerializeField] private ActorHealth actorHealth;

        public void Configure(ActorHealth health)
        {
            actorHealth = health;
        }

        private void Awake()
        {
            if (actorHealth == null)
            {
                Debug.LogError(
                    $"[{nameof(ComponentDemoHud)}] An {nameof(ActorHealth)} reference is required.",
                    this);

                enabled = false;
            }
        }

        private void OnGUI()
        {
            if (actorHealth == null)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(20f, 20f, 390f, 175f), GUI.skin.box);
            GUILayout.Label("01 — Component Pattern");
            GUILayout.Space(6f);
            GUILayout.Label($"Health: {actorHealth.Current} / {actorHealth.Maximum}");
            GUILayout.Label("WASD — Move");
            GUILayout.Label("R — Restore health");
            GUILayout.Label("Enter the red zone to take 25 damage.");
            GUILayout.Space(6f);
            GUILayout.Label("Actor = Movement + Health + Visual + Reset components");
            GUILayout.EndArea();
        }
    }
}
