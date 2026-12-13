using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.IO;
using System.Linq;
[InitializeOnLoad]public static class ReviewFix{
 static ReviewFix(){EditorApplication.delayCall+=Pending;}
 static void Pending(){if(!File.Exists("../review-fix-request.txt"))return;if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Pending;return;}File.Delete("../review-fix-request.txt");try{EditorSceneManager.SaveOpenScenes();Prepare();File.WriteAllText("../review-fix-result.txt","PREPARED");ReviewCheck.Run();}catch(System.Exception e){Debug.LogException(e);File.WriteAllText("../review-fix-result.txt",e.ToString());}}
 public static void Prepare(){var main=EditorSceneManager.OpenScene("Assets/Scenes/Blockout.unity");if(!Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Any(t=>t.name=="Door leaf 1")){var donor=EditorSceneManager.OpenScene("Assets/Editor/ReferenceDoors.unity",OpenSceneMode.Additive);var source=donor.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).First(t=>t.name=="Door2-3");SceneManager.SetActiveScene(main);var copy=Object.Instantiate(source.gameObject);copy.name="Door2-3";SceneManager.MoveGameObjectToScene(copy,main);EditorSceneManager.CloseScene(donor,true);}
 var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Equipment/Lift brushed metal.mat");
 foreach(var lift in Object.FindObjectsByType<LevelLift>(FindObjectsSortMode.None)){var old=lift.transform.Find("Threshold and trim");if(old)Object.DestroyImmediate(old.gameObject);var trim=new GameObject("Threshold and trim").transform;trim.SetParent(lift.transform,false);
 void Box(string n,Vector3 p,Vector3 size){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(trim,false);g.transform.localPosition=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=material;}
 var floor=lift.transform.Find("Cabin floor");floor.localPosition=new Vector3(0,-.12f,-.14f);floor.localScale=new Vector3(3,.24f,2.72f);
 Box("Raised threshold",new Vector3(0,-.015f,1.39f),new Vector3(3.2f,.06f,.34f));
 foreach(float side in new[]{-1f,1f})Box("Portal jamb",new Vector3(side*1.57f,1.65f,1.56f),new Vector3(.2f,3.3f,.18f));Box("Portal header",new Vector3(0,3.36f,1.56f),new Vector3(3.34f,.18f,.18f));}
 var gun=Object.FindFirstObjectByType<ManipulatorView>();int index=0;foreach(var renderer in gun.model.GetComponentsInChildren<Renderer>(true)){var mats=renderer.sharedMaterials;for(int i=0;i<mats.Length;i++){var original=mats[i];string path="Assets/Equipment/Gun solid "+index+++".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=original?new Material(original):new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}if(!m.shader.name.StartsWith("Universal"))m.shader=Shader.Find("Universal Render Pipeline/Lit");var color=m.GetColor("_BaseColor");color.a=1;m.SetColor("_BaseColor",color);m.SetFloat("_Surface",0);m.SetFloat("_AlphaClip",0);m.SetFloat("_Cull",0);m.SetFloat("_ZWrite",1);m.SetFloat("_SrcBlend",1);m.SetFloat("_DstBlend",0);m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");m.DisableKeyword("_ALPHATEST_ON");m.DisableKeyword("_ALPHAPREMULTIPLY_ON");m.SetOverrideTag("RenderType","Opaque");m.renderQueue=2000;m.doubleSidedGI=true;EditorUtility.SetDirty(m);mats[i]=m;}renderer.sharedMaterials=mats;}
 var doors=Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name.StartsWith("Door leaf")).ToArray();if(doors.Length!=2)throw new System.Exception("Expected two puzzle door leaves");foreach(var d in doors)Debug.Log("RESTORED DOOR "+d.name+" "+d.position);
 EditorSceneManager.SaveScene(main);AssetDatabase.SaveAssets();Debug.Log("REVIEW FIX PREPARED");}
}
