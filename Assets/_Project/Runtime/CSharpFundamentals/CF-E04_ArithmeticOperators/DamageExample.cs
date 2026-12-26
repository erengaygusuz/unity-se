using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.ArithmeticOperators
{
    public sealed class DamageExample : MonoBehaviour
    {
        [SerializeField] private Rigidbody targetA;
        [SerializeField] private Rigidbody targetB;

        private void Awake()
        {
            if (!targetA || !targetB || targetA == targetB)
            {
                Debug.LogError("Assign two different target Rigidbodies.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            int attack = 8;
            int multiplier = 2;
            int armor = 3;

            int damageA = attack * multiplier - armor;
            int damageB = (attack - armor) * multiplier;

            Debug.Log(damageA);
            Debug.Log(damageB);

            targetA.AddForce(Vector3.right * damageA, ForceMode.Impulse);
            targetB.AddForce(Vector3.right * damageB, ForceMode.Impulse);
        }
    }
}
