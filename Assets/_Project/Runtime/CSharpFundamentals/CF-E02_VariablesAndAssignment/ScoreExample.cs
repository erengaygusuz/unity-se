using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.VariablesAndAssignment
{
    public sealed class ScoreExample : MonoBehaviour
    {
        [SerializeField] private ScorePresenter presenter;

        private void Awake()
        {
            if (presenter == null)
            {
                Debug.LogError("Assign the Score Presenter to Score Example.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            int score = 5;
            Debug.Log(score);
            presenter.ShowInitial(score);

            score = 8;
            Debug.Log(score);
            presenter.SetNext(score);
        }
    }
}
