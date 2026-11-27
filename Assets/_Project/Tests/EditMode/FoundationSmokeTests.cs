using NUnit.Framework;
using UnityEditor;

namespace Fotbiler.UnitySoftwareEngineering.Tests.EditMode
{
    public sealed class FoundationSmokeTests
    {
        [Test]
        public void StarterScene_IsAvailableInTheAssetDatabase()
        {
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/SampleScene.unity");

            Assert.That(scene, Is.Not.Null);
        }
    }
}
