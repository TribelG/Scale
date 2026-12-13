using UnityEngine;

public class ManipulatorView : MonoBehaviour
{
    public Transform muzzle,model;
    public UnityEngine.Camera weaponCamera;
    public AudioClip[] footsteps;
    Camera controller; CharacterController body; AudioSource steps;
    LineRenderer beam,core; Vector3 previous,rest; float distance,bob;
    Material beamMat,coreMat;
    void Start(){controller=GetComponent<Camera>();body=GetComponentInParent<CharacterController>();steps=gameObject.AddComponent<AudioSource>();steps.spatialBlend=0;steps.volume=.015f;previous=body?body.transform.position:transform.position;rest=model.localPosition;
        beamMat=new Material(Shader.Find("Universal Render Pipeline/Lit"));beamMat.SetColor("_BaseColor",new Color(.06f,.65f,1));beamMat.EnableKeyword("_EMISSION");beamMat.SetColor("_EmissionColor",new Color(.06f,.65f,1)*2);coreMat=new Material(beamMat);coreMat.SetColor("_BaseColor",new Color(.65f,.95f,1));coreMat.SetColor("_EmissionColor",new Color(.65f,.95f,1)*3);beam=Line("Gravity beam",beamMat,.025f);core=Line("Beam core",coreMat,.007f);
    }
    LineRenderer Line(string name,Material mat,float width){var go=new GameObject(name);go.transform.SetParent(transform,false);var l=go.AddComponent<LineRenderer>();l.sharedMaterial=mat;l.positionCount=20;l.widthMultiplier=width;l.numCapVertices=6;l.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;l.enabled=false;return l;}
    void LateUpdate(){if(weaponCamera){weaponCamera.fieldOfView=GetComponent<UnityEngine.Camera>().fieldOfView;weaponCamera.enabled=!GameFlow.GameplayBlocked&&!controller.IsDying;}if(!body)body=GetComponentInParent<CharacterController>();if(!body)return;Vector3 pos=body.transform.position;float moved=Vector3.ProjectOnPlane(pos-previous,Vector3.up).magnitude;previous=pos;
        bool walking=!GameFlow.GameplayBlocked&&!controller.IsDying&&body.isGrounded&&moved>.001f&&moved<.5f;
        if(walking){distance+=moved;bob+=moved*8;if(distance>.0f+(body.velocity.magnitude>5?2.85f:2.4f)){distance=0;if(footsteps.Length>0){steps.pitch=Random.Range(.94f,1.08f);steps.PlayOneShot(footsteps[Random.Range(0,footsteps.Length)]);}}}else distance=0;
        model.localPosition=Vector3.Lerp(model.localPosition,rest+(walking?new Vector3(Mathf.Sin(bob)*.007f,Mathf.Cos(bob*2)*.006f,0):Vector3.zero),1-Mathf.Exp(-12*Time.deltaTime));
        var held=controller.HeldItem;bool active=held&&!held.IsDissolving&&!GameFlow.GameplayBlocked;beam.enabled=core.enabled=active;model.gameObject.SetActive(!GameFlow.GameplayBlocked&&!controller.IsDying);if(!active)return;
        Vector3 start=muzzle.position,end=held.GetComponent<Collider>().ClosestPoint(start);
        for(int i=0;i<20;i++){float t=i/19f;Vector3 p=Vector3.Lerp(start,end,t)+transform.up*(Mathf.Sin(t*Mathf.PI)*Mathf.Sin(t*18-Time.time*12)*.018f);beam.SetPosition(i,p);core.SetPosition(i,p);}
    }
    void OnDestroy(){if(beamMat)Destroy(beamMat);if(coreMat)Destroy(coreMat);}
}





