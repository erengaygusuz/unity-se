using System.Linq;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.ArithmeticOperators;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class ArithmeticOperatorsSceneTests
    {
        private const string Path =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E04_ArithmeticOperators/ArithmeticOperatorsDemo.unity";

        [Test]
        public void SavedArena_HasTwoEquivalentTargetsAndCompleteBindings()
        {
            var scene = EditorSceneManager.OpenPreviewScene(Path);
            try
            {
                var roots = scene.GetRootGameObjects();
                GameObject Root(string name) => roots.Single(root => root.name == name);
                foreach (var root in roots)
                {
                    foreach (var node in root.GetComponentsInChildren<Transform>(true))
                    {
                        Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject),
                            Is.Zero, node.name);
                    }

                    foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        Assert.That(renderer.GetComponent<MeshFilter>().sharedMesh, Is.Not.Null, renderer.name);
                        Assert.That(renderer.sharedMaterial && renderer.sharedMaterial.shader, Is.True, renderer.name);
                    }
                }

                var hero = Root("Knight");
                Assert.That(AssetDatabase.GetAssetPath(hero.GetComponent<MeshFilter>().sharedMesh),
                    Is.EqualTo("Assets/ThirdParty/KayKit/Adventurers/KnightIdle.fbx"));
                Assert.That(hero.GetComponent<MeshRenderer>().sharedMaterial.mainTexture, Is.Not.Null);
                var a = Root("DummyA").GetComponentsInChildren<MeshFilter>();
                var b = Root("DummyB").GetComponentsInChildren<MeshFilter>();
                Assert.That(a.Length, Is.GreaterThan(0));
                Assert.That(b.Length, Is.EqualTo(a.Length));
                for (int i = 0; i < a.Length; i++)
                {
                    Assert.That(b[i].sharedMesh, Is.EqualTo(a[i].sharedMesh));
                    Assert.That(b[i].transform.localScale, Is.EqualTo(a[i].transform.localScale));
                    Assert.That(b[i].transform.localPosition, Is.EqualTo(a[i].transform.localPosition));
                }

                var canvas = Root("DamageCanvas").transform;
                var lesson = Root("DamageLesson");
                var presenter = lesson.GetComponent<DamagePresenter>();
                var props = new SerializedObject(presenter);
                Bound(new SerializedObject(lesson.GetComponent<DamageExample>()), "presenter", presenter);
                Bound(props, "attackLabel", canvas.Find("Inputs/Attack/Value").GetComponent<Text>());
                Bound(props, "multiplierLabel", canvas.Find("Inputs/Multiplier/Value").GetComponent<Text>());
                Bound(props, "armorLabel", canvas.Find("Inputs/Armor/Value").GetComponent<Text>());
                foreach (string id in new[] { "A", "B" })
                {
                    var card = canvas.Find("Target" + id);
                    var bar = card.Find("Bar/Fill").GetComponent<Image>();
                    Bound(props, $"target{id}.damageLabel", card.Find("Damage").GetComponent<Text>());
                    Bound(props, $"target{id}.healthLabel", card.Find("Health").GetComponent<Text>());
                    Bound(props, $"target{id}.healthBar", bar);
                    Assert.That(bar.rectTransform.anchorMin, Is.EqualTo(Vector2.zero));
                    Assert.That(bar.rectTransform.anchorMax, Is.EqualTo(Vector2.one));
                    Assert.That(bar.rectTransform.sizeDelta, Is.EqualTo(Vector2.zero));
                }

                foreach (string action in new[] { "Compare", "Replay" })
                {
                    var button = canvas.Find(action).GetComponent<Button>();
                    Bound(props, action.ToLowerInvariant() + "Button", button);
                    Assert.That(button.image.sprite && button.image.raycastTarget, Is.True);
                }

                Assert.That(canvas.GetComponentsInChildren<Text>().All(label => label.font), Is.True);
                var source = lesson.GetComponent<AudioSource>();
                Bound(props, "impact", source);
                Assert.That(source.clip, Is.Null, "The impact clip is created at runtime.");
                Assert.That(source.playOnAwake || source.loop, Is.False);
                var input = Root("EventSystem").GetComponent<InputSystemUIInputModule>();
                Assert.That(AssetDatabase.GetAssetPath(input.actionsAsset), Is.EqualTo("Assets/InputSystem_Actions.inputactions"));
                Assert.That(input.leftClick.action.name, Is.EqualTo("Click"));
                Assert.That(input.point.action.name, Is.EqualTo("Point"));
                var camera = Root("Main Camera");
                Assert.That(camera.GetComponent<Camera>().enabled && camera.GetComponent<AudioListener>().enabled, Is.True);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static void Bound(SerializedObject owner, string field, Component expected)
        {
            Assert.That(expected, Is.Not.Null, field);
            Assert.That(owner.FindProperty(field).objectReferenceValue, Is.EqualTo(expected), field);
        }
    }
}
