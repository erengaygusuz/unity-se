using System.Linq;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.ArithmeticOperators;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class ArithmeticOperatorsSceneTests
    {
        private const string Path =
            "Assets/_Project/Demos/Scenes/CSharpFundamentals/CF-E04_ArithmeticOperators/ArithmeticOperatorsDemo.unity";

        [Test]
        public void SavedRink_UsesTwoIdenticalDynamicTargets_OnOneSurface()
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
                        Assert.That(renderer.sharedMaterial && renderer.sharedMaterial.shader, Is.True, renderer.name);
                        if (renderer.TryGetComponent<MeshFilter>(out var filter))
                        {
                            Assert.That(filter.sharedMesh, Is.Not.Null, renderer.name);
                        }
                    }
                }

                var a = Root("Target A").GetComponent<Rigidbody>();
                var b = Root("Target B").GetComponent<Rigidbody>();
                var script = new SerializedObject(Root("Launch").GetComponent<DamageExample>());
                Assert.That(script.FindProperty("targetA").objectReferenceValue, Is.EqualTo(a));
                Assert.That(script.FindProperty("targetB").objectReferenceValue, Is.EqualTo(b));
                Assert.That(a.position.x, Is.EqualTo(b.position.x));
                Assert.That(a.position.y, Is.EqualTo(b.position.y));
                Assert.That(a.position.z, Is.GreaterThan(b.position.z));
                Assert.That(a.rotation, Is.EqualTo(b.rotation));
                Assert.That(a.transform.localScale, Is.EqualTo(b.transform.localScale));
                Assert.That(a.GetComponent<BoxCollider>().size, Is.EqualTo(b.GetComponent<BoxCollider>().size));
                var ice = Root("Rink").GetComponent<BoxCollider>();
                Assert.That(ice.enabled && !ice.isTrigger && ice.sharedMaterial, Is.True);
                foreach (var body in new[] { a, b })
                {
                    Assert.That(body.mass, Is.EqualTo(2f));
                    Assert.That(body.isKinematic, Is.False);
                    Assert.That(body.useGravity, Is.True);
                    Assert.That(body.linearDamping, Is.Zero);
                    Assert.That(body.angularDamping, Is.EqualTo(a.angularDamping));
                    Assert.That(body.constraints, Is.EqualTo(RigidbodyConstraints.FreezeRotation |
                        RigidbodyConstraints.FreezePositionZ));
                    Assert.That(body.interpolation, Is.EqualTo(a.interpolation));
                    Assert.That(body.collisionDetectionMode, Is.EqualTo(a.collisionDetectionMode));
                    var shape = body.GetComponent<BoxCollider>();
                    Assert.That(shape.enabled && !shape.isTrigger, Is.True);
                    Assert.That(shape.sharedMaterial, Is.EqualTo(ice.sharedMaterial));
                    Assert.That(shape.center, Is.EqualTo(a.GetComponent<BoxCollider>().center));
                    Assert.That(body.GetComponentsInChildren<Collider>().Length, Is.EqualTo(1));
                }

                Assert.That(Root("Main Camera").GetComponent<Camera>().orthographic, Is.True);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
