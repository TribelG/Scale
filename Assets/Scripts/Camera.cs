using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(UnityEngine.Camera))]
public class Camera : MonoBehaviour
{
    [System.Serializable]
    public struct Viewpoint
    {
        public Vector3 position;
        public Vector3 rotation;
        public Viewpoint(Vector3 p, Vector3 r) {position=p; rotation=r;}
    }
    public float movementSpeed = 4f;
    public float fastSpeed = 12f;
    public float mouseSensitivity = .09f;
    public Viewpoint[] viewpoints = {
        new Viewpoint(new Vector3(2,2.5f,9),new Vector3(-7,90,0)),
        new Viewpoint(new Vector3(20,2.5f,9),new Vector3(-10,90,0)),
        new Viewpoint(new Vector3(39,2.5f,9),new Vector3(2,90,0)),
        new Viewpoint(new Vector3(27,40,-25),new Vector3(50,0,0))
    };
    float yaw, pitch;
    bool resetMouse;
    CursorLockMode oldLock;
    bool oldVisible;
    void OnEnable() {
        oldLock=Cursor.lockState; oldVisible=Cursor.visible;
        ReadRotation(); CaptureMouse();
    }
    void OnDisable() {Cursor.lockState=oldLock; Cursor.visible=oldVisible;}
    void ReadRotation() {
        yaw=transform.eulerAngles.y;
        pitch=Mathf.DeltaAngle(0,transform.eulerAngles.x);
    }
    void CaptureMouse() {Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false; resetMouse=true;}
    void OnApplicationFocus(bool focused) {if(!focused){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;} resetMouse=true;}
    public void SetView(int index) {
        if(viewpoints==null || index<0 || index>=viewpoints.Length)return;
        transform.SetPositionAndRotation(viewpoints[index].position,Quaternion.Euler(viewpoints[index].rotation));
        ReadRotation(); resetMouse=true;
    }
    void Update() {
        var keys=Keyboard.current; var mouse=Mouse.current;
        if(keys==null)return;
        if(keys.escapeKey.wasPressedThisFrame) {Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        if(mouse!=null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState!=CursorLockMode.Locked)CaptureMouse();
        if(keys.f4Key.wasPressedThisFrame)SetView(3);
        else if(keys.f3Key.wasPressedThisFrame)SetView(2);
        else if(keys.f2Key.wasPressedThisFrame)SetView(1);
        else if(keys.f1Key.wasPressedThisFrame)SetView(0);
        if(Cursor.lockState!=CursorLockMode.Locked)return;
        if(mouse!=null && !resetMouse) {
            Vector2 delta=mouse.delta.ReadValue();
            yaw+=delta.x*mouseSensitivity;
            pitch=Mathf.Clamp(pitch-delta.y*mouseSensitivity,-89,89);
            transform.rotation=Quaternion.Euler(pitch,yaw,0);
        }
        resetMouse=false;
        Vector3 movement=Vector3.zero;
        if(keys.wKey.isPressed)movement+=transform.forward;
        if(keys.sKey.isPressed)movement-=transform.forward;
        Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
        if(keys.dKey.isPressed)movement+=right;
        if(keys.aKey.isPressed)movement-=right;
        if(keys.spaceKey.isPressed)movement+=Vector3.up;
        if(keys.leftCtrlKey.isPressed || keys.rightCtrlKey.isPressed)movement-=Vector3.up;
        float speed=keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed ? fastSpeed : movementSpeed;
        if(movement.sqrMagnitude>.000001f)transform.position+=movement.normalized*speed*Time.deltaTime;
    }
}

