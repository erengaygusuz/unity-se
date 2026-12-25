using System.Linq;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.BasicDataTypes;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class BasicDataTypesSceneTests
    {
        private const string ScenePath =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E03_BasicDataTypes/BasicDataTypesDemo.unity";

        [Test]
        public void SavedProfile_HasValidModelLabelsControlsAndSound()
        {
            var scene = EditorSceneManager.OpenPreviewScene(ScenePath);
            try
            {
                var roots = scene.GetRootGameObjects();
                foreach (var root in roots)
                {
                    foreach (var item in root.GetComponentsInChildren<Transform>(true))
                    {
                        Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject),
                            Is.Zero, item.name);
                    }

                    foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        Assert.That(renderer.GetComponent<MeshFilter>().sharedMesh, Is.Not.Null, renderer.name);
                        Assert.That(renderer.sharedMaterial && renderer.sharedMaterial.shader, Is.True, renderer.name);
                    }
                }

                var knight = roots.Single(root => root.name == "Knight");
                Assert.That(AssetDatabase.GetAssetPath(knight.GetComponent<MeshFilter>().sharedMesh),
                    Is.EqualTo("Assets/ThirdParty/KayKit/Adventurers/KnightIdle.fbx"));
                Assert.That(AssetDatabase.GetAssetPath(knight.GetComponent<MeshRenderer>().sharedMaterial.mainTexture),
                    Is.EqualTo("Assets/ThirdParty/KayKit/Adventurers/knight_texture.png"));

                var lesson = roots.Single(root => root.name == "CharacterLesson");
                var presenter = lesson.GetComponent<CharacterInfoPresenter>();
                var example = new SerializedObject(lesson.GetComponent<BasicDataTypesExample>());
                Assert.That(example.FindProperty("presenter").objectReferenceValue, Is.EqualTo(presenter));
                var hud = roots.Single(root => root.name == "CharacterCanvas");
                var profile = hud.transform.Find("Profile");
                var properties = new SerializedObject(presenter);
                CheckBinding(properties, "nameLabel", profile.Find("Name").GetComponent<Text>());
                CheckBinding(properties, "livesLabel", profile.Find("Lives/Value").GetComponent<Text>());
                CheckBinding(properties, "speedLabel", profile.Find("Speed/Value").GetComponent<Text>());
                CheckBinding(properties, "keyLabel", profile.Find("HasKey/Value").GetComponent<Text>());
                var step = profile.Find("StepButton").GetComponent<Button>();
                CheckBinding(properties, "stepButton", step);
                CheckBinding(properties, "stepLabel", step.GetComponentInChildren<Text>());
                Assert.That(step.image.sprite, Is.Not.Null);
                Assert.That(hud.GetComponentsInChildren<Text>(true).All(text => text.font), Is.True);
                var source = lesson.GetComponent<AudioSource>();
                CheckBinding(properties, "changeSound", source);
                Assert.That(AssetDatabase.GetAssetPath(source.clip),
                    Is.EqualTo("Assets/ThirdParty/Kenney/InterfaceSounds/Audio/confirmation_001.ogg"));
                Assert.That(source.loop || source.playOnAwake, Is.False);
                var camera = roots.Single(root => root.name == "Main Camera");
                Assert.That(camera.GetComponent<Camera>().enabled && camera.GetComponent<AudioListener>().enabled,
                    Is.True);
                var input = roots.Single(root => root.name == "EventSystem").GetComponent<InputSystemUIInputModule>();
                Assert.That(AssetDatabase.GetAssetPath(input.actionsAsset), Is.EqualTo("Assets/InputSystem_Actions.inputactions"));
                Assert.That(input.leftClick.action.name, Is.EqualTo("Click"));
                Assert.That(input.point.action.name, Is.EqualTo("Point"));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static void CheckBinding(SerializedObject presenter, string field, Component expected)
        {
            Assert.That(expected, Is.Not.Null, field);
            Assert.That(presenter.FindProperty(field).objectReferenceValue, Is.EqualTo(expected), field);
        }
    }
}
