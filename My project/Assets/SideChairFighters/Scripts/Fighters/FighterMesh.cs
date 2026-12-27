using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SCF
{
    // Prefabs reference these meshes by GUID. Tests and unbound runtime models share the same recipes.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    static class FighterMesh
    {
        static readonly Dictionary<string,Mesh> Runtime = new Dictionary<string,Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ClearCache() => Runtime.Clear();

        public static Mesh Shared(string key, Func<Mesh> create)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                const string folder = "Assets/SideChairFighters/Models";
                if (!AssetDatabase.IsValidFolder(folder))
                    AssetDatabase.CreateFolder("Assets/SideChairFighters","Models");
                string path = folder + "/" + key + ".asset";
                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (existing) return existing;
                var asset = create();
                asset.name = key;
                AssetDatabase.CreateAsset(asset,path);
                return asset;
            }
#endif
            if (!Runtime.TryGetValue(key,out var mesh) || !mesh)
            {
                Runtime[key] = mesh = create();
                mesh.name = key;
            }
            return mesh;
        }

        // Rows follow the silhouette bottom to top. Columns wind from +X towards +Z.
        public static Mesh Surface(int rows, int sides, Func<int,float,Vector3> vertex, bool wrap = true)
        {
            int stride = wrap ? sides : sides+1;
            var points = new List<Vector3>(rows*stride);
            var welded = new Dictionary<Vector3,int>();
            var indices = new List<int>((rows-1)*sides*6);
            var current = new int[stride];
            var previous = new int[stride];
            void Triangle(int a, int b, int c)
            {
                if (a==b || b==c || a==c) return;
                indices.Add(a);
                indices.Add(b);
                indices.Add(c);
            }
            for (int i=0;i<rows;i++)
            {
                for (int j=0;j<stride;j++)
                {
                    // Pole and equator vertices are shared so normals stay continuous.
                    Vector3 point = vertex(i,(float)j/sides);
                    if (!welded.TryGetValue(point,out current[j]))
                    {
                        welded[point] = current[j] = points.Count;
                        points.Add(point);
                    }
                }
                if (i>0)
                    for (int j=0;j<sides;j++)
                    {
                        int k = (j+1)%stride;
                        Triangle(previous[j],current[j],previous[k]);
                        Triangle(previous[k],current[j],current[k]);
                    }
                (current,previous) = (previous,current);
            }
            var mesh = new Mesh();
            mesh.SetVertices(points);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            return mesh;
        }

        public static Vector3 Ring(float turn, float y, float depth, float width)
        {
            float angle = 2*Mathf.PI*turn;
            return new Vector3(depth*Mathf.Cos(angle),y,width*Mathf.Sin(angle));
        }

        public static Mesh Sculpt(params (float height,float radius)[] rings)
        {
            return Surface(rings.Length,28,(i,turn) => Ring(turn,rings[i].height,rings[i].radius,rings[i].radius));
        }

        public static Mesh Capsule(float half, float startRadius, float endRadius)
        {
            const int steps = 7;
            return Surface(2*steps+2,28,(i,turn) =>
            {
                bool bottom = i<=steps;
                float angle = (i-(bottom?steps:steps+1))*(.5f*Mathf.PI/steps);
                float r = bottom ? startRadius : endRadius;
                float y = (bottom?-half:half) + r*Mathf.Sin(angle);
                float radius = Mathf.Max(0,r*Mathf.Cos(angle));
                return Ring(turn,y,radius,radius);
            });
        }

        public static Mesh Round => Shared("Round",() => Capsule(0,1,1));
        public static Mesh Wrap => Shared("Wrap",() => Sculpt(
            (-1,.88f),(-.98f,.96f),(-.85f,.992f),(-.6f,1),(0,1.008f),
            (.6f,1),(.85f,.992f),(.98f,.96f),(1,.88f)));
    }
}
