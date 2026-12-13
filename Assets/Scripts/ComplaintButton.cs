using UnityEngine;

public class ComplaintButton : MonoBehaviour
{
    readonly string[] phrases={
        "Ваша жалоба принята. Кубы делают вид, что ничего не слышали.",
        "Проход слишком узкий? Попробуйте уменьшить то, что в него не помещается.",
        "Куб снова упал? Он тоже хотел посмотреть, что там внизу.",
        "Жалоба на гравитацию отклонена. Без неё куб не лежал бы на кнопке.",
        "Дверь закрыта? Возможно, кнопке не хватает компании.",
        "Мы уменьшили масштаб вашей проблемы. Теперь её почти не видно.",
        "Доска не достаёт до края? У неё ещё есть куда расти.",
        "Ваше мнение очень важно. Но открыть дверь по-прежнему должен куб.",
        "Вы успешно нажали кнопку. К сожалению, именно эта дверь от неё не откроется.",
        "Это уже десятая жалоба. Может, теперь попробуем ещё раз пройти комнату?"
    };
    int next;
    float expires,pressUntil;
    string subtitle;
    Transform cap;
    Vector3 capPosition;
    public void Press(){if(Time.unscaledTime<pressUntil)return;subtitle=phrases[next];next=(next+1)%phrases.Length;expires=Time.unscaledTime+6;pressUntil=Time.unscaledTime+.35f;}
    void Update(){if(cap)cap.localPosition=capPosition+Vector3.down*(Time.unscaledTime<pressUntil?.06f:0);}
    void OnGUI(){if(GameFlow.GameplayBlocked)return;if(Time.unscaledTime>=expires||string.IsNullOrEmpty(subtitle))return;
        float width=Mathf.Min(Screen.width-32,900);var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/35,16,26),alignment=TextAnchor.MiddleCenter,wordWrap=true,padding=new RectOffset(16,16,10,10)};style.normal.textColor=Color.white;
        float height=style.CalcHeight(new GUIContent(subtitle),width);var rect=new Rect((Screen.width-width)/2,Screen.height-height-115,width,height);
        var old=GUI.color;GUI.color=new Color(0,0,0,.8f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=old;GUI.Label(rect,subtitle,style);
    }
    void Awake()
    {
        cap=transform.Find("Press");
        if(cap)capPosition=cap.localPosition;
        var existingLabel=transform.Find("Complaint label");
        if(existingLabel){var text=existingLabel.GetComponent<TextMesh>();if(text){text.text="Нажмите кнопку\nесли хотите\nпожаловаться";text.characterSize=.025f;}}
        if(!transform.Find("Complaint label"))
        {
            var label=new GameObject("Complaint label");label.transform.SetParent(transform,false);
            label.transform.localPosition=new Vector3(0,.85f,-.26f);
            var text=label.AddComponent<TextMesh>();text.text="Нажмите кнопку\nесли хотите\nпожаловаться";
            text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;
            text.characterSize=.025f;text.fontSize=48;text.color=Color.white;
        }
    }
}


