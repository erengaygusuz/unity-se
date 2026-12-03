using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnitySoftwareEngineering.Tests.PlayMode
{
    public sealed class FoundationPlayModeSmokeTests
    {
        [UnityTest]
        public IEnumerator TestInfrastructure_CanRunPlayModeTest()
        {
            var gameObject = new GameObject("FoundationSmokeTest");

            try
            {
                yield return null;

                Assert.That(gameObject, Is.Not.Null);
                Assert.That(gameObject.activeSelf, Is.True);
            }
            finally
            {
                Object.Destroy(gameObject);
            }
        }
    }
}
