using System;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using Wolf.Core;
using Wolf.Player;
using Wolf.Settings;
using Object = UnityEngine.Object;

namespace Wolf.Story.Unity
{
    // One line at a time. Synthesis runs off the game thread, playback stays in the game mixer.
    internal sealed class DialogueVoice
    {
        [DllImport("WolfSpeech", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern int SpeakLine(string text, int female, int variant, [Out] byte[] wave, int capacity);

        Task<(float[] pcm, int rate)> pending;
        float[] samples;
        AudioSource source;
        AudioLowPassFilter filter;
        UlfrPose actor;
        Transform listener;
        float jaw;
        bool warned, generated;
        float recordingGain;

        static string Spoken(string text)
        {
            string line=text;
            // Remove nested directions before expanding pronunciation. Never alter the subtitle.
            for (int i=0;i<8;i++)
            {
                var next=Regex.Replace(line,@"\([^()]*\)|\[[^\[\]]*\]|\{[^{}]*\}|<[^>]*>"," ");
                if (next==line) break;
                line=next;
            }
            line=Regex.Replace(line,@"\bSt\.(?=\s|$)","Saint",RegexOptions.IgnoreCase);
            line=Regex.Replace(line,@"\bJ[oó]rv[ií]k","Yorvik",RegexOptions.IgnoreCase);
            line=Regex.Replace(line,@"\bjarl","yarl",RegexOptions.IgnoreCase);
            line=Regex.Replace(line,@"\bh+m+\b","hmmmmm",RegexOptions.IgnoreCase);
            return Regex.Replace(line.Replace("*","").Replace("…",", ").Replace("—",", "),@"\s+"," ").Trim();
        }

        static (float[], int) Render(string line, int female, int variant)
        {
            var wave = new byte[4000000];
            if(line.Contains("hmmmmm"))
            {
                // A voiced closed-mouth hum instead of SAPI spelling the letters.
                var pcm=new System.Collections.Generic.List<float>();
                var parts=line.Split(new[]{"hmmmmm"},StringSplitOptions.None);
                for(int j=0;j<parts.Length;j++)
                {
                    if(j>0)
                        for(int i=0;i<10300;i++)
                        {
                            double t=i/22050d;
                            double phase=2*Math.PI*(female==1?187:117)*(t+.025*Math.Sin(t*7));
                            pcm.Add((float)(.16*Math.Sin(Math.PI*i/10300)*(Math.Sin(phase)+.39*Math.Sin(phase*2)+.1*Math.Sin(phase*3))));
                        }
                    if(!Regex.IsMatch(parts[j],@"\p{L}|\d")) continue;
                    var (voice,hz)=Render(parts[j].TrimStart(' ','.',','),female,variant);
                    if(voice!=null && hz>0)
                        for(double i=0;i<voice.Length;i+=hz/22050d) pcm.Add(voice[(int)i]);
                }
                return (pcm.ToArray(),22050);
            }
            int end = SpeakLine(line, female, variant, wave, wave.Length);
            if (end < 44 || end > wave.Length || BitConverter.ToInt16(wave,20) != 1 ||
                BitConverter.ToInt16(wave,22) != 1 || BitConverter.ToInt16(wave,34) != 16) return default;
            int rate = BitConverter.ToInt32(wave,24);
            if (rate < 8000 || rate > 96000) return default;
            for (int i=12; i<=end-8;)
            {
                int n = BitConverter.ToInt32(wave,i+4);
                if (n < 0 || n > end-i-8) break;
                if (BitConverter.ToInt32(wave,i) == 0x61746164 && n >= 2) // data
                {
                    var pcm = new float[n/2];
                    for (int k=0; k<pcm.Length; k++) pcm[k] = BitConverter.ToInt16(wave,i+8+2*k)/32768f;
                    return (pcm,rate);
                }
                i += 8+n+(n&1);
            }
            return default;
        }

        static string Key(string s) => s.Replace("_","").Replace(" ","").ToLowerInvariant();

        UlfrPose FindActor(string id)
        {
            if (id == "player" && listener)
            {
                var player = listener.GetComponentInChildren<UlfrPose>();
                if (player) return player;
            }
            string raw = Key(id);
            string key = id switch {
                "cenwulf_old" => "cenwulf", "eydis_young" => "eydis", "leofrun_child" => "leofrun",
                "old_woman_ashby" => "ashbyelder", "bishop_wigmund" => "wigmund",
                "godric_scop" => "godric", "geir_watchman" => "watchman",
                "dane_warrior" => "raider", "saxon_warrior" => "fyrdman",
                "saxon_sentry" => "sentry", "player" => "ulfr", _ => Key(id)
            };
            UlfrPose best = null;
            float score = float.MaxValue;
            foreach (var p in Object.FindObjectsByType<UlfrPose>())
            {
                if (!p.Head) continue;
                int rank = Key(p.Identity) == key ? 2 : 3;
                for (var t=p.transform.parent; t; t=t.parent)
                {
                    var name = Key(t.name);
                    if (name == key || name == raw) { rank = 0; break; }
                    if (name.Contains(key)) rank = 1;
                }
                if (rank == 3) continue;
                float d = rank*1000 + (listener ? Vector3.Distance(p.Head.position,listener.position) : 0);
                if (d < score) { score = d; best = p; }
            }
            return best;
        }

        public void Start(Transform host, string id, string text, bool cinematic = false, AudioClip recording = null)
        {
            Stop();
            if (string.IsNullOrEmpty(id) || id=="narrator" || string.IsNullOrWhiteSpace(text)) return;
            var line=Spoken(text);
            if (!Regex.IsMatch(line,@"\p{L}|\d")) return;
            var player = GameObject.FindWithTag("Player");
            listener = player ? player.transform : Camera.main ? Camera.main.transform : null;
            actor = FindActor(id);
            // In a directed close-up, the point of hearing travels with the shot.
            if (Camera.main && (cinematic || ((!actor || !player || Vector3.Distance(actor.Head.position,player.transform.position)>3.5f) && Camera.main.TryGetComponent<global::Unity.Cinemachine.CinemachineBrain>(out var brain) && !brain.enabled)))
                listener = Camera.main.transform;
            int female = id is "eydis" or "eydis_young" or "gytha" or "mildgyth" or "wilburh" or "wulfhild" or "leofrun" or "hild" or "leofrun_child" or "old_woman_ashby" ? 1 : 0;
            int variant = id.StartsWith("eydis") ? 1 : 0;


            if (!source)
            {
                var go = new GameObject("Dialogue voice");
                go.transform.SetParent(host,false);
                source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.dopplerLevel = 0;
                // Camera pans should change direction, not the player's distance to the speaker.
                source.SetCustomCurve(AudioSourceCurveType.CustomRolloff,AnimationCurve.Linear(0,1,1,1));
                source.rolloffMode = AudioRolloffMode.Custom;
                filter = go.AddComponent<AudioLowPassFilter>();
            }
            source.spatialBlend = actor && id!="player" ? .86f : 0;
            recordingGain = recording && id=="eadwulf" ? .76f : recording && id=="godric_scop" ? .84f : 1f;
            if (recording)
            {
                source.clip = recording;
                source.pitch = id == "player" && actor && actor.Identity == "Aldric" ? 1.12f : 1f;
                if (actor)
                {
                    samples = new float[recording.samples * recording.channels];
                    recording.GetData(samples,0);
                    source.transform.position = actor.Head.position;
                }
                source.volume = 0;
                source.Play();
                return;
            }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            pending = Task.Run(() => Render(line,female,variant));
            source.pitch = id switch {
                "eadwulf" => .925f, "sigtrygg" => .87f, "asgeir" or "cenwulf" or "cenwulf_old" => .91f,
                "hrolf" => .95f, "wynstan" => 1.045f, "saxon_boy" or "leofrun_child" => 1.19f,
                "eydis_young" => 1.11f, "player" when actor && actor.Identity=="Aldric" => 1.16f,
                _ => 1f
            };
#endif
        }

        public bool Speaking=>source && source.isPlaying && source.volume>.001f;
        public bool Busy => pending != null || (source && source.clip && (source.isPlaying || AudioListener.pause));

        public void Tick()
        {
            if (!source) return;
            if (pending != null)
            {
                if (!pending.IsCompleted) return;
                var result = pending;
                pending = null;
                if (result.IsFaulted || result.Result.pcm == null)
                {
                    if (!warned) Debug.LogWarning("[Voice] Windows English speech unavailable. Subtitles remain active. " + result.Exception?.GetBaseException().Message);
                    warned = true;
                    return;
                }
                samples = result.Result.pcm;
                generated = true;
                source.clip = AudioClip.Create("Saga dialogue",samples.Length,1,result.Result.rate,false);
                source.clip.SetData(samples,0);
                source.Play();
            }
            if (!source.clip || AudioListener.pause) return;
            if (!source.isPlaying || (actor && !actor.gameObject.activeInHierarchy)) { Stop(); return; }
            float metres = 0;
            if (actor)
            {
                source.transform.position = actor.Head.position;
                if (listener) metres = Vector3.Distance(listener.position,actor.Head.position);
                int first = source.timeSamples * source.clip.channels, end = Mathf.Min(samples.Length,first+source.clip.frequency*source.clip.channels/25);
                float power = 0;
                for (int i=first; i<end; i++) power += samples[i]*samples[i];
                float open = Mathf.Clamp01(7*Mathf.Sqrt(power/Mathf.Max(1,end-first))-.025f);
                jaw = Mathf.MoveTowards(jaw,open,Time.unscaledDeltaTime*(open>jaw?15:9));
                actor.Speak(jaw);
            }
            float distance = Mathf.InverseLerp(2.5f,32,metres);
            float gain = (1-distance)/(1+distance*6);
            filter.cutoffFrequency = Mathf.Lerp(16500,1450,Mathf.Sqrt(distance));
            source.volume = recordingGain*gain*(Services.TryGet(out AudioVolumes volumes) ? volumes.Of(Bus.Voice) : 1);
        }

        public void Stop()
        {
            pending = null;
            if (source && source.clip)
            {
                source.Stop();
                if (generated) Object.Destroy(source.clip);
                generated = false;
                source.clip = null;
            }
            if (actor) actor.Speak(0);
            jaw = 0;
            actor = null;
            samples = null;
        }
    }
}
