using System;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SCF
{
    // Stamp the temporary player scene only. Leave hand-edited scene and prefab YAML untouched.
    public sealed class ContentStamp : IProcessSceneWithReport
    {
        public int callbackOrder => 0;
        public void OnProcessScene(Scene scene,BuildReport report)
        {
            if (report==null || scene.path!=DemoSetup.ScenePath) return;
            var game=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<DemoGame>(true)).Single();
            var stamp=AssetDatabase.GetAssetDependencyHash(DemoSetup.ScenePath).ToString();
            game.contentVersion="ring-"+stamp;
            DemoVersion.Content=game.contentVersion;
        }
    }

    public sealed class DepotGuard : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 10;
        public static void Check(bool test,uint appId,string target)
        {
            if (test && appId!=480) throw new BuildFailedException("Das private Testprofil erwartet App-ID 480.");
            if (!test && (appId==0 || appId==480 || File.Exists(Path.Combine(target,"steam_appid.txt"))))
                throw new BuildFailedException("Depotexport gesperrt. Eigene App-ID setzen und Testdatei entfernen. Für die Demo Build Private Windows Friend Test verwenden.");
        }
        void Validate(BuildReport report)
        {
            if (report.summary.platform==BuildTarget.StandaloneWindows64)
                Check(FriendTestBuild.Private,DemoVersion.AppId,Path.GetDirectoryName(report.summary.outputPath));
        }
        public void OnPreprocessBuild(BuildReport report) => Validate(report);
        public void OnPostprocessBuild(BuildReport report) => Validate(report);
    }

    public static class FriendTestBuild
    {
        public static bool Private { get; private set; }
        const string Exe="SideChairFighters.exe";
        const string Data="SideChairFighters_Data";
        [Serializable] sealed class Info
        {
            public string build=DemoVersion.Build, unity=Application.unityVersion, platform="Win64 Mono";
            public string content=DemoVersion.Content, steamworks="2025.165.0", model=VoiceFiles.Model, englishModel=VoiceFiles.EnglishModel;
            public int protocol=DemoVersion.Protocol;
            public uint privateAppId=DemoVersion.AppId;
        }
        public static string Repository()
        {
            // Project normally sits directly under the checkout. The isolated CI copy sits under Build.
            var dir=new DirectoryInfo(Application.dataPath).Parent.Parent;
            if (dir.Name=="Build" && !Directory.Exists(Path.Combine(dir.FullName,"Tools"))) dir=dir.Parent;
            if (!File.Exists(Path.Combine(dir.FullName,"Tools","FriendTest","LIESMICH.txt")))
                throw new BuildFailedException("Tools/FriendTest/LIESMICH.txt fehlt im Checkout.");
            return dir.FullName;
        }

        [MenuItem("Side Chair Fighters/Build Private Windows Friend Test")]
        public static void Build()
        {
            DemoSetup.Run();
            string root=Repository(), dest=Path.Combine(root,"Build","FriendTest");
            string stage=Path.Combine(root,"Build","Players",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(stage); Directory.CreateDirectory(dest);
            DepotGuard.Check(true,DemoVersion.AppId,stage);
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone)!=ScriptingImplementation.Mono2x)
                throw new BuildFailedException("Win64-Mono-Backend auswählen.");
            string player=Path.Combine(stage,Exe);
            DemoVersion.Content="ring-"+AssetDatabase.GetAssetDependencyHash(DemoSetup.ScenePath);
            var target=NamedBuildTarget.Standalone;
            var arguments=PlayerSettings.GetAdditionalCompilerArguments(target);
            string projectPath=Directory.GetParent(Application.dataPath).FullName;
            string map="/pathmap:\""+projectPath+"=./\"";
            Private=true;
            try
            {
                // Keep editor breakpoints intact. Only player symbols should use relative paths.
                PlayerSettings.SetAdditionalCompilerArguments(target,arguments.Concat(new[]{map}).ToArray());
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes=new[]{DemoSetup.ScenePath}, locationPathName=player,
                    target=BuildTarget.StandaloneWindows64, options=BuildOptions.CompressWithLz4
                });
                if (report.summary.result!=BuildResult.Succeeded || report.summary.totalErrors>0 ||
                    ShaderUtil.ShaderHasError(Shader.Find("Side Chair Fighters/Gym")))
                    throw new BuildFailedException("Windows-Player fehlgeschlagen. Unity-Log prüfen.");
            }
            finally
            {
                Private=false;
                PlayerSettings.SetAdditionalCompilerArguments(target,arguments);
            }
            var tools=Path.Combine(root,"Tools","FriendTest");
            File.Copy(Path.Combine(tools,"LIESMICH.txt"),Path.Combine(stage,"LIESMICH.txt"));
            File.Copy(Path.Combine(tools,"Steam-NOTICE.txt"),Path.Combine(stage,"Steam-NOTICE.txt"));
            File.Copy("Packages/com.rlabrecque.steamworks.net/LICENSE.md",Path.Combine(stage,"Steamworks.NET-LICENSE.md"));
            File.WriteAllText(Path.Combine(stage,"steam_appid.txt"),"480\n",Encoding.ASCII);
            File.WriteAllText(Path.Combine(stage,"build-info.json"),JsonUtility.ToJson(new Info(),true));
            CheckPlayer(stage);
            string zip=Path.Combine(dest,"SideChairFighters-FriendTest-"+DemoVersion.Build+"-Win64.zip");
            var temp=stage+".zip";
            using (var file=ZipFile.Open(temp,ZipArchiveMode.Create))
            {
                foreach (string path in Directory.EnumerateFiles(stage,"*",SearchOption.AllDirectories))
                {
                    string rel=path.Substring(stage.Length+1).Replace('\\','/');
                    if (rel.Contains("_DoNotShip") || rel.Contains("_BackUpThisFolder") || rel.EndsWith(".pdb") ||
                        rel.Contains("BurstDebugInformation") || rel.Contains("BurstDebugInfo")) continue;
                    file.CreateEntryFromFile(path,rel,System.IO.Compression.CompressionLevel.Optimal);
                }
            }
            var extracted=Path.Combine(root,"Build","ZIP Test "+Guid.NewGuid().ToString("N"));
            ZipFile.ExtractToDirectory(temp,extracted);
            CheckPlayer(extracted);
            if (File.Exists(zip)) File.Move(zip,Path.Combine(stage,"previous.zip"));
            File.Move(temp,zip);
            using var sha=SHA256.Create();
            using var reader=File.OpenRead(zip);
            string checksum=BitConverter.ToString(sha.ComputeHash(reader)).Replace("-","").ToLowerInvariant();
            File.WriteAllText(zip+".sha256",checksum+"  "+Path.GetFileName(zip)+"\n");
            Debug.Log("SCF ZIP OK "+zip+" SHA256 "+checksum+" EXTRACT "+extracted);
        }
        static void CheckPlayer(string folder)
        {
            foreach (var f in new[]{Exe,"UnityPlayer.dll",Data+"/data.unity3d",
                Data+"/Managed/SCF.dll",Data+"/Managed/com.rlabrecque.steamworks.net.dll",
                "MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll","Steamworks.NET-LICENSE.md",
                "Steam-NOTICE.txt","LIESMICH.txt","steam_appid.txt","build-info.json"})
            {
                var file=new FileInfo(Path.Combine(folder,f));
                if (!file.Exists || file.Length==0) throw new BuildFailedException("Pflichtdatei fehlt: "+f);
            }
            if (Directory.GetFiles(folder,"steam_api64.dll",SearchOption.AllDirectories).Length!=1)
                throw new BuildFailedException("Genau eine steam_api64.dll ist erforderlich.");
            if (File.ReadAllText(Path.Combine(folder,"steam_appid.txt")).Trim()!="480" ||
                JsonUtility.FromJson<Info>(File.ReadAllText(Path.Combine(folder,"build-info.json"))).build!=DemoVersion.Build)
                throw new BuildFailedException("Test-ID oder Build-Kennung stimmt nicht.");
            string prefix=Directory.GetParent(Application.dataPath).FullName;
            foreach (var dll in new[] {"SCF.dll","Assembly-CSharp.dll"})
            {
                string path=Path.Combine(folder,Data,"Managed",dll);
                if (!File.Exists(path)) continue;
                string metadata=Encoding.UTF8.GetString(File.ReadAllBytes(path)).Replace('/','\\');
                if (metadata.IndexOf(prefix.Replace('/','\\'),StringComparison.OrdinalIgnoreCase)>=0)
                    throw new BuildFailedException("Absoluter Projektpfad in "+dll+". Compilerargument PathMap prüfen.");
            }
            VoiceFiles.Validate(Path.Combine(folder,Data,"StreamingAssets"));
        }
    }
}
