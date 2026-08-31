using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    [DisallowMultipleComponent]
    public sealed class StrategyDemoHud : MonoBehaviour
    {
        [SerializeField]
        private StrategyWeaponController weapon;

        public void Configure(StrategyWeaponController strategyWeapon)
        {
            weapon = strategyWeapon;
        }

        private void OnGUI()
        {
            if (weapon == null)
            {
                return;
            }

            GUI.Box(
                new Rect(16f, 16f, 380f, 188f),
                "06 — Strategy Pattern");

            GUI.Label(
                new Rect(32f, 48f, 340f, 24f),
                $"Current Strategy: {weapon.CurrentStrategy}");

            GUI.Label(
                new Rect(32f, 74f, 340f, 24f),
                $"Projectiles Spawned: {weapon.SpawnedProjectileCount}");

            GUI.Label(
                new Rect(32f, 100f, 340f, 24f),
                "1 — Precision   2 — Spread   3 — Burst");

            GUI.Label(
                new Rect(32f, 126f, 340f, 24f),
                "Space — Fire");

            GUI.Label(
                new Rect(32f, 152f, 340f, 24f),
                "R — Reset targets");

            GUI.Label(
                new Rect(32f, 176f, 340f, 24f),
                weapon.IsFiring ? "Status: Firing" : "Status: Ready");
        }
    }
}
