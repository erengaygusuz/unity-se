using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fotbiler.UnityDesignPatterns.SimpleFactoryPattern
{
    public sealed class SimpleFactoryDemoControls : MonoBehaviour
    {
        [SerializeField]
        private SimpleFactorySpawner spawner;

        private readonly System.Random random =
            new System.Random(1337);

        public void Configure(SimpleFactorySpawner configuredSpawner)
        {
            spawner = configuredSpawner;
        }

        private void Start()
        {
            if (spawner == null)
            {
                Debug.LogError(
                    $"[{nameof(SimpleFactoryDemoControls)}] A {nameof(SimpleFactorySpawner)} reference is required.",
                    this);

                enabled = false;
            }
        }

        private void Update()
        {
            if (Keyboard.current == null || spawner == null)
            {
                return;
            }

            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                spawner.TrySpawn(
                    EnemyType.Scout,
                    out _);
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                spawner.TrySpawn(
                    EnemyType.Brute,
                    out _);
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                spawner.TrySpawn(
                    EnemyType.Drone,
                    out _);
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                EnemyType randomType =
                    (EnemyType)random.Next(0, 3);

                spawner.TrySpawn(
                    randomType,
                    out _);
            }

            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                spawner.ClearSpawned();
            }
        }
    }
}
