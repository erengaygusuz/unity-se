using UnityEngine;

namespace Fotbiler.UnityDesignPatterns.CommandPattern
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class CommandAudioFeedback : MonoBehaviour
    {
        [SerializeField]
        private AudioSource source;

        private AudioClip executeClip;
        private AudioClip undoClip;
        private AudioClip toolClip;

        public void Configure(AudioSource audioSource)
        {
            source = audioSource;
        }

        private void Awake()
        {
            if (source == null)
            {
                source = GetComponent<AudioSource>();
            }

            executeClip = CreateTone("Command Execute", 520f, 0.045f);
            undoClip = CreateTone("Command Undo", 330f, 0.055f);
            toolClip = CreateTone("Command Tool", 760f, 0.09f);
        }

        public void PlayExecute()
        {
            Play(executeClip, 0.16f);
        }

        public void PlayUndo()
        {
            Play(undoClip, 0.16f);
        }

        public void PlayTool()
        {
            Play(toolClip, 0.22f);
        }

        private void Play(AudioClip clip, float volume)
        {
            if (source != null && clip != null)
            {
                source.PlayOneShot(clip, volume);
            }
        }

        private static AudioClip CreateTone(
            string name,
            float frequency,
            float duration)
        {
            const int SampleRate = 22050;

            int sampleCount =
                Mathf.Max(
                    1,
                    Mathf.CeilToInt(SampleRate * duration));

            var samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)SampleRate;
                float fade = 1f - i / (float)sampleCount;

                samples[i] =
                    Mathf.Sin(
                        2f * Mathf.PI * frequency * t) *
                    fade *
                    0.25f;
            }

            AudioClip clip =
                AudioClip.Create(
                    name,
                    sampleCount,
                    1,
                    SampleRate,
                    false);

            clip.SetData(samples, 0);
            return clip;
        }
    }
}
