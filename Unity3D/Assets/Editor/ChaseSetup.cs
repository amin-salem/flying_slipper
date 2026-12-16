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
            if(!Application.isBatchMode&&!EditorApplication.isPlayingOrWillChangePlaymode&&(!File.Exists(Stage+"sfx-click.ogg")||!File.Exists(Scene)||!File.Exists(Stage+"AliAtlas.bytes")||!File.Exists(Stage+"ball.bytes")||!File.Exists(Stage+"sound-Koocheh.wav")||!File.Exists(Stage+"Friend4.asset"))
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
    [MenuItem("Flying Slipper/Prepare 0.59.1")]
    public static void Prepare(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())throw new System.OperationCanceledException();
        Directory.CreateDirectory(Stage);Directory.CreateDirectory(Generated);
        foreach(string name in new[]{"Ali/Ali","Family/Mum","Family/Dad","Family/Slipper","Alley/Tehran"})
            Copy("Art/"+name+".glb",Path.GetFileName(name)+".bytes");
        foreach(string name in new[]{"coin","pot","ball"})Copy("Unity3D/Assets/Resources/"+name+".glb",name+".bytes");
        Copy("Art/UI/Prizes.png","Prizes.bytes");
        Copy("Art/UI/Title.png","Title.bytes");
        foreach(string key in new[]{"Courtyard","Families","ParentsRoster"})
            Copy("Art/UI/"+key+".jpg",key+".bytes");
        Copy("Art/UI/Symbols.png","Symbols.bytes");
        Copy("Art/UI/Runners.jpg","Runners.bytes");
        Copy("Art/UI/Parents.jpg","Parents.bytes");
        Copy("Art/Ali/AliPaint.png","AliAtlas.bytes");
        Copy("Art/Alley/sky.png","sky.png");
        foreach(string name in new[]{"click","kick","coin","jump","land","whoosh","hit","nearmiss","windup","gameover"})
            Copy("assets/sfx/"+name+".ogg","sfx-"+name+".ogg");
        foreach(string name in System.Enum.GetNames(typeof(Tehran.Line)))
        {
            string take="assets/voice/"+name+".ogg";
            bool recorded=File.Exists(Path.Combine(Application.dataPath,"../..",take));
            string marker=Stage+"recorded-"+name+".txt",alt="alternate-"+name+".ogg";
            string second="assets/voice/"+name+"-2.ogg";
            if(recorded)File.WriteAllText(marker,"recorded");
            else if(File.Exists(marker))AssetDatabase.DeleteAsset(marker);
            if(recorded&&File.Exists(Path.Combine(Application.dataPath,"../..",second)))Copy(second,alt);
            else if(File.Exists(Stage+alt))AssetDatabase.DeleteAsset(Stage+alt);
            Copy(recorded?take:"assets/sfx/family/"+name+".ogg","family-"+name+".ogg");
            Debug.Log("Phase 18 "+name+(recorded?" recorded override":" synthetic fallback"));
        }
        Copy("assets/fonts/Vazirmatn-Bold.ttf","Vazirmatn-Bold.ttf");
        Copy("assets/fonts/OFL.txt","OFL.txt");
        TehranScore.Bake(Stage);
        if(File.Exists(Stage+"music.ogg"))AssetDatabase.DeleteAsset(Stage+"music.ogg");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var mannequin=new GameObject("Tailoring");
        try{
            var source=new Cast("Ali",mannequin.transform);
            for(int i=1;i<Locker.Runners;i++){
                string file=Stage+"Friend"+i+".asset";
                Mesh mesh=source.BakeRunner(i);
                var existing=AssetDatabase.LoadAssetAtPath<Mesh>(file);
                if(existing){
                    EditorUtility.CopySerialized(mesh,existing);
                    EditorUtility.SetDirty(existing);
                    UnityEngine.Object.DestroyImmediate(mesh);
                }else AssetDatabase.CreateAsset(mesh,file);
            }
            AssetDatabase.SaveAssets();
        }finally{UnityEngine.Object.DestroyImmediate(mannequin);}
        foreach(string track in new[]{"Koocheh","Pursuit","Santur","Tar","Tombak","Reed","Rainfall","StreetAir","CourtyardWater"}){
            var importer=(AudioImporter)AssetImporter.GetAtPath(Stage+"sound-"+track+".wav");
            var audio=importer.defaultSampleSettings;
            audio.loadType=AudioClipLoadType.CompressedInMemory;
            audio.compressionFormat=AudioCompressionFormat.Vorbis;
            audio.quality=.55f;
            importer.defaultSampleSettings=audio;
            importer.SaveAndReimport();
        }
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
            asset.shadowCascadeCount=i==2?2:1;
            var settings=new SerializedObject(asset);
            if(i==2&&settings.FindProperty("m_Cascade2Split") is SerializedProperty split)split.floatValue=.34f;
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
        PlayerSettings.bundleVersion="0.59.1";
        PlayerSettings.Android.bundleVersionCode=5901;
        PlayerSettings.Android.forceInternetPermission=true;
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
        bloom.threshold.Override(1.14f);bloom.intensity.Override(.26f);bloom.scatter.Override(.59f);
        var color=Effect<ColorAdjustments>();
        color.saturation.Override(6f);color.contrast.Override(8f);color.postExposure.Override(-.12f);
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
    static void CheckStride(Cast actor,int id){
        var left=new Grounding(actor,id,-1);
        var right=new Grounding(actor,id,1);
        var root=actor.Root;
        root.rotation=Quaternion.Euler(0,180,0);
        float worst=0;
        for(int frame=0;frame<120;frame++){
            float phase=(frame%40)/40f;
            double distance=frame<40?5:frame<80?134:178;
            root.position=new Vector3(0,Course.Floor(distance)-(id>0?.095f:0),0);
            actor.Sample(id==0?phase*(2f/3):.12f);
            for(int side=-1;side<=1;side+=2){
                var hip=actor["Leg"+side];var knee=actor[(id==0?"Calf":"Shin")+side];var ankle=actor["Foot"+side];
                float a=Vector3.Distance(hip.position,knee.position),b=Vector3.Distance(knee.position,ankle.position);
                float rate=id==0?Tehran.Motion.Frequency(8):id==1?2.1f:1.82f;
                float u=Mathf.Repeat(phase+(side<0?.5f:0),1);
                (side<0?left:right).Track(distance,u,8,rate,1,0);
                if(!(Mathf.Abs(a-Vector3.Distance(hip.position,knee.position))<.0001f&&
                    Mathf.Abs(b-Vector3.Distance(knee.position,ankle.position))<.0001f&&
                    ankle.position.y>root.position.y-.02f))
                    throw new IOException("Invalid stride on "+root.name);
                var contact=Tehran.Motion.Step(u,8,rate,id);
                if(contact.Contact>0)worst=Mathf.Max(worst,Mathf.Abs(ankle.position.z-contact.Reach));
            }
        }
        Debug.Log($"Phase 14 stride rig {id}, 120 poses, max stance reach residual {worst:F4} m");
    }
    [MenuItem("Flying Slipper/Build Android playtest")]
    public static void Android(){
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
            throw new System.InvalidOperationException("Switch to Android before building.");
        Prepare();
        if(!Resources.Load<AudioClip>("Staged/sfx-click"))throw new IOException("Missing menu sound");
        if(!Resources.Load<AudioClip>("Staged/sfx-kick"))throw new IOException("Missing courtyard kick");
        foreach(string name in TehranScore.Names){
            var clip=Resources.Load<AudioClip>("Staged/sound-"+name);
            if(!clip||clip.channels!=1||clip.length<.1f||
               ((name=="Koocheh"||name=="Pursuit"||name=="Santur"||name=="Tar"||name=="Tombak"||name=="Reed")&&Mathf.Abs(clip.length-16)>.002f))
                throw new IOException("Missing or invalid sound "+name);
        }
        foreach(string name in System.Enum.GetNames(typeof(Tehran.Line))){
            var clip=Resources.Load<AudioClip>("Staged/family-"+name);
            var alternate=Resources.Load<AudioClip>("Staged/alternate-"+name);
            if(alternate&&(alternate.channels!=1||alternate.length<.2f||alternate.length>2.3f))throw new IOException("Invalid alternate "+name);
            if(!clip||clip.channels!=1||clip.length<.2f||clip.length>2.3f)throw new IOException("Invalid voice "+name);
        }
        Debug.Log("Phase 56 Unity audio import validated, 39 generated sounds and 8 dialogue slots");
        var source=File.ReadAllBytes("../Art/Ali/AliPaint.png");
        var staged=Resources.Load<TextAsset>("Staged/AliAtlas");
        if(!staged||!System.Linq.Enumerable.SequenceEqual(source,staged.bytes))
            throw new IOException("Ali atlas staging mismatch");
        if(!Resources.Load<Shader>("ChaseFX"))throw new IOException("Missing effects shader");
        foreach(District district in System.Enum.GetValues(typeof(District))){
            if(district==District.Alley)continue;
            for(int v=0;v<2;v++){
                var mesh=ChaseGame.DistrictBay(district,v);
                Debug.Log($"Phase 39 {mesh.name}, {mesh.vertexCount} vertices");
                if(mesh.vertexCount<100||mesh.vertexCount>=65535||mesh.bounds.size.z<7.9f)
                    throw new IOException("Invalid bay "+mesh.name);
                foreach(var point in mesh.vertices)
                    if(!(point.sqrMagnitude<float.PositiveInfinity)||(Mathf.Abs(point.x)<1.86f&&point.y<4.8f))
                        throw new IOException("Unsafe bay "+mesh.name+" at "+point);
                Debug.Log($"Phase 16 validated {mesh.name}, {mesh.vertexCount} vertices");
                UnityEngine.Object.DestroyImmediate(mesh);
            }
        }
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
                    if(name=="Ali"){
                        valid=valid&&renderer.sharedMesh.blendShapeCount==7&&map.width==1774&&map.height==887;
                        var mat=renderer.sharedMaterial;
                        for(int style=0;style<Locker.Shirts;style++){
                            actor.Dress(Color.cyan,style,1);
                            if(!mat.HasProperty("_Jersey")||mat.GetFloat("_Style")!=style||
                               mat.GetFloat("_Runner")!=1||mat.GetTexture("_MainTex")!=map)
                                throw new IOException("Wardrobe binding failed");
                        }
                        var distinct=new System.Collections.Generic.HashSet<Mesh>();
                        for(int i=0;i<Locker.Runners;i++){
                            actor.Dress(Color.white,0,i);
                            var rig=renderer.sharedMesh;
                            if(!distinct.Add(rig)||rig.blendShapeCount!=7||rig.bindposes.Length!=renderer.bones.Length)
                                throw new IOException("Invalid skinned roster "+i);
                            CheckStride(actor,0);
                        }
                        Debug.Log("Five independent skinned meshes passed stride checks");
                        actor.Dress(Color.white,0,0);
                        Debug.Log("Phase 17 wardrobe shader and original atlas binding validated");
                    }
                    if(valid)break;
                }
                if(!valid)throw new IOException(name+" character binding failed");
                CheckStride(actor,name=="Ali"?0:name=="Mum"?1:2);
                Debug.Log("Phase 14 rig and texture validated for "+name);
            }
        }finally{UnityEngine.Object.DestroyImmediate(fixture);}
        Directory.CreateDirectory("Builds");
        EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new[]{Scene},"Builds/Flying-Slipper-0.59.1.apk",BuildTarget.Android,BuildOptions.DetailedBuildReport);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception(report.summary.result.ToString());
        bool included=false;
        foreach(var pack in report.packedAssets)
            foreach(var entry in pack.contents)
                if(string.Equals(entry.sourceAssetPath,Stage+"AliAtlas.bytes",System.StringComparison.OrdinalIgnoreCase)&&entry.packedSize>0)included=true;
        if(!included)throw new IOException("Ali atlas missing from player data");
        Debug.Log("Ali atlas decoded, bound and packed");
        if(Application.isBatchMode){
            try{
                EditorSceneManager.OpenScene(Scene);
                UnityEngine.Object.FindFirstObjectByType<ChaseGame>().CaptureReview();
            }catch(System.Exception ex){Debug.LogWarning("Phase 39 capture failed "+ex);}
        }
    }
}
