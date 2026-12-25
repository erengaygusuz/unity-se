using UnityEngine;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.VariablesAndAssignment
{
    public sealed class ScorePresenter : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] coins;
        [SerializeField] private Text scoreLabel;
        [SerializeField] private Button stepButton;
        [SerializeField] private Text stepLabel;
        [SerializeField] private AudioSource changeSound;

        private int initialScore;
        private int nextScore;
        private bool showingNext;

        private void Awake()
        {
            if (!scoreLabel || !stepButton || !stepLabel || !changeSound || !changeSound.clip ||
                coins == null || coins.Length == 0 || System.Array.Exists(coins, coin => !coin || !coin.sprite))
            {
                Debug.LogError("Check the score labels, step button, sound clip and coin sprites.", this);
                enabled = false;
                return;
            }

            stepButton.interactable = false;
            stepButton.onClick.AddListener(ToggleScore);
        }

        private void OnDestroy()
        {
            if (stepButton)
            {
                stepButton.onClick.RemoveListener(ToggleScore);
            }
        }

        public void ShowInitial(int score)
        {
            if (!enabled)
            {
                return;
            }

            ValidateScore(score);
            stepButton.interactable = false;
            changeSound.Stop();
            initialScore = score;
            showingNext = false;
            Display(score);
        }

        public void SetNext(int score)
        {
            if (!enabled)
            {
                return;
            }

            ValidateScore(score);
            nextScore = score;
            stepButton.interactable = true;
        }

        private void ValidateScore(int score)
        {
            if (score < 0 || score > coins.Length)
            {
                throw new System.ArgumentOutOfRangeException(nameof(score), score,
                    $"This display supports scores from 0 to {coins.Length}.");
            }
        }

        private void ToggleScore()
        {
            showingNext = !showingNext;
            Display(showingNext ? nextScore : initialScore);
            changeSound.Stop();
            if (showingNext && nextScore != initialScore)
            {
                changeSound.Play();
            }
        }

        private void Display(int score)
        {
            scoreLabel.text = $"Score: {score}";
            stepLabel.text = showingNext ? "Replay" : "Show change";

            for (int i = 0; i < coins.Length; i++)
            {
                coins[i].gameObject.SetActive(i < score);
            }
        }
    }
}
