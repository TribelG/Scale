using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System;

public static class AcidSetup
{
    public static void Build(){Prepare();WindowsBuild.Build();}
    public static void Prepare(){
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Blockout.unity");
        var zone=GameObject.Find("Zone 2");var a=GameObject.Find("first floor").GetComponent<Renderer>().bounds;var b=GameObject.Find("second floor").GetComponent<Renderer>().bounds;
        float left=Mathf.Min(a.max.x,b.max.x),right=Mathf.Max(a.min.x,b.min.x);float z0=Mathf.Max(a.min.z,b.min.z),z1=Mathf.Min(a.max.z,b.max.z);float surface=Mathf.Min(a.max.y,b.max.y)-.65f;
        var old=GameObject.Find("Acid basin");if(old)UnityEngine.Object.DestroyImmediate(old);
        var root=new GameObject("Acid basin");root.transform.SetParent(zone.transform,true);root.transform.position=new Vector3((left+right)/2,surface,(z0+z1)/2);
        var trigger=root.AddComponent<BoxCollider>();trigger.isTrigger=true;trigger.size=new Vector3(right-left,3,z1-z0);trigger.center=Vector3.down*1.48f;var rb=root.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;
        var pool=root.AddComponent<AcidPool>();
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Acid/Liquid.mat");if(!mat){mat=new Material(Shader.Find("Industrial/AcidLiquid"));AssetDatabase.CreateAsset(mat,"Assets/Acid/Liquid.mat");}
        mat.SetColor("_Deep",new Color(.012f,.045f,.009f,1));mat.SetColor("_Light",new Color(.045f,.14f,.018f,1));EditorUtility.SetDirty(mat);
        var mesh=new Mesh();int nx=48,nz=96;var verts=new Vector3[(nx+1)*(nz+1)];var normals=new Vector3[verts.Length];var uv=new Vector2[verts.Length];var tris=new int[nx*nz*6];int t=0;
        for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++){int i=z*(nx+1)+x;verts[i]=new Vector3((x/(float)nx-.5f)*(right-left),0,(z/(float)nz-.5f)*(z1-z0));normals[i]=Vector3.up;uv[i]=new Vector2(x/(float)nx,z/(float)nz);if(x<nx&&z<nz){tris[t++]=i;tris[t++]=i+nx+1;tris[t++]=i+1;tris[t++]=i+1;tris[t++]=i+nx+1;tris[t++]=i+nx+2;}}
        mesh.vertices=verts;mesh.normals=normals;mesh.uv=uv;mesh.triangles=tris;mesh.RecalculateBounds();var existing=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Acid/Surface.asset");if(existing){EditorUtility.CopySerialized(mesh,existing);UnityEngine.Object.DestroyImmediate(mesh);mesh=existing;}else AssetDatabase.CreateAsset(mesh,"Assets/Acid/Surface.asset");
        var liquid=new GameObject("Acid surface");liquid.transform.SetParent(root.transform,false);liquid.AddComponent<MeshFilter>().sharedMesh=mesh;liquid.AddComponent<MeshRenderer>().sharedMaterial=mat;
        var basinMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/IndustrialKit/Materials/Cladding_Carbon.mat");
        void Block(string name,Vector3 position,Vector3 size){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(root.transform,false);go.transform.localPosition=position;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=basinMaterial;}
        float w=right-left,d=z1-z0;Block("Basin bottom",new Vector3(0,-2.8f,0),new Vector3(w,.3f,d));Block("Basin side A",new Vector3(-w/2-.08f,-1.4f,0),new Vector3(.16f,2.8f,d));Block("Basin side B",new Vector3(w/2+.08f,-1.4f,0),new Vector3(.16f,2.8f,d));
        Block("Basin end A",new Vector3(0,-1.4f,-d/2),new Vector3(w,2.8f,.15f));Block("Basin end B",new Vector3(0,-1.4f,d/2),new Vector3(w,2.8f,.15f));
        GenerateImpactAudio();
        AssetDatabase.ImportAsset("Assets/Acid/CubeSplash.wav",ImportAssetOptions.ForceSynchronousImport);AssetDatabase.ImportAsset("Assets/Acid/DissolveHiss.wav",ImportAssetOptions.ForceSynchronousImport);pool.splashSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Acid/CubeSplash.wav");pool.dissolveSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Acid/DissolveHiss.wav");
        GenerateSound();AssetDatabase.ImportAsset("Assets/Acid/LiquidLoop.wav",ImportAssetOptions.ForceSynchronousImport);pool.ambience=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Acid/LiquidLoop.wav");
        var pm=AssetDatabase.LoadAssetAtPath<Material>("Assets/Acid/Particles.mat");if(!pm){pm=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));pm.SetFloat("_Surface",1);pm.SetFloat("_Blend",0);pm.SetFloat("_SrcBlend",5);pm.SetFloat("_DstBlend",10);pm.SetFloat("_ZWrite",0);pm.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");pm.renderQueue=3000;AssetDatabase.CreateAsset(pm,"Assets/Acid/Particles.mat");}var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);
        var pixels=new Color[4096];for(int y=0;y<64;y++)for(int x=0;x<64;x++){float radius=Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f))/31.5f;float alpha=1-Mathf.SmoothStep(.35f,1,radius);pixels[y*64+x]=new Color(1,1,1,alpha);}
        tex.SetPixels(pixels);tex.Apply();File.WriteAllBytes("Assets/Acid/Atom.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);AssetDatabase.ImportAsset("Assets/Acid/Atom.png",ImportAssetOptions.ForceSynchronousImport);
        pm.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Acid/Atom.png"));EditorUtility.SetDirty(pm);pool.particleMaterial=pm;
        pool.bubbleSounds=new AudioClip[4];for(int i=0;i<4;i++){string clipPath="Assets/Acid/Bubble"+i+".wav";AssetDatabase.ImportAsset(clipPath,ImportAssetOptions.ForceSynchronousImport);pool.bubbleSounds[i]=AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);}
        var fragmentPath="Assets/Acid/Fragments.mat";var fm=AssetDatabase.LoadAssetAtPath<Material>(fragmentPath);if(!fm){fm=new Material(Shader.Find("Universal Render Pipeline/Particles/Simple Lit"));AssetDatabase.CreateAsset(fm,fragmentPath);}fm.SetColor("_BaseColor",Color.white);fm.enableInstancing=true;EditorUtility.SetDirty(fm);pool.fragmentMaterial=fm;
        var ripplePath="Assets/Acid/Ripples.mat";var rm=AssetDatabase.LoadAssetAtPath<Material>(ripplePath);if(!rm){rm=new Material(Shader.Find("Universal Render Pipeline/Unlit"));AssetDatabase.CreateAsset(rm,ripplePath);}rm.SetFloat("_Surface",1);rm.SetFloat("_SrcBlend",5);rm.SetFloat("_DstBlend",10);rm.SetFloat("_ZWrite",0);rm.SetFloat("_Cull",0);rm.SetColor("_BaseColor",new Color(.23f,.4f,.08f,.5f));rm.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");rm.renderQueue=3000;EditorUtility.SetDirty(rm);pool.rippleMaterial=rm;
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("Acid basin ready: width="+w+", length="+d);
    }
    static void GenerateImpactAudio(){
        int rate=22050;var random=new System.Random(294);var splash=new float[(int)(rate*.5f)];float low=0;
        for(int i=0;i<splash.Length;i++){float t=i/(float)rate;float noise=(float)random.NextDouble()*2-1;low=low*.72f+noise*.28f;float envelope=(1-Mathf.Exp(-t*190))*Mathf.Exp(-t*13);splash[i]=low*envelope*.65f;
            // Small, separate water transients following the initial impact.
            foreach(float delay in new[]{.035f,.095f,.17f}){float u=t-delay;if(u>=0&&u<.1f)splash[i]+=Mathf.Sin(2*Mathf.PI*(540*u-900*u*u))*(1-Mathf.Exp(-u*300))*Mathf.Exp(-u*55)*.05f;}}
        WriteWave("Assets/Acid/CubeSplash.wav",splash,rate);
        var hiss=new float[rate*2];float filter=0;
        for(int i=0;i<hiss.Length;i++){float noise=(float)random.NextDouble()*2-1;filter=filter*.88f+noise*.12f;hiss[i]=(noise-filter)*.17f;}
        int fade=rate/20;for(int i=0;i<fade;i++)hiss[hiss.Length-fade+i]=Mathf.Lerp(hiss[hiss.Length-fade+i],hiss[i],i/(float)fade);
        WriteWave("Assets/Acid/DissolveHiss.wav",hiss,rate);
    }
    static void GenerateSound(){
        int rate=22050;WriteWave("Assets/Acid/LiquidLoop.wav",new float[rate],rate);
        var random=new System.Random(5341);
        for(int variant=0;variant<4;variant++){
            float duration=.1f+variant*.012f;var clip=new float[(int)(rate*.22f)];float phase=0,noise=0;
            for(int i=0;i<clip.Length;i++){
                float t=i/(float)rate;float u=t/duration;if(u>=1)break;
                // A short, damped cavity pop: no harmonics, quacking modulation or continuous water noise.
                float envelope=(1-Mathf.Exp(-u*100))*Mathf.Exp(-u*8)*(1-u);
                float frequency=(520+variant*85)*(1+.3f*Mathf.Exp(-u*16));phase+=2*Mathf.PI*frequency/rate;
                noise=noise*.4f+((float)random.NextDouble()*2-1)*.6f;
                float air=noise*Mathf.Exp(-u*32)*.1f;
                clip[i]=.32f*(Mathf.Sin(phase)*envelope+air);
            }
            WriteWave("Assets/Acid/Bubble"+variant+".wav",clip,rate);
        }
    }    static void WriteWave(string path,float[] samples,int rate){using(var stream=new BinaryWriter(File.Create(path))){stream.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));stream.Write(36+samples.Length*2);stream.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));stream.Write(16);stream.Write((short)1);stream.Write((short)1);stream.Write(rate);stream.Write(rate*2);stream.Write((short)2);stream.Write((short)16);stream.Write(System.Text.Encoding.ASCII.GetBytes("data"));stream.Write(samples.Length*2);foreach(float sample in samples)stream.Write((short)(Mathf.Clamp(sample,-1,1)*30000));}}
}



