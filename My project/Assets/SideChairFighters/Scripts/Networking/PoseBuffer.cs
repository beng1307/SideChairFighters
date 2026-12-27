using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace SCF
{
    // Full snapshots. Dropping any one packet never invalidates the next.
    public sealed class PoseBuffer
    {
        sealed class Frame
        {
            public int tick;
            public byte[] states = new byte[2];
            public Vector3[] p;
            public Quaternion[] q;
        }
        readonly Transform[][] bones;
        readonly List<Frame> history = new List<Frame>(8);
        public int Latest { get; private set; } = -1;
        public float RenderTick { get; private set; } = -1;
        public byte[] States { get; private set; } = new byte[2];
        public PoseBuffer(FightWorld world) => bones = new[] { world.Bones(0), world.Bones(1) };
        public void Write(BinaryWriter w, FightWorld world, int tick)
        {
            w.Write(tick);
            for (int i=0;i<2;i++)
            {
                w.Write(world.State(i));
                foreach (var t in bones[i])
                {
                    t.GetPositionAndRotation(out var p, out var q);
                    w.Write((short)Mathf.RoundToInt(p.x*1000)); w.Write((short)Mathf.RoundToInt(p.y*1000));
                    w.Write((short)Mathf.RoundToInt(p.z*1000));
                    w.Write((short)(q.x*32767)); w.Write((short)(q.y*32767));
                    w.Write((short)(q.z*32767)); w.Write((short)(q.w*32767));
                }
            }
        }
        public void Read(BinaryReader r)
        {
            int tick = r.ReadInt32();
            if (tick <= Latest) return;
            int n = bones[0].Length + bones[1].Length;
            var frame = new Frame { tick=tick, p=new Vector3[n], q=new Quaternion[n] };
            int k = 0;
            for (int side=0;side<2;side++)
            {
                frame.states[side] = r.ReadByte();
                foreach (var bone in bones[side])
                {
                    var p = new Vector3(r.ReadInt16(),r.ReadInt16(),r.ReadInt16())*.001f;
                    var q = new Quaternion(r.ReadInt16()/32767f,r.ReadInt16()/32767f,r.ReadInt16()/32767f,r.ReadInt16()/32767f);
                    if (p.sqrMagnitude > 400 || Quaternion.Dot(q,q) < .95f || Quaternion.Dot(q,q)>1.05f)
                        throw new InvalidDataException();
                    frame.p[k]=p; frame.q[k++]=q.normalized;
                }
            }
            Protocol.End(r);
            if (history.Count > 0 && (tick - Latest > 15 ||
                (history[history.Count-1].p[0]-frame.p[0]).sqrMagnitude > 2.25f)) history.Clear();
            if (history.Count == 0) RenderTick = tick;
            Latest = tick;
            if (history.Count >= 8) history.RemoveAt(0);
            history.Add(frame);
        }
        public void Render(float hostTick)
        {
            if (history.Count == 0) return;
            RenderTick = Mathf.Clamp(hostTick - 6, RenderTick, Latest);
            while (history.Count>1 && history[1].tick <= RenderTick) history.RemoveAt(0);
            var a=history[0]; var b=history[Math.Min(1,history.Count-1)];
            var t=Mathf.InverseLerp(a.tick,b.tick,RenderTick);
            int k=0;
            States=a.states;
            foreach (var parts in bones)
                foreach (var bone in parts)
                {
                    bone.SetPositionAndRotation(Vector3.Lerp(a.p[k],b.p[k],t),Quaternion.Slerp(a.q[k],b.q[k],t));
                    k++;
                }
        }
    }
}
