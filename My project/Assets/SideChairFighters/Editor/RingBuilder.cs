using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace SCF
{
    internal static class RingBuilder
    {
        static readonly Color Ink=Hex("17243E"), Ice=Hex("E6F4FC"), Mint=Hex("75E3DA"), Red=Hex("EE343F"), Blue=Hex("1357EF");
        static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var c); return c; }

        public static Arena Create(Transform parent)
        {
            GameObject root=new GameObject("Ring");
            root.transform.SetParent(parent,false);
            var arena=root.AddComponent<Arena>();
            Transform Part(string name,Vector3 position,Vector3 size,Color c,bool solid=false,PrimitiveType shape=PrimitiveType.Cube)
            {
                var go=GameObject.CreatePrimitive(shape); go.name=name;
                if (!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
                go.transform.SetParent(root.transform,false);
                go.transform.position=position; go.transform.localScale=size;
                go.GetComponent<Renderer>().sharedMaterial=DemoArt.Material(c);
                return go.transform;
            }
            void Barrier(string label,Vector3 position,Vector3 size)
            {
                var go=new GameObject(label);
                go.transform.SetParent(root.transform,false);
                go.transform.position=position;
                go.AddComponent<BoxCollider>().size=size;
            }
            Part("Canvas",new Vector3(0,-.17f,0),new Vector3(8.7f,.34f,4.7f),Hex("70A9BF"),true);
            Part("Apron",new Vector3(0,-.58f,0),new Vector3(8.75f,.93f,4.78f),Ink);
            Part("Ribbon",new Vector3(0,-.22f,-2.4f),new Vector3(8.75f,.05f,.02f),Mint);
            Part("Center",Vector3.zero,new Vector3(2.85f,.001f,2.85f),Ice,false,PrimitiveType.Cylinder);
            Part("Center field",Vector3.zero,new Vector3(2.74f,.002f,2.74f),Hex("5894B3"),false,PrimitiveType.Cylinder);
            for (int i=-1;i<=1;i++)
                Part("Mark",new Vector3(i*.31f,.004f,0),new Vector3(.21f,.001f,1.3f-.4f*Mathf.Abs(i)),Mint).Rotate(0,-22,0);
            for (int s=-1;s<=1;s+=2)
            {
                var side=s<0 ? Red : Blue;
                Barrier("Rope stop",new Vector3(s*4.2f,1.8f,0),new Vector3(.4f,4,5));
                Barrier("Lane",new Vector3(0,1.8f,s*1.35f),new Vector3(9,4,.35f));
                Part("Post",new Vector3(s*4.08f,1,1.92f),new Vector3(.25f,2.05f,.25f),Ink);
                Part("Corner",new Vector3(s*4,1.11f,1.89f),new Vector3(.44f,1.67f,.42f),side);
                Part("Towel",new Vector3(s*4,1.2f,1.89f),new Vector3(.46f,.28f,.44f),Ice);
                Part("Edge",new Vector3(s*3.93f,.007f,0),new Vector3(.32f,.012f,4.66f),side);
                for (int i=0;i<3;i++)
                {
                    float y=.51f+i*.53f;
                    var rope=i==1 ? Ink : Ice;
                    Part("Rope",new Vector3(s*1.89f,y,1.9f),new Vector3(3.79f,.049f,.052f),rope);
                    Part("Side rope",new Vector3(s*4.05f,y,1.08f),new Vector3(.065f,.069f,1.58f),side);
                    Part("Binding",new Vector3(s*2.7f,y,1.9f),new Vector3(.15f,.065f,.065f),side);
                }
            }
            Part("Backdrop",new Vector3(0,2.5f,7),new Vector3(36,15,.3f),Hex("101B35"));
            var rng=new System.Random(87);
            Color[] palette={Hex("2A4360"),Hex("385579"),Hex("343555"),Hex("1F2846"),Hex("263858")};
            for (int row=0;row<5;row++)
            {
                float y=.15f+row*.58f, z=3.1f+row*.65f;
                Part("Gallery",new Vector3(0,y-.48f,z),new Vector3(25,.65f,.7f),Ink);
                for (int i=-15;i<=15;i++)
                {
                    float x=i*.67f+row%2*.34f, bob=(float)rng.NextDouble()*.22f;
                    var c=palette[rng.Next(palette.Length)];
                    Part("Crowd",new Vector3(x,y+bob,z),new Vector3(.68f,.89f,.52f),c,false,PrimitiveType.Sphere);
                    Part("Crowd",new Vector3(x,y+.51f+bob,z),Vector3.one*.46f,c,false,PrimitiveType.Sphere);
                }
            }
            for(int i=-10;i<=10;i++)
            {
                var x=i*.95f;
                Part("Ceiling strip",new Vector3(x,4.6f,5.95f),new Vector3(.77f,.1f,.12f),i%4==0 ? Mint : Ice);
                Part("Spot panel",new Vector3(x,5.4f,5.8f),new Vector3(.16f,1.2f,.15f),Hex("284463")).Rotate(0,0,-18);
            }
            var cam=new GameObject("Ringside",typeof(Camera),typeof(AudioListener));
            cam.transform.SetParent(parent,false); cam.tag="MainCamera";
            arena.view=cam.GetComponent<Camera>();
            arena.view.fieldOfView=33;
            arena.view.clearFlags=CameraClearFlags.SolidColor;
            arena.view.backgroundColor=Ink;
            cam.transform.SetPositionAndRotation(new Vector3(-1.25f,2.2f,-6.5f),Quaternion.Euler(9,0,0));
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.65f,.70f,.85f);
            var light=new GameObject("Key light",typeof(Light)).GetComponent<Light>();
            light.transform.SetParent(parent,false); light.type=LightType.Directional;
            light.transform.rotation=Quaternion.Euler(44,-29,0);
            light.color=Hex("FFF0D7"); light.intensity=2.1f;
            light.shadows=LightShadows.Soft; light.shadowStrength=.6f;
            RenderSettings.sun=light;
            return arena;
        }
    }
}
