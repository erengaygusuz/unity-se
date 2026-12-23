using System.Collections;
using Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.FirstExample;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fotbiler.UnitySoftwareEngineering.Tests.PlayMode
{
    public sealed class HelloUnityTests
    {
        [UnityTest]
        public IEnumerator ActiveHelloUnity_LogsOneGreetingAcrossFrames()
        {
            var greeting = new GameObject("Greeting");

            try
            {
                LogAssert.Expect(LogType.Log, "Hello, Unity!");
                greeting.AddComponent<HelloUnity>();

                yield return null;
                yield return null;

                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Object.Destroy(greeting);
            }
        }
    }
}
