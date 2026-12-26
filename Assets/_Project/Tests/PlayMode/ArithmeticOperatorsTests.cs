#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.ArithmeticOperators;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.Tests.PlayMode
{
    public sealed class ArithmeticOperatorsTests
    {
        private const string Path =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E04_ArithmeticOperators/ArithmeticOperatorsDemo.unity";

        private Scene demo;
        private Transform panel;
        private Button compare;
        private Button replay;
        private DamagePresenter presenter;
        private AudioSource impact;
        private readonly List<string> messages = new List<string>();

        private void Record(string message, string stack, LogType type)
        {
            messages.Add(message);
        }

        private IEnumerator LoadDemo()
        {
            messages.Clear();
            Application.logMessageReceived += Record;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                Path, new LoadSceneParameters(LoadSceneMode.Additive));
            demo = SceneManager.GetSceneByPath(Path);
            yield return null;

            var roots = demo.GetRootGameObjects();
            panel = roots.Single(root => root.name == "DamageCanvas").transform;
            compare = panel.Find("Compare").GetComponent<Button>();
            replay = panel.Find("Replay").GetComponent<Button>();
            presenter = roots.Single(root => root.name == "DamageLesson").GetComponent<DamagePresenter>();
            impact = presenter.GetComponent<AudioSource>();
            Assert.That(impact.clip, Is.Not.Null);
            Assert.That(impact.clip.name, Is.EqualTo("WoodHit"));
            var samples = new float[impact.clip.samples];
            Assert.That(impact.clip.GetData(samples, 0), Is.True);
            Assert.That(samples.Any(sample => Mathf.Abs(sample) > 0.1f), Is.True);
            CollectionAssert.AreEqual(new[] { "13", "10" }, messages);
        }

        [UnityTest]
        public IEnumerator SavedDemo_RevealsIndependentDamage_AndReplaysWithoutNewLogs()
        {
            yield return LoadDemo();
            for (int i = 0; i < 2; i++)
            {
                CheckInputs("8", "2", "3");
                CheckTarget("TargetA", "?", 20);
                CheckTarget("TargetB", "?", 20);
                CheckButtons(true, false);
                Assert.That(impact.isPlaying, Is.False);

                compare.onClick.Invoke();
                yield return null;
                CheckInputs("8", "2", "3");
                CheckTarget("TargetA", "13", 7);
                CheckTarget("TargetB", "10", 10);
                CheckButtons(false, true);

                replay.onClick.Invoke();
                yield return null;
                CheckTarget("TargetA", "?", 20);
                CheckTarget("TargetB", "?", 20);
                Assert.That(impact.isPlaying, Is.False);
            }
        }

        [UnityTest]
        public IEnumerator AlternateInputs_UseProvidedResultsForBothTargets()
        {
            yield return LoadDemo();
            presenter.Prepare(6, 3, 2, 16, 12);
            CheckInputs("6", "3", "2");
            compare.onClick.Invoke();
            yield return null;
            CheckTarget("TargetA", "16", 4);
            CheckTarget("TargetB", "12", 8);
            replay.onClick.Invoke();
            CheckInputs("6", "3", "2");
            CheckTarget("TargetA", "?", 20);
            CheckTarget("TargetB", "?", 20);
        }

        [UnityTest]
        public IEnumerator ZeroAndExcessDamage_RespectHealthLimits_RejectNegativeDamage()
        {
            yield return LoadDemo();
            presenter.Prepare(7, 4, 7, 21, 0);
            compare.onClick.Invoke();
            yield return null;
            CheckTarget("TargetA", "21", 0);
            CheckTarget("TargetB", "0", 20);
            Assert.Throws<System.ArgumentOutOfRangeException>(() => presenter.Prepare(1, 1, 2, -1, 0));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => presenter.Prepare(1, 2, 2, 0, -2));
            CheckTarget("TargetA", "21", 0);
            CheckTarget("TargetB", "0", 20);
        }

        [UnityTest]
        public IEnumerator DisabledPresenter_IgnoresBothActions_AndRestoresTheCurrentView()
        {
            yield return LoadDemo();
            presenter.enabled = false;
            CheckButtons(false, false);
            compare.onClick.Invoke();
            yield return null;
            CheckTarget("TargetA", "?", 20);
            Assert.That(impact.isPlaying, Is.False);

            presenter.enabled = true;
            CheckButtons(true, false);
            compare.onClick.Invoke();
            presenter.enabled = false;
            replay.onClick.Invoke();
            yield return null;
            CheckTarget("TargetA", "13", 7);
            CheckTarget("TargetB", "10", 10);
            Assert.That(impact.isPlaying, Is.False);
            presenter.enabled = true;
            CheckButtons(false, true);
            replay.onClick.Invoke();
            CheckTarget("TargetA", "?", 20);
            CheckButtons(true, false);
        }

        [UnityTest]
        public IEnumerator PresenterDisabledBeforeStart_RetainsBothResultsUntilEnabled()
        {
            void DisableBeforeStart(Scene scene, LoadSceneMode mode)
            {
                if (scene.path == Path)
                {
                    scene.GetRootGameObjects().Single(root => root.name == "DamageLesson")
                        .GetComponent<DamagePresenter>().enabled = false;
                }
            }

            SceneManager.sceneLoaded += DisableBeforeStart;
            try
            {
                yield return LoadDemo();
            }
            finally
            {
                SceneManager.sceneLoaded -= DisableBeforeStart;
            }

            Assert.That(presenter.enabled, Is.False);
            CheckButtons(false, false);
            presenter.enabled = true;
            CheckButtons(true, false);
            CheckInputs("8", "2", "3");
            compare.onClick.Invoke();
            yield return null;
            CheckTarget("TargetA", "13", 7);
            CheckTarget("TargetB", "10", 10);
        }

        private void CheckInputs(string attack, string multiplier, string armor)
        {
            Assert.That(panel.Find("Inputs/Attack/Value").GetComponent<Text>().text, Is.EqualTo(attack));
            Assert.That(panel.Find("Inputs/Multiplier/Value").GetComponent<Text>().text, Is.EqualTo(multiplier));
            Assert.That(panel.Find("Inputs/Armor/Value").GetComponent<Text>().text, Is.EqualTo(armor));
        }

        private void CheckTarget(string name, string damage, int health)
        {
            var card = panel.Find(name);
            Assert.That(card.Find("Damage").GetComponent<Text>().text, Is.EqualTo(damage));
            Assert.That(card.Find("Health").GetComponent<Text>().text, Is.EqualTo($"{health} / 20"));
            var track = card.Find("Bar").GetComponent<RectTransform>();
            var fill = track.Find("Fill").GetComponent<RectTransform>();
            Assert.That(fill.rect.width / track.rect.width,
                Is.EqualTo(health / 20f).Within(0.0001f));
        }

        private void CheckButtons(bool canCompare, bool canReplay)
        {
            Assert.That(compare.interactable, Is.EqualTo(canCompare));
            Assert.That(replay.interactable, Is.EqualTo(canReplay));
        }

        [UnityTearDown]
        public IEnumerator UnloadDemo()
        {
            Application.logMessageReceived -= Record;
            if (demo.isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(demo);
            }

            CollectionAssert.AreEqual(new[] { "13", "10" }, messages);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
#endif
