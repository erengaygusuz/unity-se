using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    public sealed class CommandRobotPresenter : MonoBehaviour
    {
        [SerializeField]
        private Transform robotRoot;

        [SerializeField]
        private Vector3 gridOrigin = new Vector3(-3f, 0.5f, -3f);

        [SerializeField, Min(0.01f)]
        private float cellSize = 1f;

        public void Configure(
            Transform root,
            Vector3 origin,
            float size)
        {
            robotRoot = root;
            gridOrigin = origin;
            cellSize = size;
        }

        public Vector3 GetWorldPosition(RobotPose pose)
        {
            return gridOrigin +
                   new Vector3(
                       pose.X * cellSize,
                       0f,
                       pose.Y * cellSize);
        }

        public void ApplyPose(RobotPose pose)
        {
            if (robotRoot == null)
            {
                return;
            }

            robotRoot.position = GetWorldPosition(pose);
            robotRoot.rotation = GetRotation(pose.Facing);
        }

        public async UniTask AnimateToPoseAsync(
            RobotPose pose,
            float duration,
            CancellationToken cancellationToken)
        {
            if (robotRoot == null)
            {
                return;
            }

            if (duration < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(duration),
                    duration,
                    "Animation duration cannot be negative.");
            }

            Vector3 startPosition = robotRoot.position;
            Quaternion startRotation = robotRoot.rotation;

            Vector3 targetPosition = GetWorldPosition(pose);
            Quaternion targetRotation = GetRotation(pose.Facing);

            if (duration <= 0f)
            {
                robotRoot.position = targetPosition;
                robotRoot.rotation = targetRotation;
                return;
            }

            float elapsed = 0f;

            while (elapsed < duration)
            {
                cancellationToken.ThrowIfCancellationRequested();

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float smooth = t * t * (3f - 2f * t);

                robotRoot.position =
                    Vector3.Lerp(
                        startPosition,
                        targetPosition,
                        smooth);

                robotRoot.rotation =
                    Quaternion.Slerp(
                        startRotation,
                        targetRotation,
                        smooth);

                await UniTask.Yield(
                    PlayerLoopTiming.Update,
                    cancellationToken);
            }

            robotRoot.position = targetPosition;
            robotRoot.rotation = targetRotation;
        }

        private static Quaternion GetRotation(
            GridDirection direction)
        {
            float angle;

            switch (direction)
            {
                case GridDirection.North:
                    angle = 0f;
                    break;

                case GridDirection.East:
                    angle = 90f;
                    break;

                case GridDirection.South:
                    angle = 180f;
                    break;

                case GridDirection.West:
                    angle = 270f;
                    break;

                default:
                    angle = 0f;
                    break;
            }

            return Quaternion.Euler(0f, angle, 0f);
        }
    }
}
