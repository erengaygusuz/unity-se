using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.BasicDataTypes
{
    public sealed class BasicDataTypesExample : MonoBehaviour
    {
        [SerializeField] private CharacterInfoPresenter presenter;

        private void Awake()
        {
            if (!presenter)
            {
                Debug.LogError("Assign the character info presenter.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            int lives = 3;
            float speed = 2.5f;
            string characterName = "Arthur";
            bool hasKey = false;

            presenter.ShowInitial(lives, speed, characterName, hasKey);

            speed = 2.75f;
            presenter.SetNext(lives, speed, characterName, hasKey);
        }
    }
}
