using UnityEngine;
using UnityEngine.SceneManagement;

namespace ScrewPuzzle
{
    /// <summary>Original collection scores with gentle transitions, independent of effect volume.</summary>
    public sealed class WorkshopMusic : MonoBehaviour
    {
        public const string PreferenceKey = "ScrewPuzzle.Workshop3D.Music.v1";
        public static bool IsEnabled => PlayerPrefs.GetInt(PreferenceKey, 1) != 0;
        private static WorkshopMusic instance;
        private AudioSource source;
        private AudioClip clip;
        private AudioSource dinerSource;
        private AudioClip dinerClip;
        private AudioSource arcadeSource;
        private AudioClip arcadeClip;
        private bool paused;
        private bool focused = true;
        public static void EnsurePlaying()
        {
            if (instance == null) new GameObject("Workshop Music").AddComponent<WorkshopMusic>();
        }
        public static void Toggle()
        {
            PlayerPrefs.SetInt(PreferenceKey, IsEnabled ? 0 : 1);
            PlayerPrefs.Save();
        }
        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0;
            source.volume = 0;
            clip = Compose();
            source.clip = clip;
            source.Play();
        }
        private void Update()
        {
            string scene = SceneManager.GetActiveScene().path;
            bool diner=WorkshopCollections.IsDinerScene(scene);
            bool arcade=WorkshopCollections.IsArcadeScene(scene);
            if(arcade && arcadeSource==null)
            {
                arcadeClip=ComposeArcade();arcadeSource=gameObject.AddComponent<AudioSource>();
                arcadeSource.playOnAwake=false;arcadeSource.loop=true;arcadeSource.spatialBlend=0;arcadeSource.volume=0;
                arcadeSource.clip=arcadeClip;arcadeSource.Play();if(paused || !focused)arcadeSource.Pause();
            }
            if(diner && dinerSource==null)
            {
                dinerClip=ComposeDiner();
                dinerSource=gameObject.AddComponent<AudioSource>();
                dinerSource.playOnAwake=false;dinerSource.loop=true;dinerSource.spatialBlend=0;dinerSource.volume=0;
                dinerSource.clip=dinerClip;dinerSource.Play();
                if(paused || !focused)dinerSource.Pause();
            }
            bool shop = scene == ThreeDBoardNavigation.Selector || scene == ThreeDBoardNavigation.Home;
            bool workshop = WorkshopCollections.ForScene(scene)==WorkshopCollections.SeasideWorkshop || WorkshopCollections.ForScene(scene)==WorkshopCollections.MusicRoom || shop || scene == ThreeDBoardNavigation.Radio || scene == ThreeDBoardNavigation.ToyCar || scene == ThreeDBoardNavigation.ToyRobot || scene == ThreeDBoardNavigation.ToyTrain || scene == ThreeDBoardNavigation.ToyPlane;
            float target = IsEnabled && workshop && !paused && focused ? (shop ? .28f : .14f) : 0;
            source.volume = Mathf.MoveTowards(source.volume, target, Time.unscaledDeltaTime * .2f);
            if(dinerSource!=null)
            {
                float dinerTarget=IsEnabled && diner && !paused && focused?(scene==ThreeDBoardNavigation.DinerSelector?.24f:.14f):0;
                dinerSource.volume=Mathf.MoveTowards(dinerSource.volume,dinerTarget,Time.unscaledDeltaTime*.2f);
            }
            if(arcadeSource!=null)
            {
                float targetArcade=IsEnabled && arcade && !paused && focused?(scene==ThreeDBoardNavigation.ArcadeSelector?.24f:.14f):0;
                arcadeSource.volume=Mathf.MoveTowards(arcadeSource.volume,targetArcade,Time.unscaledDeltaTime*.2f);
            }
        }
        private void OnApplicationPause(bool value) { paused = value; RefreshPause(); }
        private void OnApplicationFocus(bool value) { focused = value; RefreshPause(); }
        private void RefreshPause()
        {
            if (source == null) return;
            if (paused || !focused) { source.Pause(); source.volume = 0; }
            else source.UnPause();
            if(dinerSource!=null)
            {
                if(paused || !focused){dinerSource.Pause();dinerSource.volume=0;}
                else dinerSource.UnPause();
            }
            if(arcadeSource!=null)
            {
                if(paused || !focused){arcadeSource.Pause();arcadeSource.volume=0;}else arcadeSource.UnPause();
            }
        }
        private void OnDestroy()
        {
            if (instance != this) return;
            instance = null;
            if (clip != null) Destroy(clip);
            if(dinerClip!=null)Destroy(dinerClip);
            if(arcadeClip!=null)Destroy(arcadeClip);
        }
        private static AudioClip ComposeArcade()
        {
            const int rate=22050;const float beat=.5f;var samples=new float[rate*32];
            int[,] chords={{48,55,60,64},{53,57,60,65},{45,52,57,60},{43,50,55,59}};
            int[] melody={79,76,72,76,81,79,76,72,77,81,84,81,79,74,71,74};
            for(int bar=0;bar<16;bar++)
            {
                float start=bar*4*beat;
                for(int step=0;step<8;step++)
                {
                    AddNote(samples,rate,start+step*.5f*beat,chords[bar%4,step%4]+12,.22f,.035f,true);
                    if(step%2==0)AddNote(samples,rate,start+step*.5f*beat,chords[bar%4,0]-12,.35f,.07f,false);
                }
                AddNote(samples,rate,start+.25f,melody[bar],.6f,.065f,true);
                if(bar%2==0)AddNote(samples,rate,start+1.25f,melody[(bar+3)%16],.5f,.045f,true);
            }
            var result=AudioClip.Create("Vintage Arcade — Pocket Circuit",samples.Length,1,rate,false);
            result.SetData(samples,0);return result;
        }
        private static AudioClip ComposeDiner()
        {
            const int rate=22050;const float beat=.5f;
            var samples=new float[rate*32];
            int[,] chords={{48,52,55,59},{45,48,52,55},{50,53,57,60},{43,47,50,53}};
            int[] melody={76,79,81,79,72,76,79,76,77,81,84,81,74,77,79,71};
            for(int bar=0;bar<16;bar++)
            {
                float start=bar*4*beat;
                for(int b=0;b<4;b++)
                {
                    int interval=b==0?0:b==1?7:b==2?9:10;
                    AddNote(samples,rate,start+b*beat,chords[bar%4,0]-12+interval,.48f,.11f,false);
                }
                foreach(float offbeat in new[]{.66f,2.66f})
                    for(int note=0;note<4;note++)AddNote(samples,rate,start+offbeat*beat,chords[bar%4,note]+12,.55f,.035f,false);
                AddNote(samples,rate,start+.66f*beat,melody[bar],.7f,.075f,false);
                if(bar%2==0)AddNote(samples,rate,start+2.66f*beat,melody[(bar+1)%16],.7f,.055f,false);
                // A quiet, deterministic brushed accent; it never changes gameplay's random state.
                uint noise=12345;
                foreach(int b in new[]{1,3})for(int i=0;i<rate/8;i++)
                {
                    noise=1664525u*noise+1013904223u;
                    float t=(float)i/rate,brush=((noise>>8)/(float)0xFFFFFF)*2-1;
                    int index=(Mathf.RoundToInt((start+b*beat)*rate)+i)%samples.Length;
                    samples[index]+=brush*.012f*Mathf.Exp(-t*36)*Mathf.Min(1,t*500);
                }
            }
            var result=AudioClip.Create("Retro Diner — Countertop Swing",samples.Length,1,rate,false);
            result.SetData(samples,0);return result;
        }
        private static AudioClip Compose()
        {
            const int rate = 22050;
            const float beat = .75f;
            // Sixteen bars in C major, with note tails wrapped across the loop seam.
            float[] samples = new float[rate * 48];
            int[,] chords = { {48,52,55}, {45,48,52}, {53,57,60}, {43,47,50} };
            int[] melody = {72,76,79,76,74,72,69,72,77,76,74,72,71,67,74,71};
            for (int bar = 0; bar < 16; bar++)
            {
                float start = bar * 4 * beat;
                for (int b = 0; b < 4; b++)
                {
                    AddNote(samples, rate, start + b * beat, chords[bar % 4,b % 3] + 12, 1.4f, .16f, false);
                    if (b % 2 == 0) AddNote(samples, rate, start + b * beat, chords[bar % 4,0], 1.8f, .13f, false);
                }
                AddNote(samples, rate, start + .5f * beat, melody[bar], 2.3f, .12f, true);
                if (bar % 2 == 0) AddNote(samples, rate, start + 2.5f * beat, melody[(bar+1)%16], 2.3f, .09f, true);
            }
            var result = AudioClip.Create("Toy Shop — Little Clockwork", samples.Length, 1, rate, false);
            result.SetData(samples, 0);
            return result;
        }
        private static void AddNote(float[] samples, int rate, float start, int midi, float duration, float gain, bool bell)
        {
            float frequency = 440f * Mathf.Pow(2f, (midi - 69) / 12f);
            int offset = Mathf.RoundToInt(start * rate);
            for (int i = 0; i < duration * rate; i++)
            {
                float t = (float)i / rate;
                float envelope = Mathf.Min(1, t * 100) * Mathf.Exp(-t * (bell ? 2.8f : 4f)) * Mathf.Clamp01((duration-t)*20);
                float phase = 2 * Mathf.PI * frequency * t;
                float tone = Mathf.Sin(phase) + (bell ? .25f : .18f) * Mathf.Sin(phase * (bell ? 2.01f : 2f)) + .06f * Mathf.Sin(phase*3);
                samples[(offset+i)%samples.Length] += tone * envelope * gain;
            }
        }
    }
}
