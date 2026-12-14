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
            if(!Application.isBatchMode&&!EditorApplication.isPlayingOrWillChangePlaymode&&(!File.Exists(Scene)||!File.Exists(Stage+"AliAtlas.bytes")||!File.Exists(Stage+"ball.bytes")||!File.Exists(Stage+"family-Wait.ogg"))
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
    [MenuItem("Flying Slipper/Prepare Phase 13")]
    public static void Prepare(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())throw new System.OperationCanceledException();
        Directory.CreateDirectory(Stage);Directory.CreateDirectory(Generated);
        foreach(string name in new[]{"Ali/Ali","Family/Mum","Family/Dad","Family/Slipper","Alley/Tehran"})
            Copy("Art/"+name+".glb",Path.GetFileName(name)+".bytes");
        foreach(string name in new[]{"coin","pot","ball"})Copy("Unity3D/Assets/Resources/"+name+".glb",name+".bytes");
        Copy("Art/Ali/AliPaint.png","AliAtlas.bytes");
        Copy("Art/Alley/sky.png","sky.png");
        foreach(string name in new[]{"coin","jump","land","whoosh","hit","nearmiss","windup","gameover"})
            Copy("assets/sfx/"+name+".ogg","sfx-"+name+".ogg");
        foreach(string name in System.Enum.GetNames(typeof(Tehran.Line)))
            Copy("assets/sfx/family/"+name+".ogg","family-"+name+".ogg");
        Copy("assets/fonts/Vazirmatn-Bold.ttf","Vazirmatn-Bold.ttf");
        Copy("assets/fonts/OFL.txt","OFL.txt");
        Copy("assets/music/chase.ogg","music.ogg");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Generated+"Forward.asset");
        if(!renderer){
            renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer,Generated+"Forward.asset");
        }
        var profiles=new UniversalRenderPipelineAsset[MobileProfile.All.Length];
        for(int i=0;i<profiles.Length;i++){
            var profile=MobileProfile.All[i];
            string path=Stage+profile.Name+".asset";
            var asset=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if(!asset){
                asset=UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(asset,path);
            }
            asset.msaaSampleCount=profile.Samples;
            asset.shadowDistance=profile.Range;
            asset.mainLightShadowmapResolution=profile.Map;
            asset.renderScale=profile.Scale;
            asset.supportsHDR=i>0;
            asset.shadowCascadeCount=1;
            var settings=new SerializedObject(asset);
            settings.FindProperty("m_SoftShadowsSupported").boolValue=i>0;
            settings.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            profiles[i]=asset;
        }
        GraphicsSettings.defaultRenderPipeline=profiles[1];
        int original=QualitySettings.GetQualityLevel();
        for(int i=0;i<QualitySettings.names.Length;i++){
            QualitySettings.SetQualityLevel(i,false);
            QualitySettings.renderPipeline=profiles[Mathf.Min(i,2)];
        }
        QualitySettings.SetQualityLevel(original,false);
        PlayerSettings.productName="Flying Slipper";
        PlayerSettings.bundleVersion="0.13.0";
        PlayerSettings.Android.bundleVersionCode=1300;
        PlayerSettings.Android.optimizedFramePacing=true;
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"ir.flyingslipper.urp.playtest");
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var game=new GameObject("Tehran chase").AddComponent<ChaseGame>();
        game.view=new GameObject("Chase camera").AddComponent<Camera>();
        game.view.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing=true;
        const string look=Generated+"Afternoon.asset";
        var profileAsset=AssetDatabase.LoadAssetAtPath<VolumeProfile>(look);
        if(!profileAsset){
            profileAsset=ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profileAsset,look);
        }
        T Effect<T>() where T:VolumeComponent {
            if(profileAsset.TryGet<T>(out var existing))return existing;
            var effect=profileAsset.Add<T>(false);
            AssetDatabase.AddObjectToAsset(effect,profileAsset);
            return effect;
        }
        var tonemap=Effect<Tonemapping>();
        tonemap.mode.Override(TonemappingMode.Neutral);
        var bloom=Effect<Bloom>();
        bloom.threshold.Override(1.05f);bloom.intensity.Override(.21f);bloom.scatter.Override(.52f);
        var color=Effect<ColorAdjustments>();
        color.saturation.Override(9f);color.contrast.Override(6f);color.postExposure.Override(-.05f);
        var vignette=Effect<Vignette>();vignette.intensity.Override(.13f);vignette.smoothness.Override(.51f);
        foreach(var effect in profileAsset.components)EditorUtility.SetDirty(effect);
        EditorUtility.SetDirty(profileAsset);
        game.grading=new GameObject("Warm afternoon");
        var volume=game.grading.AddComponent<Volume>();
        volume.isGlobal=true;volume.sharedProfile=profileAsset;
        if(!EditorSceneManager.SaveScene(scene,Scene))throw new IOException(Scene);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Flying Slipper/Build Android playtest")]
    public static void Android(){
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
            throw new System.InvalidOperationException("Switch to Android before building.");
        Prepare();
        var source=File.ReadAllBytes("../Art/Ali/AliPaint.png");
        var staged=Resources.Load<TextAsset>("Staged/AliAtlas");
        if(!staged||!System.Linq.Enumerable.SequenceEqual(source,staged.bytes))
            throw new IOException("Ali atlas staging mismatch");
        if(!Resources.Load<Shader>("ChaseFX"))throw new IOException("Missing effects shader");
        // Exercise the runtime GLB reader, skinning, material and expression path before IL2CPP.
        var fixture=new GameObject("Character validation");
        try{
            foreach(string name in new[]{"Ali","Mum","Dad"}){
                var actor=new Cast(name,fixture.transform);
                actor.Sample(.12f);
                actor.Express(.8f,.3f,.6f,.2f,.75f,.5f);
                bool valid=false;
                foreach(var renderer in actor.Root.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
                    if(renderer.sharedMesh.blendShapeCount<7)continue;
                    var map=renderer.sharedMaterial.GetTexture("_MainTex");
                    valid=map&&map.width>1&&map.height>1;
                    if(name=="Ali")valid=valid&&map.width==1774&&map.height==887;
                    if(valid)break;
                }
                if(!valid)throw new IOException(name+" character binding failed");
                Debug.Log("Phase 13 rig and texture validated for "+name);
            }
        }finally{UnityEngine.Object.DestroyImmediate(fixture);}
        Directory.CreateDirectory("Builds");
        EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new[]{Scene},"Builds/Flying-Slipper-0.13.0.apk",BuildTarget.Android,BuildOptions.DetailedBuildReport);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
        bool included=false;
        foreach(var pack in report.packedAssets)
            foreach(var entry in pack.contents)
                if(string.Equals(entry.sourceAssetPath,Stage+"AliAtlas.bytes",System.StringComparison.OrdinalIgnoreCase)&&entry.packedSize>0)included=true;
        if(!included)throw new IOException("Ali atlas missing from player data");
        Debug.Log("Ali atlas decoded, bound and packed");
    }
}
