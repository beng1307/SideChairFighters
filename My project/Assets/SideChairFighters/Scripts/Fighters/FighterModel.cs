using UnityEngine;
using static SCF.FighterMesh;

namespace SCF
{
    // All art is below the fifteen pose points or bound to them. No collider is generated here.
    sealed class FighterModel
    {
        static readonly Color Ink = new Color32(47,32,34,255);
        static readonly Color Ivory = new Color32(255,235,212,255);
        static readonly Color Cotton = new Color32(244,215,192,255);
        readonly Color team;
        readonly FighterSilhouette shape;
        readonly BodyShape rig;
        readonly int profile;
        readonly Transform[] bones = new Transform[15];

        FighterModel(int profile, int side)
        {
            this.profile = profile;
            shape = new FighterSilhouette(profile);
            rig = new BodyShape(profile);
            team = side == 0 ? new Color32(215,39,59,255) : new Color32(45,103,230,255);
        }

        public static GameObject Build(int profile, int side) => new FighterModel(profile,side).Create(side);

        GameObject Create(int side)
        {
            var root = new GameObject(shape.name + (side == 0 ? " Red" : " Blue"));
            var stance = new Stance();
            stance.Solve(new PoseProfile(),0,1,0,false,0,null,0,0,0,profile);
            for (int n=0;n<bones.Length;n++)
            {
                bones[n] = new GameObject(((Bone)n).ToString()).transform;
                bones[n].SetParent(root.transform,false);
                bones[n].SetPositionAndRotation(stance.point[n],stance.rotation[n]);
            }
            var body = root.AddComponent<SkinnedMeshRenderer>();
            body.sharedMesh = Shared(shape.name+"-Body",() => shape.Body(bones));
            body.sharedMaterial = DemoArt.Material(shape.skin);
            body.bones = new[] { bones[0],bones[1],bones[2] };
            body.rootBone = bones[0];
            body.updateWhenOffscreen = true;
            Face();
            Clothing();
            for (int i=0;i<2;i++)
            {
                Arm(3+i*3,2*i-1);
                Leg(9+i*3,2*i-1);
            }
            return root;
        }

        static Transform Part(Transform parent, string name, Color color, Mesh mesh, Vector3 position,
            Vector3? size = null, Quaternion? rotation = null)
        {
            var part = new GameObject(name).transform;
            part.SetParent(parent,false);
            part.localPosition = position;
            part.localRotation = rotation ?? Quaternion.identity;
            part.localScale = size ?? Vector3.one;
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = DemoArt.Material(color);
            return part;
        }

