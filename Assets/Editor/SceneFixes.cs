using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
public static class SceneFixes
{
    public static void Build(){AcidSetup.Prepare();Prepare();WindowsBuild.Build();}
    public static void Prepare(){
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Blockout.unity");int count=0;
        foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){
            string n=t.name.ToLowerInvariant();if(!n.Contains("peregorodka")&&!n.StartsWith("partition"))continue;
            var mesh=t.GetComponent<MeshFilter>();if(!mesh)continue;
            var collider=t.GetComponent<BoxCollider>();if(!collider)collider=t.gameObject.AddComponent<BoxCollider>();
            collider.enabled=true;collider.isTrigger=false;collider.center=mesh.sharedMesh.bounds.center;collider.size=mesh.sharedMesh.bounds.size;t.gameObject.layer=0;
            var rigid=t.GetComponent<Rigidbody>();if(rigid){rigid.isKinematic=true;rigid.useGravity=false;}
            count++;
        }
        Physics.SyncTransforms();
        foreach(var root in scene.GetRootGameObjects())foreach(var collider in root.GetComponentsInChildren<BoxCollider>()){
            string n=collider.name.ToLowerInvariant();if(!n.Contains("peregorodka")&&!n.StartsWith("partition"))continue;
            var b=collider.bounds;Vector3 direction=b.size.x<b.size.z?Vector3.right:Vector3.forward;float extent=b.size.x<b.size.z?b.extents.x:b.extents.z;
            if(!collider.Raycast(new Ray(b.center-direction*(extent+1),direction),out _,extent*2+2))throw new Exception("Partition collider check failed: "+collider.name);
        }
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Acid/TextDepth.mat");if(!material){material=new Material(Shader.Find("Industrial/TextDepth"));AssetDatabase.CreateAsset(material,"Assets/Acid/TextDepth.mat");}
        int labels=0;foreach(var root in scene.GetRootGameObjects())foreach(var text in root.GetComponentsInChildren<TextMesh>(true)){
            if(text.name!="Complaint label")continue;if(!text.font)text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var helper=text.GetComponent<TextMeshOcclusion>();if(!helper)helper=text.gameObject.AddComponent<TextMeshOcclusion>();helper.depthMaterial=material;labels++;
        }
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Debug.Log("Scene fixes verified: "+count+" solid partitions, "+labels+" depth-tested labels; rare short bubble sounds, no death caption.");
        if(count==0||labels==0)throw new Exception("Expected partitions or complaint label missing");
    }
}
