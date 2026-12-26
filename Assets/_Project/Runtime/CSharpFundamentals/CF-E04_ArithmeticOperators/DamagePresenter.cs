using System;
using UnityEngine;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.ArithmeticOperators
{
    public sealed class DamagePresenter : MonoBehaviour
    {
        private const int StartingHealth = 20;

        [Serializable]
        private sealed class TargetView
        {
            [SerializeField] private Text damageLabel;
            [SerializeField] private Text healthLabel;
            [SerializeField] private Image healthBar;

            public bool IsBound => damageLabel && healthLabel && healthBar;

            public void Display(int? damage)
            {
                int health = Mathf.Max(0, StartingHealth - damage.GetValueOrDefault());
                damageLabel.text = damage?.ToString() ?? "?";
                healthLabel.text = $"{health} / {StartingHealth}";
                healthBar.rectTransform.anchorMax = new Vector2((float)health / StartingHealth, 1f);
            }
        }

        [SerializeField] private Text attackLabel;
        [SerializeField] private Text multiplierLabel;
        [SerializeField] private Text armorLabel;
        [SerializeField] private TargetView targetA;
        [SerializeField] private TargetView targetB;
        [SerializeField] private Button compareButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private AudioSource impact;

        private AudioClip hit;
        private int damageA;
        private int damageB;
        private bool configured;
        private bool prepared;
        private bool revealed;

        private void Awake()
        {
            if (!attackLabel || !multiplierLabel || !armorLabel ||
                targetA == null || !targetA.IsBound || targetB == null || !targetB.IsBound ||
                !compareButton || !replayButton || !impact)
            {
                Debug.LogError("Check damage inputs, target displays, buttons and impact audio.", this);
                enabled = false;
                return;
            }

            hit = WoodImpact.Create();
            impact.clip = hit;
            configured = true;
        }

        private void OnEnable()
        {
            if (!configured)
            {
                return;
            }

            compareButton.onClick.AddListener(Compare);
            replayButton.onClick.AddListener(Replay);
            UpdateButtons();
        }

        private void OnDisable()
        {
            if (compareButton)
            {
                compareButton.onClick.RemoveListener(Compare);
                compareButton.interactable = false;
            }

            if (replayButton)
            {
                replayButton.onClick.RemoveListener(Replay);
                replayButton.interactable = false;
            }

            if (impact)
            {
                impact.Stop();
            }
        }

        private void OnDestroy()
        {
            if (hit)
            {
                Destroy(hit);
            }
        }

        public void Prepare(int attack, int multiplier, int armor, int resultA, int resultB)
        {
            if (!configured)
            {
                return;
            }

            if (resultA < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(resultA));
            }

            if (resultB < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(resultB));
            }

            attackLabel.text = attack.ToString();
            multiplierLabel.text = multiplier.ToString();
            armorLabel.text = armor.ToString();
            damageA = resultA;
            damageB = resultB;
            prepared = true;
            Replay();
        }

        private void Compare()
        {
            if (!prepared || revealed)
            {
                return;
            }

            revealed = true;
            targetA.Display(damageA);
            targetB.Display(damageB);
            UpdateButtons();
            impact.Play();
        }

        private void Replay()
        {
            impact.Stop();
            revealed = false;
            targetA.Display(null);
            targetB.Display(null);
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            compareButton.interactable = isActiveAndEnabled && prepared && !revealed;
            replayButton.interactable = isActiveAndEnabled && prepared && revealed;
        }
    }
}
