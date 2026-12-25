#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.BasicDataTypes;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.Tests.PlayMode
{
    public sealed class BasicDataTypesTests
    {
        private const string ScenePath =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E03_BasicDataTypes/BasicDataTypesDemo.unity";

        private Scene demo;
        private Transform profile;
        private Button step;
        private CharacterInfoPresenter presenter;

        [UnitySetUp]
        public IEnumerator LoadDemo()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Additive));
            demo = SceneManager.GetSceneByPath(ScenePath);
            yield return null;

            var roots = demo.GetRootGameObjects();
            profile = roots.Single(root => root.name == "CharacterCanvas").transform.Find("Profile");
            step = profile.GetComponentInChildren<Button>();
            presenter = roots.Single(root => root.name == "CharacterLesson").GetComponent<CharacterInfoPresenter>();
            Assert.That(step.interactable, Is.True);
        }

        [UnityTest]
        public IEnumerator SavedDemo_ChangesOnlySpeed_AndReplaysTheInitialValues()
        {
            var sound = presenter.GetComponent<AudioSource>();
            Assert.That(sound.isPlaying, Is.False);
            CheckProfile("Arthur", "3", "2.5", "false", "Show change");

            for (int i = 0; i < 2; i++)
            {
                step.onClick.Invoke();
                yield return null;
                CheckProfile("Arthur", "3", "2.75", "false", "Replay");
                step.onClick.Invoke();
                yield return null;
                Assert.That(sound.isPlaying, Is.False);
                CheckProfile("Arthur", "3", "2.5", "false", "Show change");
            }

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Presenter_RendersAllSuppliedValues_IncludingZeroLivesAndTrue()
        {
            presenter.ShowInitial(0, 1.5f, "Ada", true);
            Assert.That(step.interactable, Is.False);
            presenter.SetNext(4, 3.25f, "Lin", false);
            CheckProfile("Ada", "0", "1.5", "true", "Show change");

            step.onClick.Invoke();
            yield return null;
            CheckProfile("Lin", "4", "3.25", "false", "Replay");
            step.onClick.Invoke();
            CheckProfile("Ada", "0", "1.5", "true", "Show change");
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator DisabledPresenter_IgnoresClicks_AndResumesOnce()
        {
            presenter.enabled = false;
            step.onClick.Invoke();
            yield return null;
            CheckProfile("Arthur", "3", "2.5", "false", "Show change");

            presenter.enabled = true;
            step.onClick.Invoke();
            yield return null;
            CheckProfile("Arthur", "3", "2.75", "false", "Replay");
            LogAssert.NoUnexpectedReceived();
        }

        private void CheckProfile(string name, string lives, string speed, string key, string action)
        {
            Assert.That(profile.Find("Name").GetComponent<Text>().text, Is.EqualTo(name));
            Assert.That(profile.Find("Lives/Value").GetComponent<Text>().text, Is.EqualTo(lives));
            Assert.That(profile.Find("Speed/Value").GetComponent<Text>().text, Is.EqualTo(speed));
            Assert.That(profile.Find("HasKey/Value").GetComponent<Text>().text, Is.EqualTo(key));
            Assert.That(step.GetComponentInChildren<Text>().text, Is.EqualTo(action));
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
