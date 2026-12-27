using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace SCF
{
    public static class DemoSetup
    {
        const string Base="Assets/SideChairFighters/";
        public const string ScenePath=Base+"Scenes/Ring.unity";
        public const string CatalogPath=Base+"Data/Rules/FightCatalog.asset";
        const string LanguagePath=Base+"Data/Languages/de/Commands.txt";

        const string EnglishPath=Base+"Data/Languages/en/Commands.txt";

        [MenuItem("Side Chair Fighters/Play Ring")]
        public static void PlayRing()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!File.Exists(ScenePath)) Run();
            EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
            EditorApplication.EnterPlaymode();
        }

        static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash=path.LastIndexOf('/');
            string parent=path.Substring(0,slash);
            Folder(parent);
            AssetDatabase.CreateFolder(parent,path.Substring(slash+1));
        }

        [MenuItem("Side Chair Fighters/Setup/Validate Demo")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Bitte zuerst den PlayMode beenden.");
            Folder(Base+"Data/Rules"); Folder(Base+"Scenes"); Folder(Base+"Prefabs");
            var data=AssetDatabase.LoadAssetAtPath<FightCatalog>(CatalogPath);
            if (!data)
            {
                if (File.Exists(CatalogPath)) throw new InvalidDataException("Katalog kann nicht gelesen werden.");
                data=ScriptableObject.CreateInstance<FightCatalog>();
                AssetDatabase.CreateAsset(data,CatalogPath);
            }
            if (data.models.Length!=6) throw new InvalidDataException("Katalog braucht sechs Modellplätze.");
            for (int i=0;i<6;i++)
            {
                if (data.models[i]) continue;
                string file=Base+"Prefabs/"+new[]{"Bruno","Flo","Toni"}[i/2]+(i%2==0?"Red":"Blue")+".prefab";
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(file);
                if (!prefab)
                {
                    if (File.Exists(file)) throw new InvalidDataException(file+" ist beschädigt.");
                    var model=FighterRig.CreateModel(i/2,i%2);
                    try { prefab=PrefabUtility.SaveAsPrefabAsset(model,file); }
                    finally { Object.DestroyImmediate(model); }
                }
                data.models[i]=prefab;
                EditorUtility.SetDirty(data);
            }
            var language=AssetDatabase.LoadAssetAtPath<TextAsset>(LanguagePath);
            var english=AssetDatabase.LoadAssetAtPath<TextAsset>(EnglishPath);
            ValidateData(data,language,english);
            var active=SceneManager.GetActiveScene();
            var scene=SceneManager.GetSceneByPath(ScenePath);
            bool alreadyOpen=scene.isLoaded;
            if (alreadyOpen && scene.isDirty)
                throw new InvalidOperationException("Ring hat ungespeicherte Änderungen. Vor dem Prüfen speichern.");
            bool fresh=string.IsNullOrEmpty(active.path) && SceneManager.sceneCount==1;
            if (fresh && active.isDirty)
                throw new InvalidOperationException("Bitte die unbenannte Szene zuerst speichern.");
            if (!alreadyOpen)
                scene=File.Exists(ScenePath) ? EditorSceneManager.OpenScene(ScenePath,fresh?OpenSceneMode.Single:OpenSceneMode.Additive) :
                    EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,fresh?NewSceneMode.Single:NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                var game=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<DemoGame>(true)).SingleOrDefault();
                bool changed=false;
                if (!game) { game=new GameObject("Side Chair Fighters").AddComponent<DemoGame>(); changed=true; }
                if (!game.catalog) { game.catalog=data; changed=true; }
                if (!game.language) { game.language=language; changed=true; }
                if (!game.englishLanguage) { game.englishLanguage=english; changed=true; }
                if (!game.arena)
                {
                    game.arena=game.GetComponentInChildren<Arena>(true) ?? RingBuilder.Create(game.transform);
                    changed=true;
                }
                if (!game.arena.view) throw new InvalidDataException("Ringkamera fehlt.");
                ValidateData(game.catalog,game.language,game.englishLanguage);
                if (changed && !EditorSceneManager.SaveScene(scene,ScenePath))
                    throw new IOException("Ring konnte nicht gespeichert werden.");
            }
            finally
            {
                if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active);
                if (!alreadyOpen && !fresh) EditorSceneManager.CloseScene(scene,true);
            }
            var scenes=EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath).ToList();
            scenes.Insert(0,new EditorBuildSettingsScene(ScenePath,true));
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
            ValidateDependencies();
            Debug.Log("SCF Setup OK · "+DemoVersion.Build);
        }

        public static void ValidateData(FightCatalog data,TextAsset language,TextAsset english)
        {
            data.Validate();
            if (!language || !english) throw new InvalidDataException("Sprachdatei fehlt.");
            var commands=new GermanCommands(language,english);
            if (!new HashSet<string>(commands.MoveIds).SetEquals(data.MoveIds))
                throw new InvalidDataException("Sprachdatei und Move-IDs stimmen nicht überein.");
            if (LayerMask.NameToLayer("SCF Fighter")!=8 || Physics.GetIgnoreLayerCollision(8,0) || Physics.GetIgnoreLayerCollision(8,8))
                throw new InvalidDataException("Layer 8 muss SCF Fighter heißen und mit Default und sich selbst kollidieren.");
            if (!Mathf.Approximately(Time.fixedDeltaTime,.02f)) throw new InvalidDataException("Fixed Timestep muss 0.02 s sein.");
        }
        public static void ValidateDependencies()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))
                throw new InvalidOperationException("Win64 Build Support für "+Application.unityVersion+" fehlt.");
            VoiceFiles.Validate(Application.streamingAssetsPath);
            if (!File.Exists("Packages/com.rlabrecque.steamworks.net/Plugins/steam_api64.dll"))
                throw new FileNotFoundException("Steamworks.NET mit steam_api64.dll fehlt.");
        }
    }
}
