using UnityEngine;

namespace ScrewPuzzle
{
    /// <summary>Short, scene-owned mechanical cues; respects the game's sound preference.</summary>
    public sealed class Radio3DFeedback : MonoBehaviour
    {
        private AudioSource source;
        private AudioClip unscrew;
        private AudioClip arrival;
        private AudioClip release;
        private AudioClip completion;
        private AudioClip blocked;
        private readonly AudioClip[] tools = new AudioClip[3];

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            unscrew = CreateCue("Screw ratchet", 0.36f, 0);
            arrival = CreateCue("Tray click", 0.07f, 1);
            release = CreateCue("Plate release", 0.22f, 2);
            completion = CreateCue("Workshop celebration", 0.9f, 3);
            blocked = CreateCue("Blocked screw tap", .09f, 7);
            tools[0] = CreateCue("Broom sweep", .28f, 4);
            tools[1] = CreateCue("Magnet pull", .3f, 5);
            tools[2] = CreateCue("Drill turn", .25f, 6);
        }

        public void PlayUnscrew() { Play(unscrew, 0.23f); }
        public void PlayArrival() { Play(arrival, 0.22f); }
        public void PlayRelease() { Play(release, 0.28f); }
        public void PlayCompletion() { Play(completion, 0.22f); }
        public void PlayBlocked() { Play(blocked, .13f); }
        public void PlayBooster(WorkshopBooster kind) { Play(tools[(int)kind], .23f); }
        public void Stop() { if (source != null) source.Stop(); }
        private void Play(AudioClip clip, float volume)
        {
            source.mute = !FeedbackAudio.IsSoundEnabled;
            if (!source.mute) source.PlayOneShot(clip, volume);
        }
        private void Update() { source.mute = !FeedbackAudio.IsSoundEnabled; }
        private void OnApplicationFocus(bool focused) { if (!focused) Stop(); }

        private static AudioClip CreateCue(string name, float duration, int kind)
        {
            const int rate = 44100;
            float[] samples = new float[Mathf.CeilToInt(rate * duration)];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)rate;
                float envelope = Mathf.Sin(Mathf.PI * t / duration);
                float value;
                if (kind == 0)
                {
                    float pulse = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * 22f * t)), 6f);
                    value = pulse * (0.6f * Mathf.Sin(2f * Mathf.PI * 760f * t) + 0.25f * Mathf.Sin(2f * Mathf.PI * 1730f * t));
                }
                else if (kind == 3)
                {
                    int note = Mathf.Min(2, (int)(t / 0.18f));
                    float frequency = note == 0 ? 523.25f : note == 1 ? 659.25f : 783.99f;
                    float local = t - note * 0.18f;
                    value = Mathf.Sin(2f * Mathf.PI * frequency * local) * Mathf.Exp(-local * 7f) * Mathf.Min(1f, local * 120f);
                }
                else if (kind == 7)
                { value = Mathf.Sin(2f * Mathf.PI * 180f * t) * Mathf.Exp(-t * 38f); }
                else if (kind >= 4)
                {
                    float progress = t / duration;
                    float frequency = kind == 4 ? 1800f - 1200f * progress : kind == 5 ? 330f + 550f * progress : 145f;
                    float phase = kind == 4 ? 1800f*t - 600f*t*t/duration : kind == 5 ? 330f*t + 275f*t*t/duration : 145f*t;
                    value = Mathf.Sin(2f*Mathf.PI*phase) * (kind == 6 ? .5f + .5f*Mathf.Sin(2f*Mathf.PI*32f*t) : .65f);
                    value += .15f * Mathf.Sin(2f*Mathf.PI*frequency*2.1f*t);
                }
                else
                {
                    float frequency = kind == 1 ? 1200f : 185f;
                    value = Mathf.Exp(-t * (kind == 1 ? 60f : 18f)) *
                        (Mathf.Sin(2f * Mathf.PI * frequency * t) + 0.25f * Mathf.Sin(2f * Mathf.PI * frequency * 2.7f * t));
                }
                samples[i] = value * envelope * 0.7f;
            }
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            Stop();
            if (unscrew != null) Destroy(unscrew);
            if (arrival != null) Destroy(arrival);
            if (release != null) Destroy(release);
            if (completion != null) Destroy(completion);
            if (blocked != null) Destroy(blocked);
            foreach (var clip in tools) if (clip != null) Destroy(clip);
        }
    }
}
