using UnityEngine;

public class PressureButton : MonoBehaviour
{
    Transform[] leaves;
    Vector3[] closedPositions, hinges;
    Quaternion[] closedRotations;
    float[] angles;
    bool[] widthAlongZ;
    Collider plate;
    public void Configure(Transform[] doors)
    {
        leaves=doors; int count=doors.Length;
        closedPositions=new Vector3[count]; hinges=new Vector3[count];
        closedRotations=new Quaternion[count]; angles=new float[count]; widthAlongZ=new bool[count];
        Vector3 center=Vector3.zero;
        foreach(var door in doors) center+=door.GetComponent<Renderer>().bounds.center;
        if(count>0) center/=count;
        for(int i=0;i<count;i++)
        {
            var door=doors[i]; var b=door.GetComponent<Renderer>().bounds;
            closedPositions[i]=door.position; closedRotations[i]=door.rotation;
            widthAlongZ[i]=b.size.z>=b.size.x;
            Vector3 axis=widthAlongZ[i]?Vector3.forward:Vector3.right;
            float side=Vector3.Dot(b.center-center,axis)>=0?1:-1;
            hinges[i]=b.center+axis*side*(widthAlongZ[i]?b.extents.z:b.extents.x);
        }
        plate=GetComponent<Collider>();
    }
    void Update()
    {
        if(plate==null||leaves==null)return;
        var b=plate.bounds; bool pressed=false;
        foreach(var c in Physics.OverlapBox(new Vector3(b.center.x,b.max.y+.12f,b.center.z),new Vector3(b.extents.x,.15f,b.extents.z),Quaternion.identity,~0,QueryTriggerInteraction.Ignore))
        {
            var cube=c.GetComponentInParent<InteractableCube>();
            if(cube!=null&&!cube.Body.isKinematic){pressed=true;break;}
        }
        for(int i=0;i<leaves.Length;i++)
        {
            if(!leaves[i])continue;
            float side=(widthAlongZ[i]?closedPositions[i].z-hinges[i].z:closedPositions[i].x-hinges[i].x)>=0?1:-1;
            float target=pressed?side*(widthAlongZ[i]?90:-90):0;
            angles[i]=Mathf.MoveTowards(angles[i],target,90*Time.deltaTime);
            Quaternion rotation=Quaternion.AngleAxis(angles[i],Vector3.up);
            leaves[i].SetPositionAndRotation(hinges[i]+rotation*(closedPositions[i]-hinges[i]),rotation*closedRotations[i]);
        }
    }
}
