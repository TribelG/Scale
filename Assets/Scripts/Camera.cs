using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(UnityEngine.Camera))]
public class Camera : MonoBehaviour
{
    public float movementSpeed=4,fastSpeed=6,mouseSensitivity=.09f;
    public float objectRotationSensitivity=.25f;
    public float eyeHeight=2,jumpHeight=1.1f,interactionDistance=5;
    float holdDistance=3f;
    const float MinHoldDistance=1.5f, MaxHoldDistance=4f;
    CharacterController player;
    float yaw,pitch,vertical;
    Vector3 spawn;
    AcidPool[] acidPools;
    bool acidDeath; float deathFade; float spawnYaw;
    InteractableCube held,target;
    public InteractableCube HeldItem => held;
    public bool IsDying => acidDeath;
    bool skipMouse;
    ComplaintButton complaintTarget;
    void Start(){
        acidPools=FindObjectsByType<AcidPool>(FindObjectsSortMode.None);

        foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None)){
            string n=t.name.ToLowerInvariant();
            if((n.StartsWith("cube ")||n=="mini cube"||n=="giga cube"||n=="mega most(bridge)"||n=="board"||n=="доска")&&t.GetComponent<Collider>()&&!t.GetComponent<InteractableCube>())t.gameObject.AddComponent<InteractableCube>();
        }
        var doors=new List<Transform>();foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.StartsWith("Door leaf"))doors.Add(t);
        foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.ToLowerInvariant()=="button"&&t.GetComponent<Collider>()){var button=t.GetComponent<PressureButton>();if(!button)button=t.gameObject.AddComponent<PressureButton>();button.Configure(doors.ToArray());}
        var body=new GameObject("Player");body.transform.position=new Vector3(transform.position.x,0,transform.position.z);yaw=transform.eulerAngles.y;
        // Start below the ceiling so an enclosed level spawns the player on its floor.
        Vector3 floorProbe=transform.position+Vector3.up*.25f;
        if(Physics.Raycast(floorProbe,Vector3.down,out var hit,100,~0,QueryTriggerInteraction.Ignore))body.transform.position=hit.point+Vector3.up*.03f;
        spawn=body.transform.position;spawnYaw=yaw;player=body.AddComponent<CharacterController>();player.height=2.2f;player.radius=.3f;player.center=new Vector3(0,1.1f,0);player.stepOffset=.3f;
        transform.SetParent(body.transform,true);transform.localPosition=Vector3.up*eyeHeight;GetComponent<UnityEngine.Camera>().orthographic=false;Capture();
    }
    void Capture(){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;skipMouse=true;}
    void OnDisable(){Drop();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    void Drop(){if(held){if(!held.IsDissolving){held.Body.isKinematic=false;held.Body.useGravity=true;}held=null;}}
    void Update(){if(!player || GameFlow.GameplayBlocked)return;
        if(!acidDeath)foreach(var pool in acidPools)if(pool && pool.ContainsFeet(new Vector3(player.bounds.center.x,player.bounds.min.y,player.bounds.center.z))){DieInAcid();return;}
        var k=Keyboard.current;var m=Mouse.current;if(k==null||m==null)return;
        if(acidDeath){MoveDuringAcidDeath(k,m);return;}
        if(k.escapeKey.wasPressedThisFrame){return;}
        if(Cursor.lockState!=CursorLockMode.Locked){if(m.leftButton.wasPressedThisFrame)Capture();return;}
        if(!skipMouse){var d=m.delta.ReadValue();if(held && k.rKey.isPressed){RotateHeld(d);}else{yaw+=d.x*mouseSensitivity;pitch=Mathf.Clamp(pitch-d.y*mouseSensitivity,-85,85);}}skipMouse=false;
        player.transform.rotation=Quaternion.Euler(0,yaw,0);transform.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 move=Vector3.zero;if(k.wKey.isPressed)move+=player.transform.forward;if(k.sKey.isPressed)move-=player.transform.forward;if(k.dKey.isPressed)move+=player.transform.right;if(k.aKey.isPressed)move-=player.transform.right;
        if(player.isGrounded&&vertical<0)vertical=-2;if(player.isGrounded&&k.spaceKey.wasPressedThisFrame)vertical=Mathf.Sqrt(2*20*jumpHeight);vertical-=20*Time.deltaTime;
        player.Move((move.normalized*((k.leftShiftKey.isPressed||k.rightShiftKey.isPressed)?fastSpeed:movementSpeed)+Vector3.up*vertical)*Time.deltaTime);
        foreach(var pool in acidPools)if(pool && pool.ContainsFeet(player.bounds.min+new Vector3(player.bounds.extents.x,0,player.bounds.extents.z))){DieInAcid();return;}
        if(player.transform.position.y < -15){DieInAcid();return;}
        if(held && (held.IsDissolving || StandingOn(held)))Drop();
        target=FindTarget();
        if(k.eKey.wasPressedThisFrame){if(held)Drop();else if(complaintTarget){complaintTarget.Press();}else if(target && !target.IsDissolving && !StandingOn(target)){held=target;holdDistance=Mathf.Clamp(Vector3.Distance(transform.position,held.transform.position),MinHoldDistance,MaxHoldDistance);held.Body.isKinematic=true;held.Body.useGravity=false;}}
        var selected=held?held:target;
        if(selected){
            float scroll=m.scroll.ReadValue().y;
            if(scroll!=0){
                if(held && (k.leftCtrlKey.isPressed || k.rightCtrlKey.isPressed))
                    holdDistance=Mathf.Clamp(holdDistance+Mathf.Sign(scroll)*.25f,MinHoldDistance,MaxHoldDistance);
                else selected.Resize(Mathf.Sign(scroll)*.1f);
            }
        }
        if(held){Vector3 desired=transform.position+transform.forward*holdDistance;Vector3 displacement=desired-held.transform.position;var bounds=held.GetComponent<Collider>().bounds;if(displacement.magnitude>.01f){var obstacles=Physics.BoxCastAll(bounds.center,bounds.extents*.95f,displacement.normalized,Quaternion.identity,displacement.magnitude,~0,QueryTriggerInteraction.Ignore);float allowed=displacement.magnitude;foreach(var obstruction in obstacles){if(obstruction.transform.IsChildOf(held.transform)||obstruction.collider==player)continue;allowed=Mathf.Min(allowed,Mathf.Max(0,obstruction.distance-.05f));}desired=held.transform.position+displacement.normalized*allowed;}held.Body.MovePosition(Vector3.Lerp(held.transform.position,desired,1-Mathf.Exp(-15*Time.deltaTime)));}
    }
    void MoveDuringAcidDeath(Keyboard keys,Mouse mouse)
    {
        if(Cursor.lockState!=CursorLockMode.Locked)return;
        var delta=mouse.delta.ReadValue();yaw+=delta.x*mouseSensitivity;pitch=Mathf.Clamp(pitch-delta.y*mouseSensitivity,-85,85);
        player.transform.rotation=Quaternion.Euler(0,yaw,0);transform.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 movement=Vector3.zero;if(keys.wKey.isPressed)movement+=player.transform.forward;if(keys.sKey.isPressed)movement-=player.transform.forward;if(keys.dKey.isPressed)movement+=player.transform.right;if(keys.aKey.isPressed)movement-=player.transform.right;
        if(player.isGrounded&&vertical<0)vertical=-2;else vertical-=20*Time.deltaTime;
        float speed=keys.leftShiftKey.isPressed||keys.rightShiftKey.isPressed?fastSpeed:movementSpeed;
        player.Move((movement.normalized*speed+Vector3.up*vertical)*Time.deltaTime);
    }
    public void ReleaseItem(InteractableCube item){if(held==item)Drop();}
    public void DieInAcid(){if(acidDeath||!player)return;StartCoroutine(RespawnAfterAcid());}
    System.Collections.IEnumerator RespawnAfterAcid(){
        acidDeath=true;Drop();target=null;complaintTarget=null;
        for(float t=0;t<3f;t+=Time.deltaTime){deathFade=Mathf.Clamp01(t/2.5f);yield return null;}
        player.enabled=false;player.transform.position=spawn;player.transform.rotation=Quaternion.Euler(0,spawnYaw,0);player.enabled=true;
        yaw=spawnYaw;pitch=0;vertical=0;transform.localRotation=Quaternion.identity;skipMouse=true;
        foreach(var item in FindObjectsByType<InteractableCube>(FindObjectsSortMode.None))if(!item.IsDissolving)item.RestoreSpawn();
        for(float t=0;t<.4f;t+=Time.deltaTime){deathFade=1-t/.4f;yield return null;}
        deathFade=0;acidDeath=false;
    }
    bool StandingOn(InteractableCube item)
    {
        if(!player || !item)return false;
        Bounds feet=player.bounds;
        // Check the entire foot area, including the edge of a board.
        Vector3 origin=new Vector3(feet.center.x,feet.min.y+.15f,feet.center.z);
        foreach(var hit in Physics.SphereCastAll(origin,player.radius*.85f,Vector3.down,.35f,~0,QueryTriggerInteraction.Ignore))
        {
            if(hit.collider==player)continue;
            if(hit.collider.GetComponentInParent<InteractableCube>()==item && hit.normal.y>.4f)return true;
        }
        // An overlap also detects support when a cast begins inside the object.
        foreach(var collider in Physics.OverlapBox(new Vector3(feet.center.x,feet.min.y-.025f,feet.center.z),new Vector3(player.radius*.8f,.08f,player.radius*.8f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore))
            if(collider.GetComponentInParent<InteractableCube>()==item && collider.bounds.max.y<=feet.min.y+.18f)return true;
        return false;
    }
    void RotateHeld(Vector2 mouseDelta)
    {
        float horizontal=mouseDelta.x*objectRotationSensitivity;
        float verticalAngle=-mouseDelta.y*objectRotationSensitivity;
        int steps=Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(Mathf.Abs(horizontal),Mathf.Abs(verticalAngle))/3f),1,60);
        for(int step=0;step<steps;step++)
        {
            Quaternion previous=held.transform.rotation;
            held.transform.rotation=Quaternion.AngleAxis(horizontal/steps,Vector3.up)*Quaternion.AngleAxis(verticalAngle/steps,transform.right)*previous;
            Physics.SyncTransforms();
            bool blocked=false;
            foreach(var own in held.GetComponentsInChildren<Collider>())
            {
                if(own.isTrigger)continue;
                foreach(var other in Physics.OverlapBox(own.bounds.center,own.bounds.extents,Quaternion.identity,~0,QueryTriggerInteraction.Ignore))
                {
                    if(other.transform.IsChildOf(held.transform))continue;
                    if(Physics.ComputePenetration(own,own.transform.position,own.transform.rotation,other,other.transform.position,other.transform.rotation,out _,out float depth)&&depth>.01f){blocked=true;break;}
                }
                if(blocked)break;
            }
            if(blocked){held.transform.rotation=previous;Physics.SyncTransforms();break;}
        }
    }
    InteractableCube FindTarget()
    {
        complaintTarget=null;
        // The visual center and the physics ray use the same camera projection.
        Physics.SyncTransforms();
        var ray=GetComponent<UnityEngine.Camera>().ViewportPointToRay(new Vector3(.5f,.5f,0));
        var hits=Physics.RaycastAll(ray,interactionDistance,~0,QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));
        foreach(var hit in hits)
        {
            if(hit.collider==player || hit.transform.IsChildOf(player.transform))continue;
            complaintTarget=hit.collider.GetComponentInParent<ComplaintButton>();
            var item=hit.collider.GetComponentInParent<InteractableCube>();return item && !item.IsDissolving?item:null;
        }
        return null;
    }
    void OnGUI(){if(GameFlow.GameplayBlocked)return;if(acidDeath){var old=GUI.color;GUI.color=new Color(.55f,.008f,.003f,deathFade*.9f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;return;}var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=24};style.normal.textColor=target||held||complaintTarget?Color.yellow:Color.white;GUI.Label(new Rect(Screen.width/2f-12,Screen.height/2f-12,24,24),"+",style);style.fontSize=16;GUI.Label(new Rect(0,Screen.height-90,Screen.width,55),held?"E — положить   |   Колесо — размер   |   R + мышь — вращать\nCtrl + колесо — приблизить / отдалить":complaintTarget?"E — подать жалобу":target?"E — взять   |   Колесо — размер":"WASD — движение   |   Space — прыжок   |   Esc — пауза",style);if(!held && !target && !complaintTarget){style.normal.textColor=Color.white;GUI.Label(new Rect(0,Screen.height-35,Screen.width,30),"Shift — бег",style);}}
}


















