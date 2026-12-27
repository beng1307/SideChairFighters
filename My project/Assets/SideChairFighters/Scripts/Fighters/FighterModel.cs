using UnityEngine;

namespace SCF
{
    // Geometry is local to named points. Swapping the mesh cannot change a hurtbox.
    static class FighterModel
    {
        static readonly Color Ink = new Color(.035f,.04f,.09f);
        static readonly Color Ivory = new Color(1,.93f,.79f);
        static readonly Color Gold = new Color(1,.65f,.06f);

        static void Shape(Transform bone, string name, Color c, Vector3 at, Vector3 size,
            float angle = 0, bool box = false)
        {
            GameObject piece = GameObject.CreatePrimitive(box ? PrimitiveType.Cube : PrimitiveType.Sphere);
            piece.name = name;
            var collider = piece.GetComponent<Collider>();
            collider.enabled = false;
            if (Application.isPlaying) Object.Destroy(collider);
            else Object.DestroyImmediate(collider);
            piece.transform.SetParent(bone,false);
            piece.transform.localPosition = at;
            piece.transform.localRotation = Quaternion.Euler(0,0,angle);
            piece.transform.localScale = size;
            piece.GetComponent<Renderer>().sharedMaterial = DemoArt.Material(c);
        }

        public static GameObject Build(int profile, int side)
        {
            var root = new GameObject(new[] {"Bruno","Flo","Toni"}[profile] + (side == 0 ? " Red" : " Blue"));
            var p = new Transform[15];
            var stance = new Stance();
            stance.Solve(new PoseProfile(),0,1,0,false,0,null,0,0,0);
            for (int n=0;n<15;n++)
            {
                p[n] = new GameObject(((Bone)n).ToString()).transform;
                p[n].SetParent(root.transform,false);
                p[n].SetPositionAndRotation(stance.point[n],stance.rotation[n]);
            }
            var team = side == 0 ? new Color(.94f,.065f,.12f) : new Color(.06f,.34f,1);
            var leather = team * .66f;
            leather.a = 1;
            var skin = new[] {new Color(.92f,.51f,.27f),new Color(.53f,.25f,.14f),new Color(1,.69f,.46f)}[profile];
            var hair = new[] {new Color(.18f,.08f,.055f), Ink, new Color(.88f,.28f,.05f)}[profile];
            float width = new[]{1.12f,.88f,1}[profile];
            Shape(p[0],"Shorts",leather,Vector3.zero,new Vector3(.56f,.44f,.67f));
            Shape(p[0],"Waistband",Ivory,new Vector3(0,.116f,0),new Vector3(.553f,.18f,.686f));
            Shape(p[0],"Buckle",Gold,new Vector3(0,.12f,-.346f),new Vector3(.115f,.096f,.032f),0,true);
            Shape(p[1],"Vest",team,Vector3.zero,new Vector3(.62f,.835f,.79f)*width);
            Shape(p[1],"Collar",leather,new Vector3(0,.22f,0),new Vector3(.53f,.29f,.725f)*width);
            Shape(p[2],"Face",skin,Vector3.zero,new Vector3(.756f,.745f,.76f));
            Shape(p[2],"Nose",skin,new Vector3(.365f,-.06f,0),new Vector3(.185f,.16f,.19f));
            Shape(p[2],"Grin",Ink,new Vector3(.296f,-.177f,0),new Vector3(.10f,.076f,.292f),14);
            Shape(p[2],"Teeth",Ivory,new Vector3(.305f,-.163f,0),new Vector3(.102f,.035f,.242f),14);
            Shape(p[2],"Hair",hair,new Vector3(-.071f,.19f,0),new Vector3(.724f,.451f,.762f),13);
            if (profile == 0)
                Shape(p[2],"Pompadour",hair,new Vector3(.146f,.32f,0),new Vector3(.49f,.273f,.63f),12);
            if (profile == 1)
            {
                Shape(p[2],"High puff",hair,new Vector3(-.25f,.366f,0),Vector3.one*.42f);
                Shape(p[2],"Headband",Gold,new Vector3(0,.165f,0),new Vector3(.835f,.18f,.844f));
            }
            if (profile == 2)
                for(int j=0;j<4;j++) Shape(p[2],"Curls",hair,new Vector3(.21f-j*.154f,.342f,0),new Vector3(.26f,.36f,.25f),24);
            for(int i=0;i<2;i++)
            {
                int z = i*2 - 1;
                Shape(p[2],"Ear",skin,new Vector3(-.075f,-.045f,.35f*z),new Vector3(.154f,.21f,.09f));
                Shape(p[2],"Eye white",Color.white,new Vector3(.307f,.017f,z*.176f),new Vector3(.13f,.181f,.172f));
                Shape(p[2],"Pupil",Ink,new Vector3(.361f,.016f,z*.193f),new Vector3(.072f,.104f,.072f));
                Shape(p[2],"Eyebrow",hair,new Vector3(.291f,.113f,z*.193f),new Vector3(.175f,.052f,.13f),-22,true);
                Shape(p[1],"Lightning",Gold,new Vector3(0,.025f,z*.39f*width),new Vector3(.083f,.26f,.024f),-30,true);
                if (profile == 0)
                    Shape(p[2],"Moustache",hair,new Vector3(.34f,-.123f,z*.101f),new Vector3(.121f,.098f,.244f));
                int arm = 3 + i*3, leg = 9 + i*3;
                Shape(p[arm],"Upper arm",skin,Vector3.zero,new Vector3(.245f*width,.59f,.245f*width));
                Shape(p[arm+1],"Forearm",skin,Vector3.zero,new Vector3(.213f,.544f,.213f));
                Shape(p[arm+1],"Wrist tape",Ivory,new Vector3(0,.044f,0),new Vector3(.252f,.151f,.252f));
                Shape(p[arm+2],"Glove",team,Vector3.zero,new Vector3(.445f,.479f,.422f));
                Shape(p[arm+2],"Thumb",leather,new Vector3(.045f,-.131f,-z*.123f),new Vector3(.231f,.186f,.199f));
                Shape(p[arm+2],"Patch",Ivory,new Vector3(-.045f,.023f,z*.201f),new Vector3(.138f,.091f,.035f),-27);
                Shape(p[leg],"Thigh",leather,Vector3.zero,new Vector3(.286f,.608f,.306f));
                Shape(p[leg+1],"Sock",Ivory,Vector3.zero,new Vector3(.205f,.55f,.201f));
                Shape(p[leg+1],"Stripe",team,new Vector3(0,-.045f,0),new Vector3(.234f,.092f,.223f));
                Shape(p[leg+2],"Boot",team,new Vector3(.07f,.02f,0),new Vector3(.46f,.234f,.246f));
                Shape(p[leg+2],"Sole",Ink,new Vector3(.079f,-.065f,0),new Vector3(.479f,.089f,.247f));
            }
            return root;
        }
    }
}
