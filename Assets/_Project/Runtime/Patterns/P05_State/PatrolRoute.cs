using System;
using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StatePattern
{
    [DisallowMultipleComponent]
    public sealed class PatrolRoute : MonoBehaviour
    {
        [SerializeField]
        private Transform[] waypoints;

        [SerializeField]
        private LineRenderer lineRenderer;

        public int Count => waypoints == null ? 0 : waypoints.Length;

        public void Configure(
            Transform[] routeWaypoints,
            LineRenderer routeLine)
        {
            waypoints = routeWaypoints;
            lineRenderer = routeLine;
            RefreshLine();
        }

        public bool TryGetWaypoint(int index, out Vector3 position)
        {
            position = default;

            if (waypoints == null ||
                index < 0 ||
                index >= waypoints.Length ||
                waypoints[index] == null)
            {
                return false;
            }

            position = waypoints[index].position;
            return true;
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            RefreshLine();
        }

        private bool ValidateConfiguration()
        {
            if (waypoints == null || waypoints.Length < 2)
            {
                Debug.LogError(
                    $"[{nameof(PatrolRoute)}] At least two waypoints are required.",
                    this);
                return false;
            }

            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] != null)
                {
                    continue;
                }

                Debug.LogError(
                    $"[{nameof(PatrolRoute)}] Waypoint at index {i} is missing.",
                    this);
                return false;
            }

            if (lineRenderer == null)
            {
                Debug.LogError(
                    $"[{nameof(PatrolRoute)}] A LineRenderer is required.",
                    this);
                return false;
            }

            return true;
        }

        private void RefreshLine()
        {
            if (lineRenderer == null ||
                waypoints == null ||
                waypoints.Length == 0)
            {
                return;
            }

            lineRenderer.loop = true;
            lineRenderer.positionCount = waypoints.Length;

            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] != null)
                {
                    lineRenderer.SetPosition(i, waypoints[i].position);
                }
            }
        }

        private void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Length < 2)
            {
                return;
            }

            Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.8f);

            for (int i = 0; i < waypoints.Length; i++)
            {
                Transform current = waypoints[i];
                Transform next = waypoints[(i + 1) % waypoints.Length];

                if (current == null || next == null)
                {
                    continue;
                }

                Gizmos.DrawSphere(current.position, 0.12f);
                Gizmos.DrawLine(current.position, next.position);
            }
        }
    }
}
