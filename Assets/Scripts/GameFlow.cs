using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public partial class GameFlow : MonoBehaviour
{
    [Serializable] public class Level {public string scene; public string title; public string description; public string preview;}
    [Serializable] public class Catalog {public Level[] levels;}
    public static GameFlow Instance {get; private set;}
    public static bool GameplayBlocked => Instance && Instance.page!="Game";
    Catalog catalog;
    string page="Main", previous="Main", message="";
    float volume,sensitivity,fov;
    bool fullscreen;
    int quality,resolutionIndex;
    readonly Vector2Int[] resolutions={new Vector2Int(1280,720),new Vector2Int(1600,900),new Vector2Int(1920,1080)};
    int levelIndex;
    bool loading;
    float progress;
    Transform player,exit; LevelLift departureLift;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void ResetState(){Instance=null;Time.timeScale=1;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]static void Bootstrap(){if(!Instance)new GameObject("Game Flow").AddComponent<GameFlow>();}
    void Awake(){if(Instance){Destroy(gameObject);return;}Instance=this;DontDestroyOnLoad(gameObject);
        var asset=Resources.Load<TextAsset>("Levels");catalog=asset?JsonUtility.FromJson<Catalog>(asset.text):new Catalog{levels=new[]{new Level{scene="Blockout",title="Первый шаг"}}};
        volume=PlayerPrefs.GetFloat("Volume",.8f);sensitivity=PlayerPrefs.GetFloat("Sensitivity",.09f);fov=PlayerPrefs.GetFloat("FOV",70);
        quality=Mathf.Clamp(PlayerPrefs.GetInt("Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1);
        fullscreen=PlayerPrefs.GetInt("Fullscreen",1)==1;resolutionIndex=Mathf.Clamp(PlayerPrefs.GetInt("Resolution",2),0,2);
        AudioListener.volume=volume;QualitySettings.SetQualityLevel(quality,true);
        var savedResolution=resolutions[resolutionIndex];Screen.SetResolution(savedResolution.x,savedResolution.y,fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        SceneManager.sceneLoaded+=Loaded;SetPage("Main");
    }
    void OnDestroy(){DestroyBackdrop();if(Instance==this){SceneManager.sceneLoaded-=Loaded;Time.timeScale=1;Instance=null;}}
    void Loaded(Scene scene,LoadSceneMode mode){player=null;exit=null;departureLift=null;for(int i=0;i<catalog.levels.Length;i++)if(catalog.levels[i].scene==scene.name)levelIndex=i;}
    void SetPage(string value){page=value;Time.timeScale=value=="Game"?1:0;Cursor.lockState=value=="Game"?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=value!="Game";}
    void LateUpdate(){
        UpdateBackdrop();
        if(page!="Game"){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        var cam=FindFirstObjectByType<Camera>();if(cam){cam.mouseSensitivity=sensitivity;var lens=cam.GetComponent<UnityEngine.Camera>();if(lens)lens.fieldOfView=fov;}
        var keyboard=Keyboard.current;if(!loading&&keyboard!=null&&keyboard.escapeKey.wasPressedThisFrame){if(page=="Game")SetPage("Pause");else if(page=="Pause")SetPage("Game");else if(page=="Settings")CancelSettings();else if(page=="Levels")SetPage("Main");}
        if(page!="Game")return;
        if(!player){var p=GameObject.Find("Player");if(p)player=p.transform;}
        if(!exit){foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.Equals("exit",StringComparison.OrdinalIgnoreCase)||t.name=="Exit marker"){exit=t;break;}}
        if(!departureLift)departureLift=System.Array.Find(FindObjectsByType<LevelLift>(FindObjectsSortMode.None),l=>l.departure);if(departureLift){if(departureLift.Finished)SetPage("Complete");return;}
        if(player&&exit){var c=exit.GetComponent<Collider>();if(c){var b=c.bounds;b.Expand(new Vector3(.3f,2.4f,.3f));if(b.Contains(player.position+Vector3.up))SetPage("Complete");}}
    }
    IEnumerator LoadLevel(int index){if(index<0||index>=catalog.levels.Length)yield break;
        string name=catalog.levels[index].scene;if(!Application.CanStreamedLevelBeLoaded(name)){message="Этот уровень пока недоступен.";yield break;}
        loading=true;SetPage("Loading");Time.timeScale=1;var operation=SceneManager.LoadSceneAsync(name);while(!operation.isDone){progress=Mathf.Clamp01(operation.progress/.9f);yield return null;}levelIndex=index;loading=false;yield return null;SetPage("Game");
    }
    void Play(){message="";StartCoroutine(LoadLevel(0));}
    void Settings(){previous=page;SetPage("Settings");}
    void Apply(){AudioListener.volume=volume;QualitySettings.SetQualityLevel(quality,true);
        var r=resolutions[resolutionIndex];Screen.SetResolution(r.x,r.y,fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        PlayerPrefs.SetFloat("Volume",volume);PlayerPrefs.SetFloat("Sensitivity",sensitivity);PlayerPrefs.SetFloat("FOV",fov);PlayerPrefs.SetInt("Quality",quality);PlayerPrefs.SetInt("Fullscreen",fullscreen?1:0);PlayerPrefs.SetInt("Resolution",resolutionIndex);PlayerPrefs.Save();SetPage(previous);}
    void OnGUI(){DrawInterface();}
}




