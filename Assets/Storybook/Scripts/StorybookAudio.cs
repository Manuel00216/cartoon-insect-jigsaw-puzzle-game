using System.Collections.Generic;
using UnityEngine;

namespace CartoonInsectJigsaw
{
    internal sealed class StorybookAudio
    {
        private const int Rate = 22050;
        private readonly AudioSource music;
        private readonly AudioSource effects;
        private readonly AudioClip click;
        private readonly AudioClip snap;
        private readonly AudioClip solved;
        private readonly Dictionary<int, AudioClip> themes = new();
        private bool vibration = true;

        internal StorybookAudio(GameObject host)
        {
            music = host.AddComponent<AudioSource>();
            effects = host.AddComponent<AudioSource>();
            music.playOnAwake = effects.playOnAwake = false;
            music.loop = true;
            music.volume = .22f;
            effects.volume = .38f;
            click = Phrase("Page tap", new[] { 64 }, .075f, .12f, 0);
            snap = Phrase("Wooden snap", new[] { 72, 79 }, .047f, .12f, .18f);
            solved = Phrase("Page complete", new[] { 72, 76, 79, 84 }, .13f, .27f, .22f);
        }

        internal void Apply(ProgressStore settings)
        {
            music.mute = !settings.Music;
            effects.mute = !settings.Effects;
        }

        internal void SetVibration(bool enabled) => vibration = enabled;

        internal void PlayTheme(int key)
        {
            if (!themes.TryGetValue(key, out AudioClip clip))
            {
                int[] notes = { 60, 67, 64, -1, 62, 69, 65, -1, 64, 72, 67, -1, 62, 67, 65, -1,
                    60, 67, 64, 72, 65, 69, 67, -1, 62, 69, 65, 67, 64, 62, 60, -1 };
                for (int i = 0; i < notes.Length; i++)
                    if (notes[i] >= 0) notes[i] += key;
                float step = .41f + .012f * (key + 5);
                clip = Phrase("Storybook theme " + key, notes, step, step * 1.8f, .13f + (.025f * (key + 5)));
                themes.Add(key, clip);
            }

            if (music.clip == clip && music.isPlaying) return;
            music.clip = clip;
            music.Play();
        }

        internal void Click() { effects.PlayOneShot(click); Haptic(); }
        internal void Snap() { effects.PlayOneShot(snap); Haptic(); }
        internal void Solved() { effects.PlayOneShot(solved); Haptic(); }

        private void Haptic()
        {
            if (vibration) StorybookDeviceFeedback.Vibrate();
        }

        private static AudioClip Phrase(string title, int[] notes, float step, float length, float harmonic)
        {
            int loopLength = Mathf.CeilToInt((notes.Length * step + .27f) * Rate);
            var data = new float[loopLength];
            for (int n = 0; n < notes.Length; n++)
            {
                if (notes[n] < 0) continue;
                float frequency = 440f * Mathf.Pow(2, (notes[n] - 69) / 12f);
                int start = Mathf.RoundToInt(n * step * Rate);
                int samples = Mathf.Min(Mathf.RoundToInt(length * Rate), data.Length - start);
                for (int i = 0; i < samples; i++)
                {
                    float t = i / (float)Rate;
                    float envelope = Mathf.Min(1, t * 110f) * Mathf.Exp(-4.1f * t / length)
                        * Mathf.Clamp01((samples - i) / (Rate * .018f));
                    float phase = 2 * Mathf.PI * frequency * t;
                    data[start + i] += .54f * envelope * (Mathf.Sin(phase) + harmonic * Mathf.Sin(phase * 2.01f));
                }
            }

            var clip = AudioClip.Create(title, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        internal void Release()
        {
            if (music != null) music.Stop();
            if (effects != null) effects.Stop();
            foreach (var theme in themes.Values) Object.Destroy(theme);
            Object.Destroy(click);
            Object.Destroy(snap);
            Object.Destroy(solved);
        }
    }
}
