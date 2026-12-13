using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.IO.Compression;
using Tehran;

public static class ChaseSetup {
    const string Stage="Assets/Resources/Staged/", Generated="Assets/Generated/", Scene=Generated+"Chase.unity";
    [InitializeOnLoadMethod]
    static void Boot(){
        EditorApplication.delayCall+=()=>{
            if(!Application.isBatchMode&&!EditorApplication.isPlayingOrWillChangePlaymode&&!File.Exists(Scene)
                &&!UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty) Prepare();
        };
    }
    static void Copy(string source,string file){
        string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../..",source));
        if(File.Exists(path))File.Copy(path,Stage+file,true);
        else{
            using var input=new GZipStream(File.OpenRead(path+".gz"),CompressionMode.Decompress);
            using var output=File.Create(Stage+file);
            input.CopyTo(output);
        }
    }
    [MenuItem("Flying Slipper/Prepare Phase 7")]
    public static void Prepare(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())throw new System.OperationCanceledException();
        Directory.CreateDirectory(Stage);Directory.CreateDirectory(Generated);
        foreach(string name in new[]{"Ali/Ali","Family/Mum","Family/Dad","Family/Slipper","Alley/Tehran"})
            Copy("Art/"+name+".glb",Path.GetFileName(name)+".bytes");
        foreach(string name in new[]{"coin","pot"})Copy("Unity3D/Assets/Resources/"+name+".glb",name+".bytes");
        Copy("Art/Alley/sky.png","sky.png");
        foreach(string name in new[]{"coin","jump","land","whoosh","hit","nearmiss","windup","gameover"})
            Copy("assets/sfx/"+name+".ogg","sfx-"+name+".ogg");
        Copy("assets/fonts/Vazirmatn-Bold.ttf","Vazirmatn-Bold.ttf");
        Copy("assets/fonts/OFL.txt","OFL.txt");
        Copy("assets/music/chase.ogg","music.ogg");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var asset=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Generated+"Mobile.asset");
        if(!asset){
            var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Generated+"Forward.asset");
            if(!renderer){renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer,Generated+"Forward.asset");}
            asset=UniversalRenderPipelineAsset.Create(renderer);
            asset.msaaSampleCount=2;asset.shadowDistance=24;asset.renderScale=.92f;
            AssetDatabase.CreateAsset(asset,Generated+"Mobile.asset");
        }
        GraphicsSettings.defaultRenderPipeline=asset;
        int original=QualitySettings.GetQualityLevel();
        for(int i=0;i<QualitySettings.names.Length;i++){
            QualitySettings.SetQualityLevel(i,false);QualitySettings.renderPipeline=asset;
        }
        QualitySettings.SetQualityLevel(original,false);
        PlayerSettings.productName="Flying Slipper Phase 7";
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"ir.flyingslipper.urp.playtest");
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Tehran chase").AddComponent<ChaseGame>();
        if(!EditorSceneManager.SaveScene(scene,Scene))throw new IOException(Scene);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Flying Slipper/Build Android playtest")]
    public static void Android(){
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
            throw new System.InvalidOperationException("Switch to Android before building.");
        Prepare();
        Directory.CreateDirectory("Builds");
        EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new[]{Scene},"Builds/Slipper-Phase7.apk",BuildTarget.Android,BuildOptions.Development);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
    }
}
