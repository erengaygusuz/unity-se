using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.ArithmeticOperators
{
    public sealed class DamageExample : MonoBehaviour
    {
        [SerializeField] private DamagePresenter presenter;

        private void Awake()
        {
            if (!presenter)
            {
                Debug.LogError("Assign the damage presenter.", this);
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

            presenter.Prepare(attack, multiplier, armor, damageA, damageB);
        }
    }
}
