using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

namespace SCF
{
    internal sealed class RingBuilder
    {
        const string Materials="Assets/SideChairFighters/Materials/";
        const string Ink="302437", Cream="FFF0D7", Red="DE3847", Blue="425AC6", Brass="FFB64E";
        readonly List<Renderer> ropes=new List<Renderer>();
        readonly Transform root;
        readonly Arena arena;
        readonly Dictionary<string,Material> palette=new Dictionary<string,Material>();
        Transform group;

        static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var c); return c; }

        public static Arena Create(Transform parent)
        {
            var builder=new RingBuilder(parent);
            builder.Platform();
            builder.Gym();
            builder.LightRig();
            return builder.arena;
        }

        RingBuilder(Transform parent)
        {
            root=new GameObject("Ring").transform;
            root.SetParent(parent,false);
            arena=root.gameObject.AddComponent<Arena>();
        }
        void Group(string label,float yaw=0)
        {
            group=new GameObject(label).transform;
            group.SetParent(root,false);
            group.localRotation=Quaternion.Euler(0,yaw,0);
        }

        Material Surface(string color,bool mat=false)
        {
            string key=mat ? "Canvas" : "Rope-"+color;
            if (palette.TryGetValue(key,out var item)) return item;
            string file=Materials+key+".mat";
            item=AssetDatabase.LoadAssetAtPath<Material>(file);
            if (!item)
            {
                item=new Material(Shader.Find("Side Chair Fighters/Gym"));
                item.SetColor("_BaseColor",Hex(color));
                if (mat)
                {
                    item.EnableKeyword("_CANVAS");
                    item.SetFloat("_IsCanvas",1);
                }
                else
                {
                    item.SetFloat("_ZWrite",0);
                    item.renderQueue=(int)RenderQueue.Transparent;
                    item.SetOverrideTag("RenderType","Transparent");
                }
                AssetDatabase.CreateAsset(item,file);
            }
            return palette[key]=item;
        }

        Renderer Part(string name,Vector3 position,Vector3 size,string color,
            PrimitiveType shape=PrimitiveType.Cube,bool fence=false)
        {
            var go=GameObject.CreatePrimitive(shape);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name=name;
            go.transform.SetParent(group,false);
            go.transform.localPosition=position;
            go.transform.localScale=size;
            var renderer=go.GetComponent<Renderer>();
            if (fence)
            {
                renderer.sharedMaterial=Surface(color);
                ropes.Add(renderer);
            }
            else
            {
                if (!palette.TryGetValue(color,out var mat))
                    palette[color]=mat=DemoArt.Material(Hex(color));
                renderer.sharedMaterial=mat;
            }
            return renderer;
        }

        void Barrier(string label,Vector3 position,Vector3 size)
        {
            var go=new GameObject(label);
            go.transform.SetParent(group,false);
            go.transform.localPosition=position;
            go.AddComponent<BoxCollider>().size=size;
        }

        // Rounded rectangular turnbuckle. Face strips share normals around the bevel.
        static Mesh Cushion()
        {
            const string file=Materials+"CornerPad.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);
            if (mesh) return mesh;
            var vertices=new List<Vector3>();
            var normals=new List<Vector3>();
            var triangles=new List<int>();
            const int count=10;
            for (int face=0;face<6;face++)
            {
                Vector3 n=face<2 ? Vector3.up : face<4 ? Vector3.forward : Vector3.right;
                if (face%2==1) n=-n;
                Vector3 u=face<2 ? Vector3.forward : Vector3.up, v=Vector3.Cross(n,u);
                var core=new Vector3(.144f,.768f,.102f);
                for (int y=0;y<count;y++)
                for (int x=0;x<count;x++)
                {
                    float T(int s) => s<5 ? -1+s*.25f : (s-5)*.25f;
                    Vector3 normal=(n+u*T(x)+v*T(y)).normalized;
                    Vector3 inner=n+u*(x<5 ? -1 : 1)+v*(y<5 ? -1 : 1);
                    int k=vertices.Count;
                    vertices.Add(Vector3.Scale(inner,core)+normal*.089f);
                    normals.Add(normal);
                    if (x==0 || y==0) continue;
                    triangles.AddRange(new[]{k-count-1,k-count,k,k-count-1,k,k-1});
                }
            }
            mesh=new Mesh { name="Corner pad" };
            mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetTriangles(triangles,0);
            AssetDatabase.CreateAsset(mesh,file);
            return mesh;
        }

        void Platform()
        {
            Group("Platform");
            Part("Apron",new Vector3(0,-.52f,0),new Vector3(8.82f,.92f,8.82f),"303361");
            arena.canvas=Part("Canvas",new Vector3(0,-.088f,0),new Vector3(8.72f,.176f,8.72f),"7699D0");
            arena.canvas.sharedMaterial=Surface("7699D0",true);
            Barrier("Ring floor",new Vector3(0,-.16f,0),new Vector3(8.72f,.32f,8.72f));
            var pad=Cushion();
            for (int side=0;side<4;side++)
            {
                Group("Ringside "+(side+1),90*side);
                Barrier("Rope stop",new Vector3(0,1.8f,4.2f),new Vector3(8.8f,4,.4f));
                Part("Piping",new Vector3(0,-.23f,4.416f),new Vector3(8.82f,.065f,.025f),Cream);
                Part("Trim",new Vector3(0,-.86f,4.416f),new Vector3(8.84f,.14f,.03f),side%2==0?Red:Blue);
                Part("Post",new Vector3(4.17f,.86f,4.17f),new Vector3(.24f,.94f,.24f),Ink,PrimitiveType.Cylinder,true);
                var corner=Part("Corner cushion",new Vector3(4,.91f,4),Vector3.one,Red,PrimitiveType.Cube,true);
                corner.GetComponent<MeshFilter>().sharedMesh=pad;
                corner.transform.localRotation=Quaternion.Euler(0,45,0);
                for (int row=0;row<3;row++)
                {
                    float y=.43f+row*.54f;
                    string color=row==0 ? Blue : row==1 ? Cream : Red;
                    Part("Rope",new Vector3(0,y,4.035f),new Vector3(.092f,4.08f,.092f),color,
                        PrimitiveType.Cylinder,true).transform.Rotate(0,0,90);
                    for (int sign=-1;sign<=1;sign+=2)
                        Part("Tape",new Vector3(sign*3.59f,y,4.035f),new Vector3(.105f,.068f,.105f),Cream,
                            PrimitiveType.Cylinder,true).transform.Rotate(0,0,90);
                }
            }
            arena.paddingAndRopes=ropes.ToArray();
        }

        void Gym()
        {
            Group("Gym floor");
            string[] wood={"845348","945E4B","7F5048","89584A"};
            var random=new System.Random(87);
            for (int z=-20;z<=20;z++)
                Part("Oak",new Vector3(0,-1.05f,z*.57f),new Vector3(30,.15f,.561f),wood[random.Next(4)]);
            Part("Underfloor",new Vector3(0,-1.2f,0),new Vector3(50,.22f,50),Ink);
            string[] fans={"362839","412D42","513945","342A40","62434C","523945","3C2E3D"};
            for (int side=0;side<2;side++)
            {
                Group("Stands "+(side+1),90*side);
                Part("Wall",new Vector3(0,3,9.3f),new Vector3(22,12,.3f),"503643");
                for (int row=0;row<4;row++)
                {
                    float y=-.37f+row*.54f, z=5.96f+row*.78f;
                    Part("Bench",new Vector3(0,y-.67f,z),new Vector3(12,.6f,.87f),Ink);
                    for (int i=-8;i<=8;i++)
                    {
                        float x=i*.67f+row%2*.28f;
                        float bob=(float)random.NextDouble()*.24f;
                        string c=fans[random.Next(fans.Length)];
                        Part("Fan",new Vector3(x,y+bob,z),new Vector3(.68f,.89f,.55f),c,PrimitiveType.Sphere);
                        Part("Head",new Vector3(x,y+bob+.49f,z),new Vector3(.48f,.56f,.48f),c,PrimitiveType.Sphere);
                        if ((i+row*2)%7==0)
                            Part("Glow",new Vector3(x+.26f,y+.72f,z-.12f),Vector3.one*.124f,"FFD78E",PrimitiveType.Sphere);
                    }
                }
                for (int sign=-1;sign<=1;sign+=2)
                {
                    Part("Plaster",new Vector3(sign*7.7f,2.4f,7.77f),new Vector3(3.35f,7,.35f),"AD7970");
                    Part("Beam",new Vector3(sign*5.96f,2.4f,7.56f),new Vector3(.28f,7,.44f),Ink);
                    Part("Kickboard",new Vector3(sign*7.46f,-.2f,7.46f),new Vector3(3.23f,1.67f,.14f),wood[0]);
                }
                Part("Truss",new Vector3(0,4.45f,7.33f),new Vector3(18,.22f,.33f),Ink);
                for (int i=-5;i<=5;i++)
                {
                    float y=3.97f-.52f*Mathf.Cos(i*.51f);
                    Part("Cord",new Vector3(i,y,7.2f),new Vector3(1.05f,.029f,.029f),Ink).transform.Rotate(0,0,15*Mathf.Sin(i*.51f));
                    Part("Bulb",new Vector3(i,y-.11f,7.2f),Vector3.one*.18f,"FFE0A6",PrimitiveType.Sphere);
                }
                Bag(-6.84f);
                Trophy(6.78f);
            }
        }

        void Bag(float x)
        {
            Part("Chain",new Vector3(x,3.55f,6.45f),new Vector3(.045f,1.7f,.045f),Ink);
            Part("Bracket",new Vector3(x,4.42f,6.96f),new Vector3(.15f,.15f,1.45f),Ink);
            Part("Sandbag",new Vector3(x,1.44f,6.45f),new Vector3(.83f,1.2f,.83f),"AF3441",PrimitiveType.Capsule);
            Part("Leather",new Vector3(x,1.52f,6.45f),new Vector3(.85f,.36f,.85f),Ink,PrimitiveType.Cylinder);
        }
        void Trophy(float x)
        {
            for (int i=0;i<2;i++)
            {
                Part("Shelf",new Vector3(x,1.34f+i*.65f,7.2f),new Vector3(1.6f,.1f,.77f),"744232");
                Part("Towel",new Vector3(x,1.51f+i*.2f,7.15f),new Vector3(.86f,.18f,.51f),Cream);
                Part("Handle",new Vector3(x+.56f*i-.28f,2.6f,7.16f),new Vector3(.21f,.27f,.10f),Brass,PrimitiveType.Sphere);
            }
            Part("Trophy base",new Vector3(x,2.12f,7.16f),new Vector3(.43f,.08f,.43f),Ink,PrimitiveType.Cylinder);
            Part("Trophy stem",new Vector3(x,2.26f,7.16f),new Vector3(.12f,.15f,.12f),Brass,PrimitiveType.Cylinder);
            Part("Cup",new Vector3(x,2.54f,7.16f),new Vector3(.53f,.48f,.53f),Brass,PrimitiveType.Sphere);
            Part("Cup rim",new Vector3(x,2.67f,7.16f),new Vector3(.57f,.083f,.57f),Brass,PrimitiveType.Cylinder);
        }
        void LightRig()
        {
            Group("Lights");
            var cam=new GameObject("Ringside",typeof(Camera),typeof(AudioListener));
            cam.transform.SetParent(root,false); cam.tag="MainCamera";
            var quality=cam.AddComponent<UniversalAdditionalCameraData>();
            quality.renderPostProcessing=true;
            quality.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            quality.antialiasingQuality=AntialiasingQuality.High;
            arena.view=cam.GetComponent<Camera>();
            arena.view.fieldOfView=arena.fieldOfView;
            arena.view.clearFlags=CameraClearFlags.SolidColor;
            arena.view.backgroundColor=Hex(Ink);
            cam.transform.SetPositionAndRotation(new Vector3(-2.5f,4.43f,-5.7f),Quaternion.Euler(arena.pitch,arena.yaw,0));
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=Hex("E6E0E2");
            RenderSettings.ambientEquatorColor=Hex("A69BB2");
            RenderSettings.ambientGroundColor=Hex("987A86");
            var light=new GameObject("Softbox",typeof(Light)).GetComponent<Light>();
            light.transform.SetParent(group,false); light.type=LightType.Directional;
            light.transform.rotation=Quaternion.Euler(52,36,0);
            light.color=Hex("FFE8CC"); light.intensity=1.86f;
            light.shadows=LightShadows.Soft; light.shadowStrength=.64f;
            RenderSettings.sun=light;
            for (int sign=-1;sign<=1;sign+=2)
            {
                var rim=new GameObject("Warm overhead",typeof(Light)).GetComponent<Light>();
                rim.transform.SetParent(group,false); rim.type=LightType.Point;
                rim.transform.position=new Vector3(3.3f*sign,4.6f,2.2f);
                rim.range=8; rim.intensity=19; rim.color=Hex("FFBE82");
            }
        }
    }
}
