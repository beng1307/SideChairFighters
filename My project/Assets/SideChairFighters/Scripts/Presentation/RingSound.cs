using System.Collections.Generic;
using UnityEngine;

namespace SCF
{
    // Original, short non-verbal cues, generated once and played only for confirmed events.
    public sealed class RingSound
    {
        readonly Dictionary<string,AudioClip> clips = new Dictionary<string,AudioClip>();
        readonly AudioSource source;
        public RingSound(GameObject root)
        {
            source=root.AddComponent<AudioSource>(); source.playOnAwake=false;
            Tone("bell",850,1.05f,.015f,1);
            Tone("hit",106,.21f,.48f,3.8f);
            Tone("miss",220,.24f,.89f,1.33f);
            Tone("block",340,.18f,.31f,2);
            Tone("ko",93,1.12f,.09f,2.1f);
            Tone("fall",58,.41f,.59f,2.6f);
            Tone("grab",168,.24f,.27f,.45f);
            Tone("release",260,.12f,.22f,.68f);
        }
        void Tone(string name,float hz,float length,float noise,float pitch)
        {
            const int rate=24000;
            var samples=new float[(int)(length*rate)];
            var random=new System.Random(5);
            float phase=0,air=0;
            for (int i=0;i<samples.Length;i++)
            {
                float t=i/(float)samples.Length;
                phase+=Mathf.Lerp(pitch,1,t)*hz*2*Mathf.PI/rate;
                air=Mathf.Lerp(air,(float)random.NextDouble()*2-1,name=="miss" ? .2f : .65f);
                float body=Mathf.Sin(phase)*.64f+Mathf.Sin(phase*2.35f)*.21f+Mathf.Sin(phase*3.51f)*.13f;
                float gain=name=="miss" ? Mathf.Sin(t*Mathf.PI)*.65f : Mathf.Exp(-5*t)*Mathf.Min(i*.025f,1);
                samples[i]=gain*Mathf.Lerp(body,air,noise);
            }
            var clip=AudioClip.Create(name,samples.Length,1,rate,false);
            clip.SetData(samples,0); clips[name]=clip;
        }
        public void Play(string cue)
        {
            if (clips.TryGetValue(cue,out var clip)) source.PlayOneShot(clip);
        }
    }
}
