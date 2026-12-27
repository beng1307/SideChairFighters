using UnityEngine;

namespace SCF
{
    // Framing and shader parameters use the rendered skeleton (also on interpolated guests).
    public sealed class Arena : MonoBehaviour
    {
        public Camera view;
        [Header("Fight camera")]
        [Range(15,50)] public float pitch=32;
        [Range(-45,45)] public float yaw=24;
        [Range(24,60)] public float fieldOfView=36;
        public Vector3 targetOffset=new Vector3(0,1.24f,0);
        [Min(1)] public float minDistance=7.85f, maxDistance=22;
        [Min(.01f)] public float follow=5.8f, zoomSpeed=3;
        [Range(.2f,1)] public float padding=.52f;
        [Range(0,35)] public float occlusionAngle=26;
        public Renderer canvas;
        public Renderer[] paddingAndRopes;
        readonly Vector4[] anchors=new Vector4[6];
        readonly Vector4[] silhouettes=new Vector4[30];
        MaterialPropertyBlock block;
        Vector3 focus;
        float distance, yawOffset, yawVelocity, overlapTime;
        int offsetSign=1;
        int previous=-1;

        public void Frame(FightWorld world, bool menu, bool lobby, bool result)
        {
            if (world==null) return;
            int mode=menu ? 0 : lobby ? 1 : 2;
            bool cut=previous!=mode;
            previous=mode;
            float aspect=Mathf.Max(.55f,view.aspect);
            float slope=Mathf.Tan(fieldOfView*Mathf.Deg2Rad*.5f);
            if (cut) yawOffset=yawVelocity=overlapTime=0;
            if (mode==2 && !result) AvoidOverlap(world);
            var tilt=Quaternion.Euler(mode==2 ? pitch : 9,mode==2 ? yaw+yawOffset : 0,0);
            var forward=tilt*Vector3.forward;
            var center=(world.Center(0)+world.Center(1))*.5f;
            center.y=0;
            var aim=center+targetOffset;
            float desired=minDistance;
            if (mode!=2)
            {
                float halfHeight=menu ? Mathf.Max(1.93f,3.18f/aspect) : Mathf.Max(2.78f,4.3f/aspect);
                desired=halfHeight/slope;
                aim=new Vector3(menu ? -halfHeight*Mathf.Min(aspect,1.78f)*.41f : 0,menu ? 1.17f : 1.26f,0);
            }
            else
            {
                if (result) aim+=tilt*Vector3.up*1.14f;
                desired=Mathf.Max(result ? minDistance*1.3f : minDistance,
                    RequiredDistance(world,aim,tilt,slope,aspect,.78f));
            }

            float dt=Time.unscaledDeltaTime;
            focus=Vector3.Lerp(focus,aim,cut ? 1 : 1-Mathf.Exp(-follow*dt));
            distance=Mathf.Lerp(distance,desired,cut ? 1 : 1-Mathf.Exp(-zoomSpeed*dt));
            // When a body is knocked away faster than the zoom, keep a smaller safety margin.
            if (mode==2) distance=Mathf.Clamp(Mathf.Max(distance,
                RequiredDistance(world,focus,tilt,slope,aspect,.94f)),minDistance,maxDistance);
            view.fieldOfView=fieldOfView;
            view.transform.SetPositionAndRotation(focus-forward*distance,tilt);
            Shade(world,mode!=2);
        }

        float RequiredDistance(FightWorld world,Vector3 aim,Quaternion tilt,float slope,float aspect,float frame)
        {
            var inverse=Quaternion.Inverse(tilt);
            float required=0;
            for (int i=0;i<2;i++)
            foreach (var bone in world.Bones(i))
            {
                var point=inverse*(bone.position-aim);
                float extent=Mathf.Max((Mathf.Abs(point.x)+padding)/aspect,Mathf.Abs(point.y)+padding);
                required=Mathf.Max(required,extent/(frame*slope)-point.z);
            }
            return required;
        }

        // Brief crossings leave the camera alone. A sustained line-up gets a bounded
        // sideways look. Measure from the fixed base yaw so the correction cannot orbit.
        void AvoidOverlap(FightWorld world)
        {
            Vector3 line=world.Bones(1)[0].position-world.Bones(0)[0].position;
            line=Quaternion.Euler(0,-yaw,0)*line;
            if (line.z<0) line=-line;
            float angle=Mathf.Atan2(line.x,line.z)*Mathf.Rad2Deg;
            float dt=Time.unscaledDeltaTime;
            if (Mathf.Abs(angle)<occlusionAngle) overlapTime+=dt;
            else overlapTime=0;
            if (Mathf.Abs(angle)>5) offsetSign=angle<0 ? 1 : -1;
            float goal=overlapTime>.32f ? offsetSign*(occlusionAngle-Mathf.Abs(angle)) : 0;
            yawOffset=Mathf.SmoothDamp(yawOffset,goal,ref yawVelocity,.45f,38,dt);
        }

        void Shade(FightWorld world,bool preview)
        {
            if (!canvas) return;
            block ??=new MaterialPropertyBlock();
            for (int i=0;i<2;i++)
            {
                var parts=world.Bones(i);
                anchors[i*3]=parts[(int)Bone.Pelvis].position;
                anchors[i*3+1]=parts[(int)Bone.FootRight].position;
                anchors[i*3+2]=parts[(int)Bone.FootLeft].position;
                for (int j=0;j<parts.Length;j++)
                {
                    Vector4 p=parts[j].position;
                    p.w=j<3 ? .63f : .31f;
                    silhouettes[parts.Length*i+j]=p;
                }
            }
            block.SetFloat("_MirrorMatch",world.Fighter(0).profile.name==world.Fighter(1).profile.name ? 1 : 0);
            block.SetVectorArray("_Anchors",anchors);
            canvas.SetPropertyBlock(block);
            block.Clear();
            block.SetFloat("_Preview",preview ? 1 : 0);
            block.SetVectorArray("_Fighters",silhouettes);
            foreach (var item in paddingAndRopes) item.SetPropertyBlock(block);
            block.Clear();
        }
    }
}
