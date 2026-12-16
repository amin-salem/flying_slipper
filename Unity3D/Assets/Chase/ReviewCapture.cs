#if UNITY_EDITOR
using UnityEngine;
using System.IO;
namespace Tehran {
public sealed partial class ChaseGame {
    // Off-screen review material only. No UI, simulated purchases or network calls.
    public void CaptureReview(){
        const string dir="Builds/review/";
        Directory.CreateDirectory(dir);
        view.aspect=9f/16;
        InitializeScene();
        // Camera.Render in this synchronous editor loop reuses the same engine
        // frame. Explicitly skin each pose for capture only. Android uses the
        // normal animation/player loop and never creates these temporary meshes.
        var skins=GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var poses=new Mesh[skins.Length];
        for(int i=0;i<skins.Length;i++){
            var skin=skins[i];
            var preview=new GameObject("Review pose");
            preview.transform.SetParent(skin.transform,false);
            var mesh=poses[i]=new Mesh();
            mesh.indexFormat=skin.sharedMesh.indexFormat;
            mesh.MarkDynamic();
            preview.AddComponent<MeshFilter>().sharedMesh=mesh;
            preview.AddComponent<MeshRenderer>().sharedMaterials=skin.sharedMaterials;
            skin.enabled=false;
        }
        // Full movie sequences are opt-in. Headless software rendering of hundreds of
        // frames can consume the entire Android build timeout after packaging.
        bool movie=System.Environment.GetEnvironmentVariable("CHASE_REVIEW_MOVIE")=="1";
        void Capture(string name,bool still){
            if(!movie&&!still)return;
            if(still)Debug.Log("Review still: "+name);
            for(int i=0;i<skins.Length;i++)
                if(skins[i].gameObject.activeInHierarchy)skins[i].BakeMesh(poses[i],false);
            int w=movie&&still?720:360,h=movie&&still?1280:640;
            var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            var prior=RenderTexture.active;
            var rgb=new Texture2D(w,h,TextureFormat.RGB24,false);
            try{
                view.targetTexture=target;
                view.Render();
                RenderTexture.active=target;
                rgb.ReadPixels(new Rect(0,0,w,h),0,0);
                rgb.Apply();
                File.WriteAllBytes(dir+name+(still?".png":".jpg"),still?rgb.EncodeToPNG():rgb.EncodeToJPG(94));
            }finally{
                view.targetTexture=null;RenderTexture.active=prior;
                RenderTexture.ReleaseTemporary(target);DestroyImmediate(rgb);
            }
        }
        emblem.gameObject.SetActive(false);
        // Warm up URP before reading the opening frame on a headless editor.
        view.targetTexture=RenderTexture.GetTemporary(360,640,24);
        view.Render();
        var warm=view.targetTexture;view.targetTexture=null;RenderTexture.ReleaseTemporary(warm);
        Capture("family",true);
        for(int frame=0;frame<41;frame++){
            opening=frame/15f;
            Present();
            Capture("opening-"+frame.ToString("D4"),false);
            if(frame==13||frame==20||frame==29)Capture("courtyard-"+frame,true);
        }
        opening=-1;
        foreach(string fx in new[]{"sound-Splash.wav","sound-Laugh.wav","sfx-kick.ogg"})
            File.Copy("Assets/Resources/Staged/"+fx,dir+fx,true);
        for(int outfit=0;outfit<=4;outfit++){
            dressing=true;previewRunner=outfit;previewShirt=0;Preview();
            Present();Capture("wardrobe-"+outfit,true);
            ali.Root.Rotate(0,180,0);
            Capture("kit-"+outfit,true);
        }
        dressing=false;RestoreLook();
        for(int i=0;i<5;i++){
            chapter=i;clubPage=ScreenPage.Episode;SetEpisode(i);
            sceneStart=Time.unscaledTime-(i==0?1.06f:i==2?1.14f:.8f);
            sceneBeat=4;Present();
            Capture("story-"+i,true);
            ClearEpisode();clubPage=ScreenPage.Closed;
        }
        if(!movie){
            yard.gameObject.SetActive(false);ready=false;
            run=new Run(42,arcade:true);
            run.Advance(.55);Present();Capture("chase",true);
            Debug.Log("Family and wardrobe stills complete");
            return;
        }
        yard.gameObject.SetActive(false);ready=false;
        run=new Run(42,powers:false,arcade:true);
        // Repeatable double-back and escape, rendered with the gameplay camera.
        for(int frame=0;frame<90;frame++){
            if(frame==2||frame==13)run.Input(Move.Right);
            if(frame==6)run.Input(Move.Left);
            if(frame==26)run.Input(Move.Jump);
            if(frame==49){run.Input(Move.Left);run.Input(Move.Left);}
            run.Advance(1d/15);Present();
            Capture("pursuit-"+frame.ToString("D4"),false);
        }
        foreach(string name in new[]{"Tar","Tombak","Swallow","Landing","Reed","Rainfall","Whirr","Thump","Pursuit","Santur","Skid","Heel","Sandal","Tile","Underpass"})
            File.Copy("Assets/Resources/Staged/sound-"+name+".wav",dir+name+".wav",true);
        run=new Run(42,powers:false,arcade:true);
        int tick=0,index=0;
        int parkour=0;
        void To(double distance){
            while(run.Distance<distance){
                if(!run.Alive||tick>2500)throw new IOException("Replay stopped");
                run.Advance(1d/60);tick++;
                if(tick%4!=0)continue;
                Present();
                if(!run.Festival&&run.Distance>=56&&run.Distance<72)
                    Capture("roll-"+tick.ToString("D4"),false);
                if(!run.Festival&&tick==1496)Capture("boulevard",true);
                if(!run.Festival&&run.Distance>=118&&run.Distance<168)
                    Capture("parkour-"+(parkour++).ToString("D4"),false);
                if(tick==72||tick==160||tick==480||tick==900||tick==1192||tick==1520||tick==1800)Capture((run.Festival?"festival-":"run-")+tick,true);
                if(tick<=192||tick>420&&tick<=564||tick>816&&tick<=1008||tick>1420&&tick<=1552||tick>1692&&tick<=1824)
                    Capture("frame-"+(index++).ToString("D4"),false);
            }
        }
        void Lane(int lane){for(int j=0;j<2&&run.Lane!=lane;j++)run.Input(lane>run.Lane?Move.Right:Move.Left);}
        for(int i=0;i<6&&tick<1800;i++){
            int d=i*64;
            var route=new Course(run.Seed,i);
            Lane(route.Entry);To(d+21-.4*run.Speed);run.Input(Move.Jump);To(d+24.5);
            if(i==2){
                run.Input(route.Entry<0?Move.Left:Move.Right);To(d+31);
                Capture("wall",true);
                To(d+32.6);run.Input(Move.Jump);To(d+37.5);
            }else{Lane(route.Middle);To(d+36);}
            Lane(route.Exit);
            if(route.JumpAgain){To(d+43-.4*run.Speed);run.Input(Move.Jump);}
            To(d+47);Lane(0);To(d+59);run.Input(Move.Slide);To(d+64);
        }
        run=new Run(42,arcade:true);tick=0;
        void BranchTo(double mark){
            while(run.Distance<mark){
                if(!run.Alive||++tick>1600)throw new IOException("Shortcut stopped");
                run.Advance(1d/60);
                if(tick%4==0&&run.SectionZ<40){Present();Capture("shortcut-"+tick.ToString("D4"),false);}
            }
        }
        for(int i=0;i<3;i++){
            foreach(var drop in run.Drops)drop.Done=true;
            int d=i*64,edge=new Course(run.Seed,i).Entry;
            Lane(edge);BranchTo(d+7);run.Input(edge<0?Move.Left:Move.Right);
            BranchTo(d+21-.4*run.Speed);run.Input(Move.Jump);BranchTo(d+37.1);
            foreach(var m in run.Items)if(m.At==d+43&&m.Kind==Kind.Low){
                BranchTo(d+43-.38*run.Speed);run.Input(Move.Jump);break;
            }
            BranchTo(d+47);Lane(0);BranchTo(d+59);run.Input(Move.Slide);BranchTo(d+64);
        }
        if(run.Shortcuts!=3)throw new IOException("Shortcut replay mismatch");
        run=new Run(42,festival:true,arcade:true);tick=0;
        for(holiday=1;holiday<=3;holiday++){
            Present();Capture("celebration-"+holiday,true);
        }
        holiday=2;
        previewRunner=3;previewShirt=5;Preview();
        for(int i=0;i<2;i++){
            int d=i*64;
            var route=new Course(run.Seed,i);
            Lane(route.Entry);To(d+21-.4*run.Speed);run.Input(Move.Jump);To(d+24.5);
            Lane(route.Middle);To(d+36);Lane(route.Exit);
            if(route.JumpAgain){To(d+43-.4*run.Speed);run.Input(Move.Jump);}
            To(d+47);Lane(0);To(d+59);run.Input(Move.Slide);To(d+64);
        }
        File.Copy("Assets/Resources/Staged/sound-Koocheh.wav",dir+"score.wav",true);
        // Long run with deterministic inputs. Only render the two new destinations.
        holiday=0;RestoreLook();run=new Run(17,powers:false,arcade:true);tick=0;
        void TravelTo(double target){
            while(run.Distance<target){
                if(!run.Alive||++tick>5000)throw new IOException("Tour replay stopped");
                run.Advance(1d/60);
                int section=(int)run.Distance/64;
                if((section==9||section==11)&&tick%5==0){
                    Present();
                    Capture((section==9?"kashan-":"yazd-")+tick.ToString("D4"),false);
                    if(run.SectionZ>=14&&run.SectionZ<15.3f)Capture("visit-"+section,true);
                }
            }
        }
        for(int i=0;i<12;i++){
            int d=i*64;
            var route=new Course(run.Seed,i);
            Lane(route.Entry);TravelTo(d+21-.4*run.Speed);run.Input(Move.Jump);TravelTo(d+24.5);
            Lane(route.Middle);TravelTo(d+36);Lane(route.Exit);
            if(route.JumpAgain){TravelTo(d+43-.4*run.Speed);run.Input(Move.Jump);}
            TravelTo(d+47);Lane(0);TravelTo(d+59);run.Input(Move.Slide);TravelTo(d+64);
        }
        Debug.Log("Phase 58 review frames "+index+" plus two destinations");
    }
}
}
#endif
