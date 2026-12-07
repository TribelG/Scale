using UnityEngine;

public class InteractableCube : MonoBehaviour
{
    public Rigidbody Body {get; private set;}
    Vector3 initialScale;
    float factor=1;
    void Awake(){initialScale=transform.localScale;Body=GetComponent<Rigidbody>();if(!Body)Body=gameObject.AddComponent<Rigidbody>();Body.mass=2;Body.interpolation=RigidbodyInterpolation.Interpolate;Body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;}
    public void Resize(float amount){float next=Mathf.Clamp(factor+amount,.25f,3f);Vector3 old=transform.localScale;transform.localScale=initialScale*next;Physics.SyncTransforms();foreach(var own in GetComponentsInChildren<Collider>())foreach(var other in Physics.OverlapBox(own.bounds.center,own.bounds.extents*.98f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){if(other.transform.IsChildOf(transform))continue;if(Physics.ComputePenetration(own,own.transform.position,own.transform.rotation,other,other.transform.position,other.transform.rotation,out _,out float depth)&&depth>.025f){transform.localScale=old;return;}}factor=next;Body.mass=2*factor*factor*factor;}
}
