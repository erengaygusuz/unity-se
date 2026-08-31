using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    [DisallowMultipleComponent]
    public sealed class StateDemoHud : MonoBehaviour
    {
        [SerializeField]
        private StateEnemyController enemy;

        public void Configure(StateEnemyController stateEnemy)
        {
            enemy = stateEnemy;
        }

        private void OnGUI()
        {
            if (enemy == null)
            {
                return;
            }

            GUI.Box(
                new Rect(16f, 16f, 360f, 154f),
                "05 — State Pattern");

            GUI.Label(
                new Rect(32f, 48f, 320f, 24f),
                $"Current State: {enemy.CurrentState}");

            GUI.Label(
                new Rect(32f, 74f, 320f, 24f),
                $"Target Distance: {enemy.DistanceToTarget:0.00}");

            GUI.Label(
                new Rect(32f, 104f, 320f, 24f),
                "WASD — Move target");

            GUI.Label(
                new Rect(32f, 128f, 320f, 24f),
                "R — Reset demo");
        }
    }
}
