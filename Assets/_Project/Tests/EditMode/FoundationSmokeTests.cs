using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class FoundationSmokeTests
    {
        [Test]
        public void StarterScene_IsAvailableInTheAssetDatabase()
        {
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/SampleScene.unity");

            Assert.That(scene, Is.Not.Null);

            Debug.Log($"Scene '{scene.name}' is available in the AssetDatabase.");
        }
    }
}
