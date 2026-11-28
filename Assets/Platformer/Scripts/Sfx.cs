using System;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    /// <summary>Tiny chiptune-style sound effects synthesised at startup (no audio assets needed).</summary>
    public static class Sfx
    {
        const int SampleRate = 44100;

        enum Wave { Square, Triangle, Noise }

        struct Note
        {
            public float From, To, Duration, Volume;
            public Wave Wave;

            public Note(float from, float to, float duration, Wave wave = Wave.Square, float volume = 1f)
            {
                From = from; To = to; Duration = duration; Wave = wave; Volume = volume;
            }
        }

        static AudioSource source;
        static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();

        public static void Init(GameObject host)
        {
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0.3f;
            if (Clips.Count > 0) return;

            Add("jump", new Note(300, 700, 0.16f));
            Add("coin", new Note(988, 988, 0.07f), new Note(1319, 1319, 0.3f));
            Add("stomp", new Note(500, 120, 0.12f));
            Add("bump", new Note(160, 90, 0.09f, Wave.Triangle));
            Add("break", new Note(0, 0, 0.25f, Wave.Noise));
            Add("sprout", new Note(260, 1040, 0.45f, Wave.Triangle));
            Add("powerup", Arp(0.05f, 523, 659, 784, 1046, 1318, 1568, 2093));
            Add("shrink", new Note(900, 200, 0.4f));
            Add("die", new Note(988, 988, 0.12f), new Note(0, 0, 0.08f), new Note(740, 740, 0.12f),
                new Note(587, 587, 0.12f), new Note(494, 494, 0.12f), new Note(392, 196, 0.5f));
            Add("oneup", Arp(0.08f, 659, 784, 1318, 1046, 1175, 1568));
            Add("clear", Arp(0.11f, 392, 523, 659, 784, 1046, 1318, 1568, 1568, 1568));
            Add("tick", new Note(1600, 1600, 0.02f, Wave.Square, 0.5f));
            Add("pause", new Note(660, 660, 0.06f), new Note(880, 880, 0.06f));
            Add("start", Arp(0.09f, 523, 659, 784, 1046));
        }

        public static void Play(string name, float volume = 1f)
        {
            if (source != null && Clips.TryGetValue(name, out var clip)) source.PlayOneShot(clip, volume);
        }

        static Note[] Arp(float step, params float[] freqs)
        {
            var notes = new Note[freqs.Length];
            for (int i = 0; i < freqs.Length; i++) notes[i] = new Note(freqs[i], freqs[i], step);
            return notes;
        }

        static void Add(string name, params Note[] notes)
        {
            int total = 0;
            foreach (var n in notes) total += (int)(n.Duration * SampleRate);
            var data = new float[total];
            var rng = new System.Random(name.GetHashCode());
            int offset = 0;
            double phase = 0;
            float noiseValue = 0;
            foreach (var n in notes)
            {
                int count = (int)(n.Duration * SampleRate);
                for (int i = 0; i < count; i++)
                {
                    float t = (float)i / count;
                    float freq = Mathf.Lerp(n.From, n.To, t);
                    float env = n.Volume * (1f - t * 0.7f) * Mathf.Min(1f, (count - i) / 200f);
                    float sample = 0f;
                    if (n.Wave == Wave.Noise)
                    {
                        if (i % 6 == 0) noiseValue = (float)(rng.NextDouble() * 2 - 1);
                        sample = noiseValue;
                    }
                    else if (freq > 0)
                    {
                        phase += freq / SampleRate;
                        double p = phase - Math.Floor(phase);
                        sample = n.Wave == Wave.Square
                            ? (p < 0.5 ? 0.6f : -0.6f)
                            : (float)(4 * Math.Abs(p - 0.5) - 1);
                    }
                    data[offset + i] = sample * env;
                }
                offset += count;
            }
            var clip = AudioClip.Create(name, total, 1, SampleRate, false);
            clip.SetData(data, 0);
            Clips[name] = clip;
        }
    }
}
