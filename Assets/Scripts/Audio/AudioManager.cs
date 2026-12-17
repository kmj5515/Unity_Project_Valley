using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGift
{
    /// <summary>BGM (cross-faded) + one-shot SFX, loaded by name from Resources/Audio/{BGM,SFX}.</summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Instance = null;

        public float bgmVolume = 0.55f;

        AudioSource bgm;
        AudioSource sfx;
        readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        Coroutine fadeRoutine;

        public static AudioManager Create(Transform parent)
        {
            var go = new GameObject("Audio");
            go.transform.SetParent(parent, false);
            var a = go.AddComponent<AudioManager>();
            Instance = a;
            a.bgm = go.AddComponent<AudioSource>();
            a.bgm.loop = true;
            a.bgm.playOnAwake = false;
            a.sfx = go.AddComponent<AudioSource>();
            a.sfx.playOnAwake = false;
            return a;
        }

        AudioClip Load(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (cache.TryGetValue(path, out var clip)) return clip;
            clip = Resources.Load<AudioClip>(path);
            if (clip == null) Debug.LogWarning($"[Audio] Missing clip Resources/{path}");
            cache[path] = clip;
            return clip;
        }

        public void PlayBgm(string name)
        {
            var clip = Load("Audio/BGM/" + name);
            if (clip == null || (bgm.clip == clip && bgm.isPlaying)) return;
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(SwapBgm(clip));
        }

        IEnumerator SwapBgm(AudioClip clip)
        {
            if (bgm.isPlaying)
            {
                for (float v = bgm.volume; v > 0f; v -= Time.deltaTime * bgmVolume)
                {
                    bgm.volume = v;
                    yield return null;
                }
            }
            bgm.clip = clip;
            bgm.volume = 0f;
            bgm.Play();
            for (float v = 0f; v < bgmVolume; v += Time.deltaTime * bgmVolume * 0.5f)
            {
                bgm.volume = v;
                yield return null;
            }
            bgm.volume = bgmVolume;
        }

        public void PlaySfx(string name, float volume = 1f)
        {
            var clip = Load("Audio/SFX/" + name);
            if (clip != null) sfx.PlayOneShot(clip, volume);
        }

        // ------------------------------------------------------------ master volume

        const string VolumeKey = "MyGift.Volume";
        static readonly float[] VolumeSteps = { 1f, 0.6f, 0.3f, 0f };

        /// <summary>Master volume (0..1), saved between sessions.</summary>
        public static float MasterVolume
        {
            get => PlayerPrefs.GetFloat(VolumeKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
                AudioListener.volume = Mathf.Clamp01(value);
            }
        }

        /// <summary>100% → 60% → 30% → off → 100% …</summary>
        public static float CycleVolume()
        {
            float cur = MasterVolume;
            int idx = 0;
            for (int i = 0; i < VolumeSteps.Length; i++)
                if (Mathf.Abs(VolumeSteps[i] - cur) < 0.01f) idx = i;
            MasterVolume = VolumeSteps[(idx + 1) % VolumeSteps.Length];
            return MasterVolume;
        }

        void Start() => AudioListener.volume = MasterVolume;

        // ------------------------------------------------------------ synthesized cues

        AudioClip chimeSoft, chimeIllusion, tick;

        /// <summary>Soft bell when a new path connects; a two-note chime for illusion connections.</summary>
        public void PlayChime(bool illusion)
        {
            if (illusion)
            {
                if (chimeIllusion == null) chimeIllusion = Bell("ChimeIllusion", new[] { 783.99f, 1174.66f, 1567.98f }, 0.11f, 1.8f);
                sfx.PlayOneShot(chimeIllusion, 0.55f);
            }
            else
            {
                if (chimeSoft == null) chimeSoft = Bell("ChimeSoft", new[] { 1046.5f }, 0f, 1.1f);
                sfx.PlayOneShot(chimeSoft, 0.35f);
            }
        }

        /// <summary>Short wooden click (a mechanism passes a notch).</summary>
        public void PlayTick(float volume = 0.35f)
        {
            if (tick == null) tick = Tick();
            sfx.PlayOneShot(tick, volume);
        }

        const int Rate = 44100;

        static AudioClip Bell(string name, float[] notes, float stagger, float length)
        {
            int n = (int)(Rate * length);
            var data = new float[n];
            for (int k = 0; k < notes.Length; k++)
            {
                int start = (int)(Rate * stagger * k);
                float f = notes[k];
                for (int i = start; i < n; i++)
                {
                    float t = (i - start) / (float)Rate;
                    float env = Mathf.Exp(-t * 3.2f) * Mathf.Min(1f, t * 400f);
                    float s = Mathf.Sin(2f * Mathf.PI * f * t)
                            + 0.35f * Mathf.Sin(2f * Mathf.PI * f * 2.01f * t) * Mathf.Exp(-t * 4f)
                            + 0.12f * Mathf.Sin(2f * Mathf.PI * f * 3.02f * t) * Mathf.Exp(-t * 7f);
                    data[i] += s * env * 0.3f;
                }
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip Tick()
        {
            int n = (int)(Rate * 0.06f);
            var data = new float[n];
            var rng = new System.Random(7);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-t * 90f);
                float body = Mathf.Sin(2f * Mathf.PI * 1400f * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * 520f * t) * 0.4f;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * Mathf.Exp(-t * 300f);
                data[i] = (body * 0.7f + noise * 0.5f) * env * 0.6f;
            }
            var clip = AudioClip.Create("Tick", n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
