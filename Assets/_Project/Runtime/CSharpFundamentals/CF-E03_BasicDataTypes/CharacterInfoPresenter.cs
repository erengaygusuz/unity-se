using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.BasicDataTypes
{
    public sealed class CharacterInfoPresenter : MonoBehaviour
    {
        [SerializeField] private Text nameLabel;
        [SerializeField] private Text livesLabel;
        [SerializeField] private Text speedLabel;
        [SerializeField] private Text keyLabel;
        [SerializeField] private Button stepButton;
        [SerializeField] private Text stepLabel;
        [SerializeField] private AudioSource changeSound;

        private (int Lives, float Speed, string Name, bool HasKey) initial;
        private (int Lives, float Speed, string Name, bool HasKey) next;
        private bool showingNext;
        private Color normalColor;

        private void Awake()
        {
            if (!nameLabel || !livesLabel || !speedLabel || !keyLabel ||
                !stepButton || !stepLabel || !changeSound || !changeSound.clip)
            {
                Debug.LogError("Check the character labels, button and sound clip.", this);
                enabled = false;
                return;
            }

            normalColor = speedLabel.color;
            stepButton.interactable = false;
        }

        private void OnEnable()
        {
            stepButton.onClick.AddListener(ToggleView);
        }

        private void OnDisable()
        {
            if (stepButton)
            {
                stepButton.onClick.RemoveListener(ToggleView);
            }
        }

        public void ShowInitial(int lives, float speed, string characterName, bool hasKey)
        {
            if (!enabled)
            {
                return;
            }

            initial = (lives, speed, characterName, hasKey);
            showingNext = false;
            stepButton.interactable = false;
            changeSound.Stop();
            Display();
        }

        public void SetNext(int lives, float speed, string characterName, bool hasKey)
        {
            if (!enabled)
            {
                return;
            }

            next = (lives, speed, characterName, hasKey);
            stepButton.interactable = true;
        }

        private void ToggleView()
        {
            showingNext = !showingNext;
            Display();
            changeSound.Stop();
            if (showingNext)
            {
                changeSound.Play();
            }
        }

        private void Display()
        {
            var current = showingNext ? next : initial;
            nameLabel.text = current.Name;
            livesLabel.text = current.Lives.ToString(CultureInfo.InvariantCulture);
            speedLabel.text = current.Speed.ToString(CultureInfo.InvariantCulture);
            keyLabel.text = current.HasKey ? "true" : "false";
            speedLabel.color = showingNext ? new Color32(255, 213, 86, 255) : normalColor;
            stepLabel.text = showingNext ? "Replay" : "Show change";
        }
    }
}
