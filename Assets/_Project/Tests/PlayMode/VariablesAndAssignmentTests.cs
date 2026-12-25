#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.VariablesAndAssignment;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.Tests.PlayMode
{
    public sealed class VariablesAndAssignmentTests
    {
        private const string ScenePath =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E02_VariablesAndAssignment/VariablesAndAssignmentDemo.unity";

        private Scene demo;
        private Transform coins;
        private Text scoreLabel;
        private Button step;
        private AudioSource sound;
        private ScorePresenter presenter;

        [UnityTest]
        public IEnumerator SavedDemo_LogsFiveThenEightOnce_AndReplaysOnlyTheDisplay()
        {
            var messages = new List<string>();
            void Record(string message, string stack, LogType type)
            {
                if (type == LogType.Log && (message == "5" || message == "8"))
                {
                    messages.Add(message);
                }
            }

            Application.logMessageReceived += Record;
            try
            {
                yield return LoadDemo();
                CollectionAssert.AreEqual(new[] { "5", "8" }, messages);
                AssertDisplay(5, "Show change");

                for (int i = 0; i < 2; i++)
                {
                    step.onClick.Invoke();
                    AssertDisplay(8, "Replay");
                    yield return null;
                    step.onClick.Invoke();
                    AssertDisplay(5, "Show change");
                    Assert.That(sound.isPlaying, Is.False);
                }

                yield return null;
                CollectionAssert.AreEqual(new[] { "5", "8" }, messages);
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Application.logMessageReceived -= Record;
            }
        }

        [UnityTest]
        public IEnumerator Presenter_UsesProvidedScores_AndRejectsOutOfRangeValues()
        {
            yield return LoadDemo();
            presenter.ShowInitial(0);
            presenter.SetNext(7);
            AssertDisplay(0, "Show change");
            step.onClick.Invoke();
            AssertDisplay(7, "Replay");

            Assert.Throws<System.ArgumentOutOfRangeException>(() => presenter.SetNext(9));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => presenter.ShowInitial(-1));
            AssertDisplay(7, "Replay");
            step.onClick.Invoke();
            AssertDisplay(0, "Show change");
            LogAssert.NoUnexpectedReceived();
        }

        private IEnumerator LoadDemo()
        {
            LogAssert.Expect(LogType.Log, "5");
            LogAssert.Expect(LogType.Log, "8");
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Additive));
            demo = SceneManager.GetSceneByPath(ScenePath);
            yield return null;

            var roots = demo.GetRootGameObjects();
            coins = roots.Single(root => root.name == "Coins").transform;
            var hud = roots.Single(root => root.name == "ScoreCanvas");
            scoreLabel = hud.transform.Find("ScoreBoard/ScoreLabel").GetComponent<Text>();
            step = hud.GetComponentInChildren<Button>();
            presenter = roots.Single(root => root.name == "ScoreLesson").GetComponent<ScorePresenter>();
            sound = presenter.GetComponent<AudioSource>();
            Assert.That(step.interactable, Is.True);
        }

        private void AssertDisplay(int expected, string action)
        {
            Assert.That(scoreLabel.text, Is.EqualTo($"Score: {expected}"));
            Assert.That(step.GetComponentInChildren<Text>().text, Is.EqualTo(action));
            for (int i = 0; i < coins.childCount; i++)
            {
                var sprite = coins.GetChild(i).GetComponent<SpriteRenderer>();
                Assert.That(sprite.gameObject.activeInHierarchy && sprite.enabled && sprite.sprite,
                    Is.EqualTo(i < expected), sprite.name);
            }
        }

        [UnityTearDown]
        public IEnumerator UnloadDemo()
        {
            if (demo.isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(demo);
            }
        }
    }
}
#endif
