using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.StrategyPattern
{
    [DisallowMultipleComponent]
    public sealed class StrategyTargetResetter : MonoBehaviour
    {
        [SerializeField]
        private Rigidbody[] targets;

        private Vector3[] initialPositions;
        private Quaternion[] initialRotations;

        public void Configure(Rigidbody[] resetTargets)
        {
            targets = resetTargets;
        }

        private void Start()
        {
            if (targets == null || targets.Length == 0)
            {
                Debug.LogError(
                    $"[{nameof(StrategyTargetResetter)}] At least one target Rigidbody is required.",
                    this);

                enabled = false;
                return;
            }

            initialPositions = new Vector3[targets.Length];
            initialRotations = new Quaternion[targets.Length];

            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] == null)
                {
                    Debug.LogError(
                        $"[{nameof(StrategyTargetResetter)}] Target at index {i} is missing.",
                        this);

                    enabled = false;
                    return;
                }

                initialPositions[i] = targets[i].position;
                initialRotations[i] = targets[i].rotation;
            }
        }

        public void ResetTargets()
        {
            if (initialPositions == null ||
                initialRotations == null ||
                targets == null)
            {
                return;
            }

            for (int i = 0; i < targets.Length; i++)
            {
                Rigidbody target = targets[i];

                if (target == null)
                {
                    continue;
                }

                target.linearVelocity = Vector3.zero;
                target.angularVelocity = Vector3.zero;
                target.position = initialPositions[i];
                target.rotation = initialRotations[i];
            }
        }
    }
}
