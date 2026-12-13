using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public partial class GameFlow
{
    RenderTexture backdrop;
    Material backdropMaterial;
    float lastBackdrop=-10;
    GUIStyle headline,heading,body,caption,tiny,action,number,sliderTrack,sliderThumb;
    Texture2D pixel,trackTexture,thumbTexture;
    Font uiFont;
    readonly Dictionary<string,float> hovers=new Dictionary<string,float>();
    Vector2 uiMouse,levelScroll;
    Color ink=new Color(.91f,.95f,.95f),muted=new Color(.72f,.8f,.82f),cyan=new Color(.2f,.81f,.91f);
    bool played;
    void UpdateBackdrop()
    {
        if(page=="Game")return;
        if(!backdropMaterial){var source=Resources.Load<Material>("MenuBackdrop");if(source)backdropMaterial=new Material(source);}
        if(!backdropMaterial)return;
        if(!backdrop){backdrop=new RenderTexture(1280,800,0,RenderTextureFormat.ARGB32){name="Menu background",filterMode=FilterMode.Bilinear};backdrop.Create();}
        if(Time.unscaledTime-lastBackdrop<1f/30)return;
        lastBackdrop=Time.unscaledTime;backdropMaterial.SetFloat("_MenuTime",Time.unscaledTime);
        backdropMaterial.SetFloat("_Aspect",Screen.width/(float)Mathf.Max(1,Screen.height));
        var mouse=Mouse.current;Vector2 p=mouse!=null?mouse.position.ReadValue():new Vector2(Screen.width/2f,Screen.height/2f);
        backdropMaterial.SetVector("_Pointer",new Vector4(p.x/Screen.width-.5f,p.y/Screen.height-.5f,0,0));
        var previousTarget=RenderTexture.active;Graphics.Blit(null,backdrop,backdropMaterial);RenderTexture.active=previousTarget;
    }
    void DestroyBackdrop(){if(backdrop){backdrop.Release();Destroy(backdrop);}if(backdropMaterial)Destroy(backdropMaterial);if(trackTexture)Destroy(trackTexture);if(thumbTexture)Destroy(thumbTexture);if(uiFont)Destroy(uiFont);}
    Texture2D Solid(Color c){var t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();return t;}
    void CreateStyles()
    {
        if(headline!=null)return;
        uiFont=Font.CreateDynamicFontFromOSFont("Segoe UI",32);if(!uiFont)uiFont=GUI.skin.font;
        pixel=Texture2D.whiteTexture;
        GUIStyle Style(int size,Color color,FontStyle weight=FontStyle.Normal){var st=new GUIStyle(GUI.skin.label){font=uiFont,fontSize=size,fontStyle=weight,wordWrap=true,padding=new RectOffset(0,0,0,0)};st.normal.textColor=color;return st;}
        headline=Style(112,ink,FontStyle.Bold);heading=Style(46,ink,FontStyle.Bold);body=Style(23,ink);caption=Style(18,muted);tiny=Style(14,muted);action=Style(25,ink);number=Style(15,cyan);
        trackTexture=Solid(new Color(.2f,.3f,.34f));thumbTexture=Solid(cyan);
        sliderTrack=new GUIStyle(GUI.skin.horizontalSlider){fixedHeight=4,margin=new RectOffset(0,0,12,12)};sliderTrack.normal.background=trackTexture;
        sliderThumb=new GUIStyle(GUI.skin.horizontalSliderThumb){fixedWidth=12,fixedHeight=18};sliderThumb.normal.background=thumbTexture;sliderThumb.hover.background=thumbTexture;sliderThumb.active.background=thumbTexture;
    }
    void Fill(Rect r,Color color){var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,pixel);GUI.color=old;}
    void Text(Rect r,string value,GUIStyle style){GUI.Label(r,value,style);}
    float Hover(string key,Rect rect){float target=rect.Contains(uiMouse)?1:0;float current=hovers.TryGetValue(key,out float value)?value:0;if(Event.current.type==EventType.Repaint)current=Mathf.MoveTowards(current,target,Time.unscaledDeltaTime*7);hovers[key]=current;return current;}
    bool MenuButton(Rect r,string text,string id,bool prominent=false)
    {
        float hover=Hover(id,r);Fill(r,new Color(.1f,.19f,.23f,(prominent?.6f:.15f)+hover*.3f));Fill(new Rect(r.x,r.y,r.width,1),new Color(.44f,.67f,.72f,.12f+hover*.18f));
        Fill(new Rect(r.x,r.y,3,r.height),new Color(cyan.r,cyan.g,cyan.b,prominent?.9f:hover));
        Text(new Rect(r.x+22+hover*5,r.y+15,r.width-65,40),text,action);Text(new Rect(r.x+r.width-40,r.y+19,30,30),text=="Назад"?"←":"→",number);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void CancelSettings(){volume=PlayerPrefs.GetFloat("Volume",.8f);sensitivity=PlayerPrefs.GetFloat("Sensitivity",.09f);fov=PlayerPrefs.GetFloat("FOV",70);quality=Mathf.Clamp(PlayerPrefs.GetInt("Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1);fullscreen=PlayerPrefs.GetInt("Fullscreen",1)==1;resolutionIndex=Mathf.Clamp(PlayerPrefs.GetInt("Resolution",2),0,2);SetPage(previous);}
    void DrawInterface()
    {
        if(page=="Game"){played=true;return;}CreateStyles();
        GUI.color=Color.white;if(backdrop)GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),backdrop,ScaleMode.StretchToFill);else Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.025f,.045f,.06f));
        Matrix4x4 oldMatrix=GUI.matrix;Color oldColor=GUI.color;float scale=Mathf.Min(Screen.width/1440f,Screen.height/900f);Vector2 offset=new Vector2((Screen.width-1440*scale)/2,(Screen.height-900*scale)/2);GUI.matrix=Matrix4x4.TRS(offset,Quaternion.identity,Vector3.one*scale);
        Vector2 mouse=Mouse.current!=null?Mouse.current.position.ReadValue():Vector2.zero;uiMouse=new Vector2((mouse.x-offset.x)/scale,(Screen.height-mouse.y-offset.y)/scale);
        Text(new Rect(76,46,600,26),"S C A L E   /   ПРОСТРАНСТВЕННАЯ ГОЛОВОЛОМКА",tiny);
        Fill(new Rect(76,82,1288,1),new Color(.6f,.8f,.9f,.12f));
        if(page=="Main")DrawMain();else if(page=="Levels")DrawLevels();else if(page=="Settings")DrawSettings();else if(page=="Pause")DrawPause();else if(page=="Complete")DrawComplete();else DrawLoading();
        if(!string.IsNullOrEmpty(message))Text(new Rect(76,790,800,48),message,caption);
        Fill(new Rect(76,844,1288,1),new Color(.6f,.8f,.9f,.12f));Text(new Rect(76,863,650,24),"WASD — ДВИЖЕНИЕ    /    E — ВЗАИМОДЕЙСТВИЕ    /    ESC — ПАУЗА",tiny);Text(new Rect(1190,863,174,24),"SCALE  /  01",tiny);
        GUI.matrix=oldMatrix;GUI.color=oldColor;
    }
    void DrawMain()
    {
        Text(new Rect(70,167,680,150),"SCALE",headline);Fill(new Rect(78,324,52,3),cyan);
        Text(new Rect(76,352,390,78),"Привычный мир.\nДругой масштаб.",body);
        float y=468;if(played){if(MenuButton(new Rect(76,y,370,64),"Продолжить","continue",true))SetPage("Game");y+=72;}
        if(MenuButton(new Rect(76,y,370,64),played?"Новая игра":"Начать игру","new",!played))Play();y+=72;
        if(MenuButton(new Rect(76,y,370,64),"Выбор уровня","levels")){message="";SetPage("Levels");}y+=72;
        if(MenuButton(new Rect(76,y,370,64),"Настройки","settings"))Settings();y+=72;
        if(MenuButton(new Rect(76,y,370,64),"Выйти","quit"))Application.Quit();
        Fill(new Rect(1028,658,326,154),new Color(.02f,.045f,.06f,.85f));
        Text(new Rect(1050,680,290,25),"01   /   ИЗМЕНИ ПРАВИЛА",number);Text(new Rect(1050,720,280,74),"Уменьшай препятствия.\nСоздавай свой путь.",caption);
    }
    void DrawLevels()
    {
        Text(new Rect(76,132,1000,74),"Выбор уровня",heading);Text(new Rect(78,211,800,40),"Каждый путь начинается с первого шага.",caption);
        levelScroll=GUI.BeginScrollView(new Rect(76,280,1298,440),levelScroll,new Rect(0,0,1270,Mathf.Ceil(catalog.levels.Length/3f)*410),false,catalog.levels.Length>3);
        for(int i=0;i<catalog.levels.Length;i++){
            var level=catalog.levels[i];Rect card=new Rect((i%3)*430,(i/3)*410,410,385);bool available=Application.CanStreamedLevelBeLoaded(level.scene);float h=Hover("level"+i,new Rect(card.x+76,card.y+280-levelScroll.y,card.width,card.height));Fill(card,new Color(.035f,.07f,.09f,.95f));
            var preview=Resources.Load<Texture2D>(string.IsNullOrEmpty(level.preview)?"LevelPreview":level.preview);if(preview){GUI.color=new Color(1,1,1,available?.86f:.3f);GUI.DrawTexture(new Rect(card.x+1,card.y+1,408,204),preview,ScaleMode.ScaleAndCrop);GUI.color=Color.white;}
            Fill(new Rect(card.x,card.y,410,3),new Color(cyan.r,cyan.g,cyan.b,.4f+h*.6f));Text(new Rect(card.x+22,card.y+224,340,26),(i+1).ToString("D2")+"   /   "+(available?"ДОСТУПЕН":"СКОРО"),number);
            Text(new Rect(card.x+22,card.y+262,360,40),level.title,body);Text(new Rect(card.x+22,card.y+307,365,65),string.IsNullOrEmpty(level.description)?"Изменяй размер предметов и найди выход.":level.description,caption);
            GUI.enabled=available;if(GUI.Button(card,GUIContent.none,GUIStyle.none))StartCoroutine(LoadLevel(i));GUI.enabled=true;
        }
        GUI.EndScrollView();if(MenuButton(new Rect(76,752,260,60),"Назад","levels-back"))SetPage("Main");
    }
    void DrawPause(){Text(new Rect(76,160,650,82),"Пауза",heading);Text(new Rect(78,248,500,40),catalog.levels[levelIndex].title,caption);float y=346;
        if(MenuButton(new Rect(76,y,390,64),"Продолжить","resume",true))SetPage("Game");y+=76;
        if(MenuButton(new Rect(76,y,390,64),"Настройки","pause-settings"))Settings();y+=76;
        if(MenuButton(new Rect(76,y,390,64),"Начать заново","restart"))StartCoroutine(LoadLevel(levelIndex));y+=76;
        if(MenuButton(new Rect(76,y,390,64),"Главное меню","main"))SetPage("Main");}
    void DrawComplete(){Text(new Rect(76,158,900,80),"Уровень пройден",heading);Text(new Rect(78,253,500,64),"Масштаб изменился.\nВыход найден.",body);
        float y=390;if(levelIndex+1<catalog.levels.Length){if(MenuButton(new Rect(76,y,420,64),"Следующий уровень","next",true))StartCoroutine(LoadLevel(levelIndex+1));y+=76;}
        if(MenuButton(new Rect(76,y,420,64),"Выбор уровня","complete-levels"))SetPage("Levels");y+=76;
        if(MenuButton(new Rect(76,y,420,64),"Пройти ещё раз","again"))StartCoroutine(LoadLevel(levelIndex));y+=76;
        if(MenuButton(new Rect(76,y,420,64),"Главное меню","complete-main"))SetPage("Main");}
    void DrawLoading(){Text(new Rect(76,240,900,80),"Новый масштаб",heading);Text(new Rect(78,338,600,40),"Готовим пространство…",body);Fill(new Rect(78,432,430,4),new Color(.2f,.3f,.35f));Fill(new Rect(78,432,430*progress,4),cyan);Text(new Rect(78,458,300,30),Mathf.RoundToInt(progress*100)+"%",number);}
    float SettingSlider(float y,string text,float value,float min,float max,string formatted){Text(new Rect(76,y,370,34),text,body);Text(new Rect(536,y,140,34),formatted,number);return GUI.HorizontalSlider(new Rect(78,y+48,560,20),value,min,max,sliderTrack,sliderThumb);}
    void DrawSettings()
    {
        Fill(new Rect(54,118,680,698),new Color(.02f,.045f,.06f,.88f));Text(new Rect(76,143,700,70),"Настройки",heading);
        volume=SettingSlider(250,"Громкость",volume,0,1,Mathf.RoundToInt(volume*100)+"%");sensitivity=SettingSlider(350,"Чувствительность мыши",sensitivity,.02f,.3f,sensitivity.ToString("F2"));fov=SettingSlider(450,"Угол обзора",fov,55,100,Mathf.RoundToInt(fov)+"°");
        if(MenuButton(new Rect(76,550,560,56),"Качество: "+QualitySettings.names[quality],"quality"))quality=(quality+1)%QualitySettings.names.Length;
        if(MenuButton(new Rect(76,616,560,56),"Разрешение: "+resolutions[resolutionIndex].x+" × "+resolutions[resolutionIndex].y,"resolution"))resolutionIndex=(resolutionIndex+1)%resolutions.Length;
        if(MenuButton(new Rect(76,682,560,56),"Полный экран: "+(fullscreen?"включён":"выключен"),"fullscreen"))fullscreen=!fullscreen;
        if(MenuButton(new Rect(76,754,270,56),"Применить","apply",true))Apply();if(MenuButton(new Rect(362,754,274,56),"Назад","cancel"))CancelSettings();
    }
}