        void Face()
        {
            Transform head = bones[2];
            float ear = shape.eyes + new[]{.104f,-.124f,.255f}[profile];
            float size = profile==1 ? .083f : .11f;
            for (int z=-1;z<=1;z+=2)
            {
                Part(head,"Ear",shape.skin,Round,new Vector3(-.018f,ear,z*shape.EarWidth(ear))-head.position,
                    new Vector3(.92f,1,.91f)*size);
                float eye = z*shape.width*(profile==0?.46f:.512f);
                Vector3 p = shape.Face(shape.eyes,eye,.009f);
                Vector3 up = shape.Face(shape.eyes+.04f,eye)-shape.Face(shape.eyes-.04f,eye);
                Part(head,"Eye",Ink,Shared("Eye",()=>Capsule(.047f,.024f,.024f)),
                    p-head.position,Vector3.one*(profile==1?.88f:1.04f),Quaternion.FromToRotation(Vector3.up,up));
            }
            Part(head,"Mouth",Ink,Shared("Mouth",() => Capsule(.054f,.017f,.017f)),
                shape.Face(shape.eyes-.127f,0,.009f)-head.position,Vector3.one,Quaternion.Euler(90,0,0));

            if (profile == 0)
            {
                Part(head,"Plaster",Cotton,Shared("Bruno-PlasterA",() => shape.Patch(-1)),-head.position);
                Part(head,"Plaster",Ivory,Shared("Bruno-PlasterB",() => shape.Patch(1)),-head.position);
            }
            else if (profile == 1)
            {
                var sprout = Shared("Flo-Sprout",() => Surface(20,24,(i,turn) =>
                {
                    float t = i/19f;
                    float r = .043f + .053f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,.73f,t));
                    if (t>.73f) r *= Mathf.Sqrt(Mathf.Clamp01(1-Mathf.Pow((t-.73f)/.27f,2)));
                    var axis = Quaternion.Euler(t*78,0,0);
                    var center = new Vector3(0,.438f*t-.17f*t*t,.263f*t*t);
                    return center + axis*Ring(turn,0,r,r);
                }));
                for(int z=-1;z<=1;z+=2)
                    Part(head,"Sprout",shape.skin,sprout,new Vector3(0,shape.top-.05f,0)-head.position,
                        new Vector3(1,z<0?1:.86f,z),Quaternion.Euler(0,0,z*13));
            }
            else Part(head,"Headband",Ivory,Shared("Toni-Headband",shape.Headband),-head.position);
        }

        void Clothing()
        {
            Transform hips = bones[0];
            Vector3 origin = Vector3.up*(shape.waist-(rig.slim ? 0 : .045f))-hips.position;
            Vector3 cut = new Vector3(1,rig.slim ? 1 : 1.14f,1);
            Part(hips,"Shorts",shape.cloth,Shared(shape.name+"-Shorts",() => shape.Shorts(0)),origin,cut);
            Part(hips,"Waistband",Ivory,Shared(shape.name+"-Waistband",shape.Waistband),origin);
            for (int i=1;i<=2;i++)
            {
                var stripe = Shared(shape.name+"-Stripe"+i,() => shape.Shorts(i));
                for (int z=-1;z<=1;z+=2)
                    Part(hips,"Stripe",Ivory,stripe,origin,new Vector3(1,cut.y,z));
            }
        }

        void Arm(int n, int z)
        {
            float arm = shape.arm;
            Transform fore = bones[n+1];
            Part(bones[n],"Upper arm",shape.skin,Shared(shape.name+"-Upper",() =>
                Capsule(.225f,arm*1.07f,arm)),Vector3.zero);
            Part(fore,"Forearm",shape.skin,Shared(shape.name+"-Fore",() =>
                Capsule(.213f,arm,arm*.965f)),Vector3.zero);
            Part(fore,"Wrap",Cotton,Wrap,new Vector3(0,.038f,0),new Vector3(arm*1.064f,.036f,arm*1.064f));
            Part(fore,"Wrap",Ivory,Wrap,new Vector3(0,.102f,0),new Vector3(arm*1.085f,.036f,arm*1.085f));
            Part(fore,"Corner tape",team,Wrap,new Vector3(0,.011f,0),new Vector3(arm*1.078f,.012f,arm*1.078f));

            Transform hand = bones[n+2];
            var palm = new GameObject("Hand").transform;
            palm.SetParent(hand,false);
            palm.localScale = new Vector3(1,1,z)*shape.hand;
            Part(palm,"Palm",shape.skin,Round,new Vector3(-.024f,0,0),new Vector3(.154f,.188f,.14f));
            Part(palm,"Thumb",shape.skin,Shared("Thumb",() => Capsule(.048f,.088f,.079f)),
                new Vector3(.013f,.064f,-.126f),Vector3.one,Quaternion.Euler(16,0,51));
            var fingers = new Transform[3];
            for (int j=0;j<fingers.Length;j++)
            {
                var finger = fingers[j] = new GameObject("Finger").transform;
                finger.SetParent(palm,false);
                finger.localPosition = new Vector3(j==1?.069f:.049f,(1-j)*.119f,.081f);
                finger.localScale = Vector3.one*(j==2?.91f:1);
                Part(finger,"Finger tip",shape.skin,Shared("Digit",() => Capsule(.054f,.067f,.074f)),
                    new Vector3(.092f,0,0),Vector3.one,Quaternion.Euler(0,0,-90));
                Part(finger,"Band",Ink,Wrap,new Vector3(.041f,0,0),new Vector3(.077f,.03f,.077f),
                    Quaternion.Euler(0,0,-90));
            }
            palm.gameObject.AddComponent<FistPose>().Bind(bones[1],fingers,rig.handDepth);
        }

        void Leg(int n, int z)
        {
            float half = rig.leg*.5f;
            Part(bones[n],"Thigh",shape.skin,Shared(shape.name+"-Thigh",() =>
                Capsule(half,shape.leg*1.07f,shape.leg)),Vector3.zero);
            Part(bones[n+1],"Shin",shape.skin,Shared(shape.name+"-Shin",() =>
                Capsule(half-.02f,shape.leg,shape.leg*.91f)),Vector3.down*(rig.slim ? 0 : .024f),
                new Vector3(1,rig.slim ? 1 : .94f,1));
            var sole = Shared("Foot",() => Sculpt((-.10f,0),(-.10f,.76f),(-.094f,.9f),(-.08f,.976f),
                (-.054f,1),(-.023f,.992f),(.012f,.946f),(.05f,.854f),(.08f,.724f),(.108f,.54f),
                (.127f,.308f),(.135f,0)));
            Part(bones[n+2],"Foot",shape.skin,sole,new Vector3(.07f,0,z*.015f),
                new Vector3(rig.slim ? .225f : .262f,1,rig.slim ? .169f : .228f),Quaternion.Euler(0,-z*9,0));
        }
    }
}
