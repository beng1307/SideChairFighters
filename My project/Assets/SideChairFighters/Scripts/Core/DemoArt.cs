using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace SCF
{
    public static class DemoArt
    {
        static readonly Dictionary<Color32, Material> Cache = new Dictionary<Color32, Material>();
        public static Material Material(Color color)
        {
            Color32 key = color;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                const string folder = "Assets/SideChairFighters/Materials";
                if (!AssetDatabase.IsValidFolder(folder))
                    AssetDatabase.CreateFolder("Assets/SideChairFighters","Materials");
                var path = folder + "/Ring-" + ColorUtility.ToHtmlStringRGBA(color) + ".mat";
                var old = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (old) return old;
                var asset = Create(color);
                AssetDatabase.CreateAsset(asset,path);
                return asset;
            }
#endif
            if (!Cache.TryGetValue(key,out var mat) || !mat) Cache[key] = mat = Create(color);
            return mat;
        }
        static Material Create(Color color)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            mat.SetFloat("_Smoothness",.27f);
            return mat;
        }
    }
}
