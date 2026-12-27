using UnityEngine;
using static SCF.FighterMesh;

namespace SCF
{
    // Dimensions are metres in the neutral +X-facing pose. Face details sample the very same
    // surface as the skinned torso. The head and belly have no visible neck joint.
    sealed class FighterSilhouette
    {
        public readonly string name;
        public readonly Color skin, cloth;
        public readonly float arm, leg, hand, top, eyes, waist, depth, width;
        readonly float crown, roundness;
        readonly int profile;

        public FighterSilhouette(int profile)
        {
            this.profile = profile;
            if (profile == 1)
            {
                name = "Flo";
                skin = new Color32(255,201,57,255);
                cloth = new Color32(54,65,112,255);
                arm = .106f; leg = .11f; hand = .90f;
                top = 2.52f; eyes = 2.161f; crown = 2.136f; waist = 1.055f;
                depth = .328f; width = .357f; roundness = .965f;
            }
            else if (profile == 2)
            {
                name = "Toni";
                skin = new Color32(111,219,173,255);
                cloth = new Color32(177,134,188,255);
                arm = .146f; leg = .155f; hand = 1;
                top = 2.34f; eyes = 1.805f; crown = 1.626f; waist = .955f;
                depth = .48f; width = .588f; roundness = 1.043f;
            }
            else
            {
                name = "Bruno";
                skin = new Color32(255,101,93,255);
                cloth = new Color32(152,36,52,255);
                arm = .15f; leg = .157f; hand = 1.015f;
                top = 2.34f; eyes = 1.927f; crown = 1.635f; waist = .955f;
                depth = .51f; width = .582f; roundness = .958f;
            }
        }

        float Radius(float y)
        {
            if (y >= crown)
            {
                float v = Mathf.InverseLerp(crown,top,y);
                return roundness * Mathf.Sqrt(1-v*v);
            }
            float belly = waist + .224f;
            if (y < belly)
            {
                float v = (belly-y)/.224f;
                return 1.028f - .046f*v*v;
            }
            float t = Mathf.InverseLerp(belly,crown,y);
            return Mathf.SmoothStep(1.028f,roundness,t);
        }

        public Vector3 Face(float y, float z, float offset = 0)
        {
            float r = Radius(y);
            float x = depth * Mathf.Sqrt(Mathf.Max(0,r*r - z*z/(width*width)));
            return new Vector3(x+offset,y,z);
        }

        public float EarWidth(float y) => width * Radius(y) + .027f;

        public Mesh Body(Transform[] bones)
        {
            const int lower = 18, dome = 24;
            var mesh = Surface(lower+dome+1,56,(i,turn) =>
            {
                float y = i<lower ? Mathf.Lerp(waist-.118f,crown,(float)i/lower)
                    : Mathf.Lerp(crown,top,Mathf.Sin((i-lower)*Mathf.PI/(2*dome)));
                float r = Radius(y);
                return Ring(turn,y,r*depth,r*width);
            });
            var points = mesh.vertices;
            var weights = new BoneWeight[points.Length];
            for (int i=0;i<points.Length;i++)
            {
                float y = points[i].y;
                bool upper = y > waist+.35f;
                int a = upper ? 1 : 0;
                float mix = upper ? Mathf.InverseLerp(waist+.35f,eyes-.133f,y)
                                  : Mathf.InverseLerp(waist+.055f,waist+.342f,y);
                float b = Mathf.SmoothStep(0,1,mix);
                weights[i] = new BoneWeight
                {
                    boneIndex0 = b>.5f ? a+1 : a, boneIndex1 = b>.5f ? a : a+1,
                    weight0 = Mathf.Max(b,1-b), weight1 = Mathf.Min(b,1-b)
                };
            }
            mesh.bindposes = new[] { bones[0].worldToLocalMatrix,bones[1].worldToLocalMatrix,bones[2].worldToLocalMatrix };
            mesh.boneWeights = weights;
            return mesh;
        }

        // Two soft rows of elastic with shallow pleats. The inside lips disappear into the cloth.
        public Mesh Waistband()
        {
            (float y,float size)[] edge = {
                (-.06f,.93f),(-.059f,.987f),(-.05f,1.005f),(-.018f,1.012f),(-.004f,1.01f),
                (0,1.005f),(.008f,1.017f),(.046f,1.028f),(.055f,1.024f),(.059f,.984f)
            };
            int ribs = profile == 1 ? 36 : 52;
            return Surface(edge.Length,4*ribs,(i,turn) =>
            {
                float r = edge[i].size + .006f*Mathf.Cos(2*Mathf.PI*ribs*turn);
                return Ring(turn,edge[i].y,r*depth,r*width);
            });
        }

        static readonly (float y,float width,float depth)[] Cut = {
            (-.36f,0,0),(-.359f,.29f,.22f),(-.35f,.48f,.415f),
            (-.318f,.76f,.58f),(-.292f,.91f,.65f),(-.274f,.96f,.71f),
            (-.254f,.972f,.765f),(-.20f,.954f,.86f),(-.146f,.95f,.922f),
            (-.094f,.965f,.96f),(-.04f,.977f,.968f),(-.02f,.956f,.94f)
        };

        // Shorts and contrast side stripes share the same curved hem.
        public Mesh Shorts(int stripe)
        {
            int bottom = stripe>0 ? 2 : 0;
            return Surface(Cut.Length-bottom,stripe>0?5:80,(i,turn) =>
            {
                i += bottom;
                if (stripe>0) turn = .115f + .034f*(stripe-1) + turn*.018f;
                float offset = stripe>0 ? .004f : 0;
                Vector3 p = Ring(turn,Cut[i].y,Cut[i].depth*depth+offset,Cut[i].width*width+offset);
                float legCurve = Mathf.Sin(2*Mathf.PI*turn);
                p.y -= .044f*legCurve*legCurve*Mathf.InverseLerp(-.17f,-.35f,p.y)*Mathf.Clamp01(i*.5f);
                return p;
            },stripe==0);
        }

        public Mesh Headband()
        {
            (float y,float lip)[] edges = {
                (-.064f,-.02f),(-.068f,.007f),(-.065f,.018f),(-.055f,.025f),
                (-.03f,.027f),(0,.028f),(.03f,.027f),(.055f,.025f),(.063f,.02f),
                (.067f,.01f),(.062f,-.02f)
            };
            return Surface(edges.Length,72,(i,turn) =>
            {
                float y = 1.944f + .116f*Mathf.Cos(turn*2*Mathf.PI) + edges[i].y;
                float r = Radius(y);
                return Ring(turn,y,depth*r+edges[i].lip,width*r+edges[i].lip);
            });
        }

        public Mesh Patch(int tilt)
        {
            // Rounded strips conform to the forehead and overlap in the middle.
            return Surface(19,20,(i,turn) =>
            {
                float length = (i-9)/9f;
                float round = Mathf.Clamp01((Mathf.Abs(length)-.77f)/.23f);
                float cap = Mathf.Sqrt(1-round*round);
                float across = Mathf.Cos(turn*2*Mathf.PI)*.035f*cap;
                float height = Mathf.Sin(turn*2*Mathf.PI)*.012f*cap;
                float y = 2.108f + length*.076f - tilt*across*.706f;
                float z = .17f + length*.093f*tilt + across*.706f;
                return Face(y,z,.016f+tilt*.007f-height);
            });
        }
    }
}
