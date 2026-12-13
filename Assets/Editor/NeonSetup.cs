using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using System.Collections.Generic;

public static class NeonSetup
{
    public static void Build(){Prepare();MenuBuild.Prepare();WindowsBuild.Build();}
    public static void Prepare(){
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Blockout.unity");
        var existing=GameObject.Find("Neon atmosphere");if(existing)Object.DestroyImmediate(existing);
        foreach(var root in scene.GetRootGameObjects())foreach(var light in root.GetComponentsInChildren<Light>(true))if(light.type==LightType.Directional)light.enabled=false;
        foreach(var root in scene.GetRootGameObjects())foreach(var v in root.GetComponentsInChildren<Volume>(true))v.enabled=false;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.22f,.26f,.32f);RenderSettings.ambientIntensity=1;
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new Color(.022f,.038f,.055f);RenderSettings.fogDensity=.012f;RenderSettings.reflectionIntensity=.18f;
        var container=new GameObject("Neon atmosphere"); var ambient=new SphericalHarmonicsL2(); ambient.AddAmbientLight(new Color(.16f,.2f,.3f)); RenderSettings.ambientProbe=ambient; var bounce=new GameObject("Soft blue bounce"); bounce.transform.SetParent(container.transform); bounce.transform.rotation=Quaternion.Euler(65,25,0); var bounceLight=bounce.AddComponent<Light>(); bounceLight.type=LightType.Directional; bounceLight.color=new Color(.4f,.55f,.85f); bounceLight.intensity=.45f; bounceLight.shadows=LightShadows.None;
        Material Material(string name,Color color,float metallic=0,float emission=0){string path="Assets/Neon/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",.35f);if(emission>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*emission);}EditorUtility.SetDirty(m);return m;}
        var roof=Material("Ceiling_Graphite",new Color(.055f,.07f,.085f),.2f);var frame=Material("Fixture_Housing",new Color(.025f,.035f,.045f),.6f);
        var cyan=Material("Neon_Ice",new Color(.045f,.65f,1),.1f,5);var violet=Material("Neon_Violet",new Color(.55f,.09f,.95f),.1f,3.8f);var amber=Material("Neon_Amber",new Color(1,.38f,.06f),.1f,3.8f);
        GameObject Box(string name,Vector3 position,Vector3 size,Material material,Transform parent,bool solid){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,true);g.transform.position=position;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=material;if(!solid)Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
        Material Haze(string name,Color color){string path="Assets/Neon/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(!m){m=new Material(Shader.Find("Industrial/NeonHaze"));AssetDatabase.CreateAsset(m,path);}m.SetColor("_Color",color);m.SetFloat("_Density",.12f);EditorUtility.SetDirty(m);return m;}
        var blueHaze=Haze("Ice_Haze",new Color(.12f,.4f,.7f));var purpleHaze=Haze("Violet_Haze",new Color(.5f,.07f,.45f));
        var warmHaze=Haze("Amber_Haze",new Color(.55f,.13f,.025f)); float ceiling=14.2f;
        for(int zone=0;zone<3;zone++){
            var group=new GameObject("Room "+(zone+1)+" lighting");group.transform.SetParent(container.transform,false);float x=zone*18+9;
            Box("Ceiling - room "+(zone+1),new Vector3(x,ceiling,9),new Vector3(18.5f,.4f,18.5f),roof,group.transform,true);
            foreach(float dx in new[]{-6f,0,6f})Box("Ceiling rib",new Vector3(x+dx,ceiling-.3f,9),new Vector3(.13f,.24f,18),frame,group.transform,false);
            var key=new GameObject("Ceiling soft spot");key.transform.SetParent(group.transform);key.transform.position=new Vector3(x-2,11.8f,7);key.transform.rotation=Quaternion.Euler(90,0,0);var spot=key.AddComponent<Light>();spot.type=LightType.Spot;spot.spotAngle=100;spot.innerSpotAngle=65;spot.range=18;spot.intensity=500;spot.color=new Color(.35f,.62f,.9f);spot.shadows=LightShadows.Soft;spot.shadowStrength=.75f;
            var fill=new GameObject("Low room fill");fill.transform.SetParent(group.transform);fill.transform.position=new Vector3(x+3,zone==2?7.5f:4.5f,11.5f);var light=fill.AddComponent<Light>();light.type=LightType.Point;light.color=new Color(.5f,.6f,.75f);light.intensity=40;light.range=13;light.shadows=LightShadows.None;
        }
        void Strip(string name,float x,float y,float z,float length,Material m,Color color){
            var g=new GameObject(name);g.transform.SetParent(container.transform,false);
            Box("Recess housing",new Vector3(x,y,z),new Vector3(length+.18f,.22f,.15f),frame,g.transform,false);
            Box("Neon tube",new Vector3(x,y,z+(z<9?.08f:-.08f)),new Vector3(length,.065f,.07f),m,g.transform,false);
            for(int j=0;j<2;j++){var lamp=new GameObject("Wall glow");lamp.transform.SetParent(g.transform);lamp.transform.position=new Vector3(x+length*(j==0?-.25f:.25f),y,z+(z<9?.8f:-.8f));var l=lamp.AddComponent<Light>();l.type=LightType.Point;l.color=color;l.intensity=35;l.range=13;l.shadows=LightShadows.None;}
            Box("Soft light haze",new Vector3(x,y-1f,z+(z<9?4f:-4f)),new Vector3(length+4f,8f,10f),m==violet?purpleHaze:m==amber?warmHaze:blueHaze,g.transform,false);
        }
        Strip("01 - long cyan left",5,3.8f,.12f,6,cyan,new Color(.06f,.65f,1));
        Strip("01 - high violet right",12.2f,7.6f,17.88f,3,violet,new Color(.5f,.12f,1));
        Strip("01 - short amber",15.5f,2.8f,17.88f,1.4f,amber,new Color(1,.3f,.04f));
        Strip("02 - cyan over basin",26,5,.12f,5.5f,cyan,new Color(.05f,.65f,1));
        Strip("02 - violet offset",33.5f,3.8f,17.88f,2.7f,violet,new Color(.5f,.1f,1));
        Strip("02 - upper cyan",20.5f,8,17.88f,2.2f,cyan,new Color(.08f,.65f,1));
        Strip("03 - low cyan",40,3.9f,.12f,4.8f,cyan,new Color(.06f,.65f,1));
        Strip("03 - violet above platform",49.5f,10.5f,17.88f,4.5f,violet,new Color(.5f,.1f,1));
        Strip("03 - amber exit accent",51.5f,7.8f,.12f,1.6f,amber,new Color(1,.35f,.05f));
        var grading=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Neon/NeonGrade.asset");if(!grading){grading=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(grading,"Assets/Neon/NeonGrade.asset");}
        foreach(var c in grading.components)Object.DestroyImmediate(c,true);grading.components.Clear();
        var bloom=grading.Add<Bloom>(true);bloom.intensity.Override(.65f);bloom.threshold.Override(.95f);bloom.scatter.Override(.65f);bloom.highQualityFiltering.Override(true);
        var tone=grading.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.ACES);
        var colors=grading.Add<ColorAdjustments>(true);colors.postExposure.Override(.2f);colors.contrast.Override(8);colors.saturation.Override(-5);
        var vignette=grading.Add<Vignette>(true);vignette.intensity.Override(.2f);vignette.smoothness.Override(.65f);
        foreach(var c in grading.components)AssetDatabase.AddObjectToAsset(c,grading);EditorUtility.SetDirty(grading);
        var vg=new GameObject("Neon color and bloom");vg.transform.SetParent(container.transform);var volume=vg.AddComponent<Volume>();volume.isGlobal=true;volume.priority=20;volume.sharedProfile=grading;
        foreach(var root in scene.GetRootGameObjects())foreach(var cam in root.GetComponentsInChildren<UnityEngine.Camera>(true)){cam.allowHDR=true;var data=cam.GetUniversalAdditionalCameraData();data.renderPostProcessing=true;data.requiresDepthTexture=true;}
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Verify();Capture();Debug.Log("NEON SETUP COMPLETE: roof, asymmetrical fixtures, bloom and depth-aware haze.");
    }
    static void Verify(){int roofs=0;foreach(var g in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))if(g.name.StartsWith("Ceiling - room")){roofs++;if(!g.GetComponent<Collider>())throw new System.Exception("Roof is missing collision");}if(roofs!=3)throw new System.Exception("Expected three roof sections");}
    static void Capture(){
        if(SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null)return;
        var go=new GameObject("Lighting preview");var cam=go.AddComponent<UnityEngine.Camera>();cam.enabled=false;cam.allowHDR=true;cam.fieldOfView=65;cam.nearClipPlane=.1f;cam.farClipPlane=100;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;cam.GetUniversalAdditionalCameraData().requiresDepthTexture=true;
        cam.transform.position=new Vector3(20,2.5f,2);cam.transform.LookAt(new Vector3(29,2.8f,10));
        var target=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);target.Create();RenderPipeline.SubmitRenderRequest(cam,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
        var old=RenderTexture.active;RenderTexture.active=target;var texture=new Texture2D(1280,720,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();File.WriteAllBytes("../neon-preview.png",texture.EncodeToPNG());RenderTexture.active=old;Object.DestroyImmediate(texture);target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(go);
    }
}



