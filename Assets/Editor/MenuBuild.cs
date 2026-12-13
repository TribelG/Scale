using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static class MenuBuild
{
    public static void Build(){Prepare();WindowsBuild.Build();}
    public static void Prepare(){
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/MenuBackdrop.mat");
        if(!material){material=new Material(Shader.Find("Hidden/Scale/MenuBackdrop"));AssetDatabase.CreateAsset(material,"Assets/Resources/MenuBackdrop.mat");}
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Blockout.unity");
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){
            var go=new GameObject("Level preview camera");var cam=go.AddComponent<UnityEngine.Camera>();cam.enabled=false;cam.allowHDR=true;UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam).renderPostProcessing=true;UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam).requiresDepthTexture=true;cam.fieldOfView=60;cam.nearClipPlane=.1f;cam.farClipPlane=160;
            cam.transform.position=new Vector3(19.5f,3.8f,1);cam.transform.LookAt(new Vector3(27,.5f,10));
            var target=new RenderTexture(1280,720,24);target.Create();
            var request=new UnityEngine.Rendering.Universal.UniversalRenderPipeline.SingleCameraRequest{destination=target};
            UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,request);
            var previous=RenderTexture.active;RenderTexture.active=target;var texture=new Texture2D(1280,720,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();File.WriteAllBytes("Assets/Resources/LevelPreview.png",texture.EncodeToPNG());
            RenderTexture.active=previous;Object.DestroyImmediate(texture);target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(go);AssetDatabase.ImportAsset("Assets/Resources/LevelPreview.png",ImportAssetOptions.ForceSynchronousImport);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Menu resources prepared: animated backdrop and level preview.");
    }
}


