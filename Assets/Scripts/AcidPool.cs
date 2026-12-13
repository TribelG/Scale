using UnityEngine;
using System.Collections.Generic;

public class AcidPool : MonoBehaviour
{
    public AudioClip ambience;
    public AudioClip splashSound,dissolveSound;
    public AudioClip[] bubbleSounds;
    public Material particleMaterial,fragmentMaterial,rippleMaterial;
    readonly HashSet<InteractableCube> active=new HashSet<InteractableCube>();
    BoxCollider volume;
    Transform[] bubbles,ripples;
    float[] birth,life,radius;
    AudioSource[] emitters;
    float nextSound;
    Material bubbleMaterial;
    Mesh ringMesh;
    MaterialPropertyBlock block;
    void Start(){volume=GetComponent<BoxCollider>();
        var audio=gameObject.AddComponent<AudioSource>();audio.clip=ambience;audio.loop=true;audio.spatialBlend=1;audio.minDistance=7;audio.maxDistance=40;audio.rolloffMode=AudioRolloffMode.Linear;audio.volume=0;audio.playOnAwake=false;audio.Stop();nextSound=Time.time+Random.Range(3f,6f);
        emitters=new AudioSource[4];for(int i=0;i<4;i++){var go=new GameObject("Bubble sound");go.transform.SetParent(transform,false);emitters[i]=go.AddComponent<AudioSource>();emitters[i].spatialBlend=1;emitters[i].minDistance=4;emitters[i].maxDistance=28;emitters[i].rolloffMode=AudioRolloffMode.Linear;}
        bubbleMaterial=new Material(Shader.Find("Universal Render Pipeline/Lit"));bubbleMaterial.color=new Color(.065f,.19f,.018f);bubbleMaterial.SetFloat("_Smoothness",.8f);bubbleMaterial.enableInstancing=true;
        ringMesh=Ring();block=new MaterialPropertyBlock();int count=56;bubbles=new Transform[count];ripples=new Transform[count];birth=new float[count];life=new float[count];radius=new float[count];
        for(int i=0;i<count;i++){var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);sphere.name="Acid bubble";Destroy(sphere.GetComponent<Collider>());sphere.transform.SetParent(transform,true);sphere.GetComponent<Renderer>().sharedMaterial=bubbleMaterial;bubbles[i]=sphere.transform;
            var ring=new GameObject("Bubble ripple");ring.transform.SetParent(transform,true);ring.AddComponent<MeshFilter>().sharedMesh=ringMesh;ring.AddComponent<MeshRenderer>().sharedMaterial=rippleMaterial;ripples[i]=ring.transform;ResetBubble(i);birth[i]-=Random.Range(0,life[i]);}
    }
    void ResetBubble(int i){var b=volume.bounds;birth[i]=Time.time;life[i]=Random.Range(2.2f,5.5f);radius[i]=Random.Range(.2f,.48f);bubbles[i].position=new Vector3(Random.Range(b.min.x+.4f,b.max.x-.4f),transform.position.y-.035f,Random.Range(b.min.z+.4f,b.max.z-.4f));ripples[i].position=bubbles[i].position+Vector3.up*.067f;}
    void Update(){if(GameFlow.GameplayBlocked)return;
        for(int i=0;i<bubbles.Length;i++){float phase=(Time.time-birth[i])/life[i];if(phase>=1){ResetBubble(i);phase=0;}
            float growth=phase<.65f?Mathf.SmoothStep(0,1,phase/.65f):0;bubbles[i].localScale=new Vector3(radius[i]*growth,radius[i]*growth*.65f,radius[i]*growth);
            float ring=Mathf.Clamp01((phase-.65f)/.35f);ripples[i].localScale=Vector3.one*radius[i]*Mathf.Lerp(.4f,3.8f,ring);block.SetColor("_BaseColor",new Color(.23f,.4f,.08f,phase>.65f?(1-ring)*.5f:0));ripples[i].GetComponent<Renderer>().SetPropertyBlock(block);
        }
        if(Time.time>=nextSound&&bubbleSounds!=null&&bubbleSounds.Length>0){var source=emitters[Random.Range(0,emitters.Length)];source.transform.position=bubbles[Random.Range(0,bubbles.Length)].position;source.pitch=Random.Range(.94f,1.06f);source.PlayOneShot(bubbleSounds[Random.Range(0,bubbleSounds.Length)],Random.Range(.25f,.42f));nextSound=Time.time+Random.Range(3.5f,7f);}
    }
    void FixedUpdate(){if(volume==null||GameFlow.GameplayBlocked)return;var b=volume.bounds;foreach(var c in Physics.OverlapBox(b.center,b.extents,Quaternion.identity,~0,QueryTriggerInteraction.Ignore))Touch(c);}
    public bool ContainsFeet(Vector3 feet){if(!volume)volume=GetComponent<BoxCollider>();var b=volume.bounds;return feet.x>b.min.x&&feet.x<b.max.x&&feet.z>b.min.z&&feet.z<b.max.z&&feet.y<=b.max.y+.06f&&feet.y>=b.min.y;}
    void OnTriggerEnter(Collider other){Touch(other);}
    void Touch(Collider other){if(GameFlow.GameplayBlocked || !volume || !other.bounds.Intersects(volume.bounds))return;var controller=other.GetComponent<CharacterController>();if(controller){var camera=FindFirstObjectByType<Camera>();if(camera&&camera.transform.IsChildOf(controller.transform))camera.DieInAcid();return;}var item=other.GetComponentInParent<InteractableCube>();if(item&&!item.IsDissolving&&active.Add(item)){StartCoroutine(Impact(item,other.bounds));StartCoroutine(AcidBreakup.Run(item,fragmentMaterial,()=>active.Remove(item)));}}
    System.Collections.IEnumerator Impact(InteractableCube item,Bounds bounds)
    {
        var center=volume.bounds;Vector3 point=new Vector3(Mathf.Clamp(bounds.center.x,center.min.x+.1f,center.max.x-.1f),transform.position.y+.04f,Mathf.Clamp(bounds.center.z,center.min.z+.1f,center.max.z-.1f));
        var root=new GameObject("Acid impact");root.transform.position=point;
        var splash=root.AddComponent<AudioSource>();splash.spatialBlend=1;splash.minDistance=3;splash.maxDistance=24;splash.rolloffMode=AudioRolloffMode.Linear;splash.playOnAwake=false;
        if(splashSound)splash.PlayOneShot(splashSound,.48f);
        var fizz=root.AddComponent<AudioSource>();fizz.clip=dissolveSound;fizz.loop=true;fizz.spatialBlend=1;fizz.minDistance=3;fizz.maxDistance=18;fizz.rolloffMode=AudioRolloffMode.Linear;fizz.volume=0;if(dissolveSound)fizz.Play();
        var ring=new GameObject("Impact ripple");ring.transform.SetParent(root.transform,false);ring.AddComponent<MeshFilter>().sharedMesh=ringMesh;var ringRenderer=ring.AddComponent<MeshRenderer>();ringRenderer.sharedMaterial=rippleMaterial;
        var droplets=new GameObject("Impact droplets");droplets.transform.SetParent(root.transform,false);var ps=droplets.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.loop=false;main.simulationSpace=ParticleSystemSimulationSpace.World;main.startLifetime=new ParticleSystem.MinMaxCurve(.4f,.8f);main.startSize=new ParticleSystem.MinMaxCurve(.035f,.075f);main.gravityModifier=1;main.maxParticles=40;
        var emission=ps.emission;emission.enabled=false;var shape=ps.shape;shape.enabled=false;ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=particleMaterial;
        var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));ps.Play();
        float footprint=Mathf.Clamp(Mathf.Max(bounds.size.x,bounds.size.z)*.22f,.2f,.65f);
        for(int i=0;i<28;i++){float angle=Random.Range(0,Mathf.PI*2);var direction=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));ps.Emit(new ParticleSystem.EmitParams{position=point+direction*Random.Range(.05f,footprint),velocity=direction*Random.Range(.4f,1.1f)+Vector3.up*Random.Range(1.2f,2.4f),startColor=new Color(.14f,.38f,.045f,.85f)},1);}
        var props=new MaterialPropertyBlock();float elapsed=0;
        while(elapsed<3.6f){elapsed+=Time.deltaTime;float ringTime=Mathf.Clamp01(elapsed/1.1f);ring.transform.localScale=Vector3.one*Mathf.Lerp(footprint,footprint*4.5f,ringTime);props.SetColor("_BaseColor",new Color(.25f,.42f,.08f,(1-ringTime)*.65f));ringRenderer.SetPropertyBlock(props);
            fizz.mute=GameFlow.GameplayBlocked;fizz.volume=.13f*Mathf.SmoothStep(0,1,elapsed/.2f)*Mathf.Clamp01((3.6f-elapsed)/.9f);
            if(item)fizz.transform.position=new Vector3(item.transform.position.x,point.y,item.transform.position.z);
            yield return null;
        }
        fizz.Stop();Destroy(root);
    }
    static Mesh Ring(){var mesh=new Mesh();int n=48;var v=new Vector3[n*2];var tri=new int[n*6];for(int i=0;i<n;i++){float a=i*2*Mathf.PI/n;v[i*2]=new Vector3(Mathf.Cos(a)*.5f,0,Mathf.Sin(a)*.5f);v[i*2+1]=v[i*2]*.94f;int next=(i+1)%n;int j=i*6;tri[j]=i*2;tri[j+1]=next*2;tri[j+2]=i*2+1;tri[j+3]=i*2+1;tri[j+4]=next*2;tri[j+5]=next*2+1;}mesh.vertices=v;mesh.triangles=tri;mesh.RecalculateNormals();return mesh;}
    void OnDestroy(){if(bubbleMaterial)Destroy(bubbleMaterial);if(ringMesh)Destroy(ringMesh);}
}



