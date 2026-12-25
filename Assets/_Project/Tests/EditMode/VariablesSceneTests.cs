using System.Linq;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.VariablesAndAssignment;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class VariablesSceneTests
    {
        private const string ScenePath =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E02_VariablesAndAssignment/VariablesAndAssignmentDemo.unity";
        private const string Art = "Assets/ThirdParty/Kenney/";

        [Test]
        public void SavedScene_HasIntactSpritesAndPresentationReferences()
        {
            var scene = EditorSceneManager.OpenPreviewScene(ScenePath);
            try
            {
                var roots = scene.GetRootGameObjects();
                var objects = roots.SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
                foreach (var item in objects)
                {
                    Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject),
                        Is.Zero, item.name);
                    foreach (var sprite in item.GetComponents<SpriteRenderer>())
                    {
                        Assert.That(sprite.sprite, Is.Not.Null, item.name);
                    }
                }

                var lesson = roots.Single(root => root.name == "ScoreLesson");
                var presenter = lesson.GetComponent<ScorePresenter>();
                Assert.That(presenter, Is.Not.Null);
                var example = new SerializedObject(lesson.GetComponent<ScoreExample>());
                Assert.That(example.FindProperty("presenter").objectReferenceValue, Is.EqualTo(presenter));

                var view = new SerializedObject(presenter);
                var slots = view.FindProperty("coins");
                var coins = roots.Single(root => root.name == "Coins").transform;
                Assert.That(slots.arraySize, Is.EqualTo(8));
                Assert.That(coins.childCount, Is.EqualTo(slots.arraySize));
                for (int i = 0; i < slots.arraySize; i++)
                {
                    var coin = coins.GetChild(i).GetComponent<SpriteRenderer>();
                    Assert.That(slots.GetArrayElementAtIndex(i).objectReferenceValue, Is.EqualTo(coin));
                    Assert.That(AssetDatabase.GetAssetPath(coin.sprite),
                        Is.EqualTo(Art + "PixelPlatformer/Tiles/tile_0151.png"));
                }

                var hud = roots.Single(root => root.name == "ScoreCanvas");
                var button = hud.GetComponentInChildren<Button>();
                Assert.That(view.FindProperty("stepButton").objectReferenceValue, Is.EqualTo(button));
                Assert.That(view.FindProperty("stepLabel").objectReferenceValue,
                    Is.EqualTo(button.GetComponentInChildren<Text>()));
                Assert.That(view.FindProperty("scoreLabel").objectReferenceValue,
                    Is.EqualTo(hud.transform.Find("ScoreBoard/ScoreLabel").GetComponent<Text>()));
                Assert.That(hud.GetComponentsInChildren<Text>().Length, Is.EqualTo(2));
                Assert.That(hud.GetComponentsInChildren<Text>().All(label => label.font), Is.True);
                Assert.That(hud.GetComponentsInChildren<Image>().All(image => image.sprite), Is.True);

                var audio = lesson.GetComponent<AudioSource>();
                Assert.That(view.FindProperty("changeSound").objectReferenceValue, Is.EqualTo(audio));
                Assert.That(AssetDatabase.GetAssetPath(audio.clip),
                    Is.EqualTo(Art + "InterfaceSounds/Audio/confirmation_001.ogg"));
                Assert.That(audio.loop || audio.playOnAwake, Is.False);
                var camera = roots.Single(root => root.name == "Main Camera").GetComponent<Camera>();
                Assert.That(camera.orthographic && camera.GetComponent<AudioListener>().enabled, Is.True);
                var input = roots.Single(root => root.name == "EventSystem").GetComponent<InputSystemUIInputModule>();
                Assert.That(AssetDatabase.GetAssetPath(input.actionsAsset), Is.EqualTo("Assets/InputSystem_Actions.inputactions"));
                Assert.That(input.point.action.name, Is.EqualTo("Point"));
                Assert.That(input.leftClick.action.name, Is.EqualTo("Click"));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
