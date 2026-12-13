using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
[InitializeOnLoad] public static class LiftRevision{
 static LiftRevision(){EditorApplication.delayCall+=Pending;}
 static void Pending(){if(!File.Exists("../lift-revision-request.txt"))return;if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Pending;return;}File.Delete("../lift-revision-request.txt");try{EditorSceneManager.SaveOpenScenes();Prepare();File.WriteAllText("../lift-revision-result.txt","PASS: recessed lifts, clear wall portals and full cabin boarding area.");var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Blockout.unity"},locationPathName="Builds/WindowsMenu/Scale.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});File.WriteAllText("../lift-revision-build.txt",report.summary.result.ToString());}catch(System.Exception e){Debug.LogException(e);File.WriteAllText("../lift-revision-result.txt",e.ToString());}}
 public static void Build(){Prepare();WindowsBuild.Build();}
 public static void Prepare(){var scene=EditorSceneManager.OpenScene("Assets/Scenes/Blockout.unity");var arrival=GameObject.Find("Arrival lift").GetComponent<LevelLift>();var departure=GameObject.Find("Departure lift").GetComponent<LevelLift>();var cam=Object.FindFirstObjectByType<Camera>();float z=arrival.transform.position.z;arrival.transform.position=new Vector3(-1.3f,0,z);cam.transform.position=new Vector3(-1.3f,2,z);cam.transform.rotation=Quaternion.Euler(0,90,0);var ep=departure.transform.position;departure.transform.position=new Vector3(ep.x,ep.y,19.3f);
 foreach(var lift in new[]{arrival,departure}){lift.boardingLocal=new Bounds(new Vector3(0,1.3f,-.235f),new Vector3(2.8f,2.4f,2.33f));EditorUtility.SetDirty(lift);foreach(float x in new[]{-1.05f,0,1.05f})foreach(float depth in new[]{-1.05f,0,.8f})if(!lift.ContainsPassenger(lift.transform.TransformPoint(new Vector3(x,0,depth))))throw new System.Exception("Boarding area misses cabin edge");if(lift.ContainsPassenger(lift.transform.TransformPoint(new Vector3(0,0,1.65f))))throw new System.Exception("Boarding area reaches outside doorway");}
 Cut(new Bounds(new Vector3(0,1.65f,z),new Vector3(1.6f,3.3f,3.2f)),true);
 Cut(new Bounds(new Vector3(ep.x,ep.y+1.65f,18.1f),new Vector3(3.2f,3.3f,1.6f)),false);
 Physics.SyncTransforms();foreach(var lift in new[]{arrival,departure}){Vector3 start=lift.transform.TransformPoint(new Vector3(0,1,2.2f)),end=lift.transform.TransformPoint(new Vector3(0,1,0));foreach(var hit in Physics.RaycastAll(start,(end-start).normalized,(end-start).magnitude,~0,QueryTriggerInteraction.Ignore))if(!hit.transform.IsChildOf(lift.transform))throw new System.Exception("Wall blocks lift entrance: "+hit.transform.name);}
 EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("LIFT REVISION PASS: doorway clear and nine cabin positions accepted per lift");}
 static void Cut(Bounds hole,bool alongX){var renders=Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);foreach(var r in renders){if(!r.enabled||r.GetComponentInParent<LevelLift>()||r.transform.IsChildOf(GameObject.Find("Neon atmosphere").transform))continue;var b=r.bounds;if(!b.Intersects(hole))continue;if(alongX?b.size.x>1.5f||b.size.y<.3f:b.size.z>1.5f||b.size.y<.3f)continue;var parent=new GameObject(r.name+" - door opening").transform;parent.SetParent(r.transform.parent,true);var mat=r.sharedMaterial;var col=r.GetComponent<Collider>();bool solid=col&&col.enabled&&!col.isTrigger;r.enabled=false;if(col)col.enabled=false;
 float lo=alongX?b.min.z:b.min.x,hi=alongX?b.max.z:b.max.x,cutLo=alongX?hole.min.z:hole.min.x,cutHi=alongX?hole.max.z:hole.max.x;float a=Mathf.Max(lo,cutLo),c=Mathf.Min(hi,cutHi);
 void Piece(float l,float h,float bottom,float top){if(h-l<.001f||top-bottom<.001f)return;var size=b.size;var center=b.center;if(alongX){size.z=h-l;center.z=(l+h)*.5f;}else{size.x=h-l;center.x=(l+h)*.5f;}size.y=top-bottom;center.y=(bottom+top)*.5f;var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="Wall segment";g.transform.SetParent(parent,true);g.transform.position=center;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;if(!solid)Object.DestroyImmediate(g.GetComponent<Collider>());}
 Piece(lo,a,b.min.y,b.max.y);Piece(c,hi,b.min.y,b.max.y);Piece(a,c,b.min.y,Mathf.Min(b.max.y,hole.min.y));Piece(a,c,Mathf.Max(b.min.y,hole.max.y),b.max.y);
 }}
}


