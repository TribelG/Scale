using UnityEngine;
public class LevelLift : MonoBehaviour
{
    public bool departure; public Transform leftDoor,rightDoor; public Bounds boardingLocal=new Bounds(new Vector3(0,1.3f,-.235f),new Vector3(2.8f,2.4f,2.33f));
    float openness,sequence;bool arrived,leaving;
    public bool Finished {get;private set;}
    public bool ContainsPassenger(Vector3 feet){Vector3 p=transform.InverseTransformPoint(feet+Vector3.up);return boardingLocal.Contains(p);}
    void Start(){openness=departure?1:0;Apply();}
    void Update(){if(GameFlow.GameplayBlocked)return;var player=GameObject.Find("Player");if(!player)return;
        Vector3 p=transform.InverseTransformPoint(player.transform.position+Vector3.up);
        if(!departure){sequence+=Time.deltaTime;if(sequence>1)arrived=true;openness=Mathf.MoveTowards(openness,arrived?1:0,Time.deltaTime*.8f);}
        else{if(ContainsPassenger(player.transform.position))leaving=true;else if(!Finished){leaving=false;sequence=0;}openness=Mathf.MoveTowards(openness,leaving?0:1,Time.deltaTime*.8f);if(leaving&&openness==0){sequence+=Time.deltaTime;if(sequence>1.3f)Finished=true;}}
        Apply();
    }
    void Apply(){leftDoor.localPosition=new Vector3(-.6f-openness*1.1f,1.5f,1.3f);rightDoor.localPosition=new Vector3(.6f+openness*1.1f,1.5f,1.3f);}
    void OnGUI(){if(departure&&leaving&&!GameFlow.GameplayBlocked){float a=Mathf.Clamp01(sequence/1.3f);var old=GUI.color;GUI.color=new Color(0,0,0,a);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;}}
}



