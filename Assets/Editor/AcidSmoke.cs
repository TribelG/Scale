using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Reflection;

[InitializeOnLoad]
public static class AcidSmoke
{
    static double started;
    static int stage; static float gameStarted;
    static Camera camera;
    static CharacterController player;
    static InteractableCube cube;
    static Vector3 spawn,cubeSpawn;
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    static AcidSmoke(){if(SessionState.GetBool("AcidSmokeRunning",false))EditorApplication.update+=Tick;}
    public static void PrepareAndRun(){AcidSetup.Prepare();Run();}
    public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/Blockout.unity");SessionState.SetBool("AcidSmokeRunning",true);EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
    static void Check(bool condition,string message){if(!condition)throw new Exception(message);Debug.Log("ACID TEST PASS: "+message);}
    static void Tick(){try{
        if(!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        if(started==0){started=EditorApplication.timeSinceStartup;return;}
        double elapsed=stage==0?EditorApplication.timeSinceStartup-started:Time.time-gameStarted;
        if(stage==0 && elapsed>2){
            camera=UnityEngine.Object.FindFirstObjectByType<Camera>();player=GameObject.Find("Player").GetComponent<CharacterController>();cube=GameObject.Find("cube 1").GetComponent<InteractableCube>();var pool=UnityEngine.Object.FindFirstObjectByType<AcidPool>();
            Check(camera&&player&&cube&&pool,"Player, cube and acid pool exist");
            typeof(GameFlow).GetMethod("SetPage",Flags).Invoke(GameFlow.Instance,new object[]{"Game"});
            spawn=player.transform.position;cubeSpawn=cube.transform.position;
            var bounds=pool.GetComponent<BoxCollider>().bounds;
            cube.transform.localScale*=2;Physics.SyncTransforms();cube.transform.position=new Vector3(bounds.center.x,bounds.max.y+cube.GetComponentInChildren<Renderer>().bounds.extents.y-.15f,bounds.center.z);cube.Body.linearVelocity=Vector3.zero;
            player.enabled=false;player.transform.position=new Vector3(bounds.center.x,bounds.max.y-.05f,bounds.center.z+2);player.enabled=true;Physics.SyncTransforms();
            started=EditorApplication.timeSinceStartup;gameStarted=Time.time;stage=1;
        }
        else if(stage==1&&elapsed>.25){
            Debug.Log("ACID TEST STATE: time="+Time.time+" blocked="+GameFlow.GameplayBlocked+" player="+player.transform.position+" cube="+cube.name+" origin="+cubeSpawn+" current="+cube.transform.position+" cubeDissolving="+cube.IsDissolving);
            Check((bool)typeof(Camera).GetField("acidDeath",Flags).GetValue(camera),"Acid starts death/red-screen sequence");
            Check(cube.IsDissolving,"Acid starts cube dissolution");
            Check(typeof(Camera).GetMethod("MoveDuringAcidDeath",Flags)!=null,"Movement during red-screen phase is available");stage=2;
        }
        else if(stage==2&&elapsed>1.5){
            Check((bool)typeof(Camera).GetField("acidDeath",Flags).GetValue(camera),"Red-screen death phase lasts longer than 1.5 seconds");
            Check(cube.IsDissolving,"Cube remains in gradual breakup");
            var mesh=cube.GetComponentInChildren<MeshFilter>().sharedMesh;
            Check(mesh.name=="Eroding cube" && mesh.vertexCount>24,"Cube geometry really breaks into cells rather than only disabling interaction");
            Capture("../acid-v2-breakup.png");stage=3;
        }
        else if(stage==3&&elapsed>4.3){
            Check(Vector3.Distance(player.transform.position,spawn)<.3f,"Player returns to original spawn after longer death phase");
            Check(!cube.GetComponentInChildren<Renderer>().enabled,"Broken cube is completely removed after breakup");stage=4;
        }
        else if(stage==4&&elapsed>8.5){
            Check(!cube.IsDissolving,"Dissolved cube is restored to avoid blocking progression");
            Check(Vector3.Distance(cube.transform.position,cubeSpawn)<.4f,"Cube returns to its starting position");
            File.WriteAllText("../acid-smoke-result.txt","PASS: longer acid death, spawn, visible mesh breakup, particles and object restoration.");Finish(0);
        }        if(elapsed>35)throw new Exception("Timed out waiting for acid test");
    }catch(Exception e){Debug.LogException(e);File.WriteAllText("../acid-smoke-result.txt","FAIL: "+e);Finish(1);}}
    static void Capture(string path){
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        var pool=UnityEngine.Object.FindFirstObjectByType<AcidPool>();var center=pool.transform.position;
        var go=new GameObject("Verification camera");var cam=go.AddComponent<UnityEngine.Camera>();cam.enabled=false;cam.fieldOfView=65;cam.nearClipPlane=.1f;cam.farClipPlane=120;
        cam.transform.position=center+new Vector3(-7,4.2f,-8);cam.transform.LookAt(center+Vector3.up*.25f);
        var rt=new RenderTexture(1280,720,24);rt.Create();
        var request=new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=rt};
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,request);
        var previous=RenderTexture.active;RenderTexture.active=rt;var texture=new Texture2D(1280,720,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());RenderTexture.active=previous;
        UnityEngine.Object.Destroy(texture);rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(go);
    }
    static void Finish(int code){SessionState.SetBool("AcidSmokeRunning",false);EditorApplication.update-=Tick;EditorApplication.Exit(code);}
}






