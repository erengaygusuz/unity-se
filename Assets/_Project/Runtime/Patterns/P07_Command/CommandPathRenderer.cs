using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LineRenderer))]
    public sealed class CommandPathRenderer : MonoBehaviour
    {
        [SerializeField]
        private LineRenderer lineRenderer;

        public int PointCount =>
            lineRenderer == null
                ? 0
                : lineRenderer.positionCount;

        public void Configure(LineRenderer line)
        {
            lineRenderer = line;

            if (lineRenderer != null)
            {
                lineRenderer.positionCount = 0;
            }
        }

        private void Awake()
        {
            if (lineRenderer == null)
            {
                lineRenderer = GetComponent<LineRenderer>();
            }

            if (lineRenderer != null)
            {
                lineRenderer.positionCount = 0;
            }
        }

        public void SetPath(Vector3[] points)
        {
            if (lineRenderer == null)
            {
                return;
            }

            if (points == null || points.Length == 0)
            {
                lineRenderer.positionCount = 0;
                return;
            }

            lineRenderer.positionCount = points.Length;
            lineRenderer.SetPositions(points);
        }

        public void Clear()
        {
            if (lineRenderer != null)
            {
                lineRenderer.positionCount = 0;
            }
        }

        public void Append(Vector3 point)
        {
            if (lineRenderer == null)
            {
                return;
            }

            int count = lineRenderer.positionCount;
            lineRenderer.positionCount = count + 1;
            lineRenderer.SetPosition(count, point);
        }
    }
}
