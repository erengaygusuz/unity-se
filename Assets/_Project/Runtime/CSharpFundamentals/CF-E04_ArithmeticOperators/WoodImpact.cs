using UnityEngine;

namespace Fotbiler.UnitySoftwareEngineering.CSharpFundamentals.ArithmeticOperators
{
    internal static class WoodImpact
    {
        public static AudioClip Create()
        {
            const int sampleRate = 48000;
            var samples = new float[sampleRate / 3];
            var random = new System.Random(409);

            // A short, noisy contact followed by the decaying resonances of wood.
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / sampleRate;
                float phase = 2f * Mathf.PI * t;
                float contact = (float)(random.NextDouble() * 2 - 1);
                samples[i] = 0.28f * contact * Mathf.Exp(-155f * t)
                    + 0.33f * Mathf.Sin(162f * phase) * Mathf.Exp(-29f * t)
                    + 0.16f * Mathf.Sin(367f * phase) * Mathf.Exp(-39f * t)
                    + 0.14f * Mathf.Sin(584f * phase) * Mathf.Exp(-30f * t)
                    + 0.08f * Mathf.Sin(1742f * phase) * Mathf.Exp(-57f * t);
            }

            var clip = AudioClip.Create("WoodHit", samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
